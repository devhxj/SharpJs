namespace SharpJs.WebIDL.Generator;

/// <summary>将 WebIDL 清单按声明种类和命名空间投影为 SharpJs.Web 源文件。</summary>
/// <remarks>先登记声明，再解析引用。解析签名可能注册新的联合类型，须在所有签名完成后输出联合声明。</remarks>
internal sealed partial class PreviewBindingEmitter
{
    private readonly GeneratorOptions _options;
    private readonly WebIdlTypeMapper _typeMapper = new();
    private readonly HashSet<string> _callbackTypes = new(StringComparer.Ordinal);
    private readonly Dictionary<string, string> _hostPaths = new(StringComparer.Ordinal);

    public PreviewBindingEmitter(GeneratorOptions options)
    {
        _options = options;
        _typeMapper.NamedUnionResolver = ResolveNamedUnionType;
        _typeMapper.NamedUnionTypeFormatter = (idlType, namespaceName, baseName) =>
            ResolveInlineType(idlType, namespaceName, baseName);
    }

    /// <summary>重新生成输出目录。文件和声明的排序在写入阶段统一处理。</summary>
    public async Task EmitAsync(WebIdlInventory inventory, CancellationToken cancellationToken)
    {
        inventory = new BindingDocumentationCatalog(_options.RepositoryRoot).Apply(inventory);
        var previewRoot = Path.Combine(_options.OutputDirectory, "generate");
        if (Directory.Exists(previewRoot))
        {
            Directory.Delete(previewRoot, recursive: true);
        }

        Directory.CreateDirectory(previewRoot);

        var globalUsings = new List<string>(CommonUsings);
        var enums = new BindingFile("Enums.cs");
        var callbacks = new BindingFile("Callbacks.cs");
        var dictionaries = new BindingFile("Dictionaries.cs");
        var interfaces = new BindingFile("Interfaces.cs");
        var namespaces = new BindingFile("Namespaces.cs");
        var unions = new BindingFile("Unions.cs");

        RegisterDeclarations(inventory);
        _callbackTypes.Clear();
        _hostPaths.Clear();
        foreach (var callback in GroupDeclarations(inventory, "callback"))
            _callbackTypes.Add(WebIdlNaming.ToTypeName(callback.Key.Name));
        foreach (var group in GroupDeclarations(inventory, "interface"))
            _hostPaths[WebIdlNaming.ToTypeName(group.Key.Name)] = HostPath(group.ToArray(), group.Key.Name);
        EmitStandaloneDeclarations(inventory, globalUsings, enums, callbacks);

        var groups = GroupDeclarations(inventory, "dictionary").ToArray();
        _dictionaryGroups = groups.ToDictionary(group => group.Key.Name, group => group.ToArray(), StringComparer.Ordinal);
        foreach (var dictionaryGroup in groups)
        {
            var namespaceName = NormalizeNamespace(dictionaryGroup.Key.Namespace);
            dictionaries.Add(namespaceName, EmitDictionary(dictionaryGroup.ToArray(), namespaceName));
        }

        var includesByTarget = IndexMixins(inventory);
        BuildInterfaceCaches(inventory, includesByTarget);
        var inheritedTypeKeys = inventory.Files
            .SelectMany(file => file.Declarations
                .Where(static declaration => declaration.Kind == "interface" && !string.IsNullOrWhiteSpace(declaration.Inheritance))
                .Select(declaration => BuildTypeKey(file.Namespace, declaration.Inheritance)))
            .ToHashSet(StringComparer.Ordinal);

        foreach (var interfaceGroup in GroupDeclarations(inventory, "interface"))
        {
            var namespaceName = NormalizeNamespace(interfaceGroup.Key.Namespace);
            var inheritedKey = BuildTypeKey(interfaceGroup.Key.Namespace, interfaceGroup.Key.Name);
            interfaces.Add(namespaceName,
                EmitInterface(interfaceGroup.ToArray(), namespaceName, inheritedTypeKeys.Contains(inheritedKey), includesByTarget));
        }

        foreach (var namespaceGroup in GroupDeclarations(inventory, "namespace"))
        {
            var namespaceName = NormalizeNamespace(namespaceGroup.Key.Namespace);
            namespaces.Add(namespaceName, EmitNamespace(namespaceGroup.ToArray(), namespaceName));
            globalUsings.Add(EmitNamespaceAlias(namespaceGroup.Key.Name, namespaceName));
        }

        foreach (var unionDefinition in _generatedUnionDefinitionsByQualifiedName.Values.OrderBy(static item => item.QualifiedTypeName, StringComparer.Ordinal))
        {
            unions.Add(unionDefinition.NamespaceName, EmitUnion(unionDefinition));
        }

        await File.WriteAllTextAsync(
            Path.Combine(previewRoot, "GlobalUsings.cs"),
            NormalizeLineEndings(string.Join(Environment.NewLine, globalUsings.Distinct(StringComparer.Ordinal)) + Environment.NewLine),
            cancellationToken);

        foreach (var file in new[] { enums, callbacks, dictionaries, interfaces, namespaces, unions })
            await file.WriteAsync(previewRoot, cancellationToken);
    }

    private void RegisterDeclarations(WebIdlInventory inventory)
    {
        _generatedUnionDefinitionsByQualifiedName.Clear();
        _occupiedTypeNamesByNamespace.Clear();
        _resolvedUnionTypeNameByIdentity.Clear();
        _unionShapes.Clear();

        foreach (var file in inventory.Files)
        {
            foreach (var declaration in file.Declarations)
            {
                RegisterOccupiedDeclarationName(file.Namespace, declaration);
                if (declaration.Name is null) continue;

                if (declaration.Kind == "enum")
                {
                    _typeMapper.RegisterEnum(
                        WebIdlNaming.ToTypeName(declaration.Name),
                        declaration.Payload.GetArray("values")
                            .Select(static value => value.GetStringOrNull("value") ?? string.Empty));
                }
                else if (declaration.Kind == "dictionary")
                {
                    _typeMapper.RegisterDictionary(WebIdlNaming.ToTypeName(declaration.Name));
                }
            }
        }
    }

    private void EmitStandaloneDeclarations(WebIdlInventory inventory, List<string> globalUsings,
        BindingFile enums, BindingFile callbacks)
    {
        foreach (var file in inventory.Files)
        {
            foreach (var declaration in file.Declarations)
            {
                if (IsExcludedDeclarationName(declaration.Name))
                {
                    continue;
                }

                switch (declaration.Kind)
                {
                    case "typedef":
                    {
                        var typedefCode = EmitTypedef(declaration, file.Namespace);
                        if (!string.IsNullOrWhiteSpace(typedefCode))
                        {
                            globalUsings.Add(typedefCode);
                        }

                        break;
                    }
                    case "enum":
                        enums.Add(file.Namespace, EmitEnum(declaration));
                        break;
                    case "callback":
                        callbacks.Add(file.Namespace, EmitCallback(declaration, file.Namespace));
                        break;
                    case "callback interface":
                        foreach (var code in EmitCallbackInterface(declaration, file.Namespace, globalUsings))
                        {
                            callbacks.Add(file.Namespace, code);
                        }

                        break;
                }
            }
        }
    }

    // partial 声明按原始 IDL 名分组，保持首次出现顺序。排除项仍可能参与继承或 mixin 解析。
    private static IEnumerable<IGrouping<(string Namespace, string Name), WebIdlDeclarationInventory>> GroupDeclarations(
        WebIdlInventory inventory, string kind, bool includeExcluded = false)
        => inventory.Files
            .SelectMany(file => file.Declarations
                .Where(declaration => declaration.Kind == kind && (includeExcluded || !IsExcludedDeclarationName(declaration.Name)))
                .Select(declaration => (file.Namespace, Declaration: declaration)))
            .GroupBy(item => (Namespace: item.Namespace ?? string.Empty, Name: item.Declaration.Name ?? string.Empty),
                item => item.Declaration);

    private static string? NormalizeNamespace(string name) => string.IsNullOrWhiteSpace(name) ? null : name;

    private static string GetQualifiedTypeName(string? namespaceName, string typeName)
        => $"{WebIdlNaming.GetNamespacePrefix(namespaceName)}.{typeName}";

    private static bool IsExcludedDeclarationName(string? declarationName)
    {
        return !string.IsNullOrWhiteSpace(declarationName)
            && WebIdlTypeCatalog.IsAuthoredHostDeclaration(WebIdlNaming.ToPascalCase(declarationName));
    }

    private static string BuildTypeKey(string? namespaceName, string? name)
    {
        return $"{namespaceName ?? string.Empty}|{name ?? string.Empty}";
    }
}
