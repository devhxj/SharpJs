using System.Reflection;
using System.Reflection.Metadata;
using System.Reflection.Metadata.Ecma335;
using System.Reflection.PortableExecutable;
using SharpJs.Compiler.Metadata;

namespace SharpJs.Compiler.Tests;

internal sealed class MetadataFixture : IDisposable
{
    private readonly string _directory;
    private readonly List<string> _files = [];

    public MetadataFixture()
    {
        _directory = Path.Combine(Path.GetTempPath(), "sharpjs-tests-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(_directory);
    }

    public string WriteAssembly(string assemblyName, Action<AssemblyBuilder> build)
    {
        var builder = new AssemblyBuilder(assemblyName);
        build(builder);
        var path = Path.Combine(_directory, assemblyName + ".dll");
        builder.WriteTo(path);
        _files.Add(path);
        return path;
    }

    public AssemblySet OpenSingle(string assemblyName, Action<AssemblyBuilder> build)
        => AssemblySet.Open(WriteAssembly(assemblyName, build), [_directory, TestRuntime.Directory]);

    public void Dispose()
    {
        try
        {
            if (Directory.Exists(_directory)) Directory.Delete(_directory, recursive: true);
        }
        catch (IOException) { }
    }
}

internal sealed class AssemblyBuilder
{
    private readonly MetadataBuilder _metadata = new();
    private readonly BlobBuilder _il = new();
    private readonly MethodBodyStreamEncoder _bodies;
    private readonly AssemblyReferenceHandle _coreLib;
    private readonly TypeReferenceHandle _objectRef;
    private readonly TypeReferenceHandle _moduleAttrRef;
    private readonly MemberReferenceHandle _moduleAttrNoArgCtor;
    private readonly MemberReferenceHandle _moduleAttrPathCtor;
    private readonly TypeReferenceHandle _otherAttrRef;
    private readonly MemberReferenceHandle _otherAttrCtor;
    private readonly List<(EntityHandle Owner, int Order, string Name)> _genericParams = [];
    private readonly List<(TypeDefinitionHandle Nested, TypeDefinitionHandle Enclosing)> _nestedTypes = [];
    private int _nextMethodRow = 1;
    private int _nextFieldRow = 1;

    public AssemblyBuilder(string name)
    {
        _bodies = new MethodBodyStreamEncoder(_il);
        _metadata.AddModule(0, _metadata.GetOrAddString(name + ".dll"), _metadata.GetOrAddGuid(Guid.NewGuid()), default, default);
        _metadata.AddAssembly(_metadata.GetOrAddString(name), new Version(1, 0, 0, 0), default, default, 0, AssemblyHashAlgorithm.Sha1);

        _coreLib = _metadata.AddAssemblyReference(
            _metadata.GetOrAddString("System.Runtime"),
            new Version(11, 0, 0, 0),
            default,
            _metadata.GetOrAddBlob(SharpJs.Compiler.Bindings.WhiteList.FrameworkAssemblies["System.Runtime"]),
            0,
            default);
        _objectRef = AddTypeRef(_coreLib, "System", "Object");

        var attrAsm = _metadata.AddAssemblyReference(
            _metadata.GetOrAddString("SharpJs.Web"),
            typeof(SharpJs.Web.ChunkAttribute).Assembly.GetName().Version ?? new Version(0, 1, 0, 0),
            default,
            default,
            0,
            default);
        _moduleAttrRef = AddTypeRef(attrAsm, "SharpJs.Web", "ChunkAttribute");
        _moduleAttrNoArgCtor = AddMemberRef(_moduleAttrRef, ".ctor", VoidMethodSig(isInstance: true, 0));
        _moduleAttrPathCtor = AddMemberRef(_moduleAttrRef, ".ctor", VoidMethodSig(isInstance: true, 0, b => b.String()));

        _otherAttrRef = AddTypeRef(attrAsm, "Other", "IgnoredAttribute");
        _otherAttrCtor = AddMemberRef(_otherAttrRef, ".ctor", VoidMethodSig(isInstance: true, 0, b => b.Int32()));

        // ECMA-335 requires row 1 in TypeDef to be <Module>.
        _metadata.AddTypeDefinition(
            default,
            default,
            _metadata.GetOrAddString("<Module>"),
            default,
            MetadataTokens.FieldDefinitionHandle(1),
            MetadataTokens.MethodDefinitionHandle(1));
    }

    public TypeReferenceHandle ObjectRef => _objectRef;

    public AssemblyReferenceHandle CoreLib => _coreLib;

    public MetadataBuilder Metadata => _metadata;

    public TypeReferenceHandle AddTypeRef(EntityHandle scope, string ns, string name)
        => _metadata.AddTypeReference(scope, _metadata.GetOrAddString(ns), _metadata.GetOrAddString(name));

    public MemberReferenceHandle AddMemberRef(EntityHandle parent, string name, BlobHandle signature)
        => _metadata.AddMemberReference(parent, _metadata.GetOrAddString(name), signature);

    public TypeSpecificationHandle AddTypeSpec(Action<SignatureTypeEncoder> encode)
    {
        var blob = new BlobBuilder();
        encode(new BlobEncoder(blob).TypeSpecificationSignature());
        return _metadata.AddTypeSpecification(_metadata.GetOrAddBlob(blob));
    }

    public MethodSpecificationHandle AddMethodSpec(EntityHandle method, params Action<SignatureTypeEncoder>[] typeArgs)
    {
        var blob = new BlobBuilder();
        var args = new BlobEncoder(blob).MethodSpecificationSignature(typeArgs.Length);
        foreach (var arg in typeArgs) arg(args.AddArgument());
        return _metadata.AddMethodSpecification(method, _metadata.GetOrAddBlob(blob));
    }

    public StandaloneSignatureHandle AddStandaloneSignature(byte[] rawBlob)
        => _metadata.AddStandaloneSignature(_metadata.GetOrAddBlob(rawBlob));

    public BlobHandle VoidMethodSig(bool isInstance, int genericParamCount, params Action<SignatureTypeEncoder>[] parameters)
        => MethodSig(isInstance, genericParamCount, r => r.Void(), parameters);

    public BlobHandle MethodSig(bool isInstance, int genericParamCount, Action<ReturnTypeEncoder> returnType, params Action<SignatureTypeEncoder>[] parameters)
    {
        var blob = new BlobBuilder();
        new BlobEncoder(blob)
            .MethodSignature(
                SignatureCallingConvention.Default,
                genericParamCount,
                isInstance)
            .Parameters(parameters.Length, out var ret, out var parms);
        returnType(ret);
        foreach (var parameter in parameters)
        {
            var p = parms.AddParameter();
            parameter(p.Type());
        }
        return _metadata.GetOrAddBlob(blob);
    }

    public TypeDefinitionHandle AddStaticClass(
        string ns,
        string name,
        IReadOnlyList<MethodSpec> methods,
        string[]? typeParams = null,
        TypeDefinitionHandle? enclosing = null,
        bool addModuleAttr = true,
        string? modulePath = null,
        bool omitModuleArg = false,
        byte[]? rawModuleAttrBlob = null,
        byte[]? rawOtherAttrBlob = null,
        IReadOnlyList<(string Name, BlobHandle Signature)>? staticFields = null)
        => AddClass(
            TypeAttributes.Public | TypeAttributes.Abstract | TypeAttributes.Sealed | TypeAttributes.BeforeFieldInit,
            ns,
            name,
            methods,
            typeParams,
            enclosing,
            addModuleAttr,
            modulePath,
            omitModuleArg,
            rawModuleAttrBlob,
            rawOtherAttrBlob,
            staticFields);

    public TypeDefinitionHandle AddClass(
        TypeAttributes attributes,
        string ns,
        string name,
        IReadOnlyList<MethodSpec> methods,
        string[]? typeParams = null,
        TypeDefinitionHandle? enclosing = null,
        bool addModuleAttr = true,
        string? modulePath = null,
        bool omitModuleArg = false,
        byte[]? rawModuleAttrBlob = null,
        byte[]? rawOtherAttrBlob = null,
        IReadOnlyList<(string Name, BlobHandle Signature)>? staticFields = null,
        EntityHandle baseType = default)
    {
        var firstField = MetadataTokens.FieldDefinitionHandle(_nextFieldRow);
        var firstMethod = MetadataTokens.MethodDefinitionHandle(_nextMethodRow);

        if (staticFields is not null)
        {
            foreach (var (fname, fsig) in staticFields)
            {
                _metadata.AddFieldDefinition(FieldAttributes.Public | FieldAttributes.Static, _metadata.GetOrAddString(fname), fsig);
                _nextFieldRow++;
            }
        }

        foreach (var spec in methods)
        {
            var bodyOffset = -1;
            if (spec.Body is not null)
            {
                var code = new BlobBuilder();
                var encoder = new InstructionEncoder(code, new ControlFlowBuilder());
                spec.Body(encoder);
                bodyOffset = _bodies.AddMethodBody(encoder, spec.MaxStack, spec.LocalSignature);
            }
            var handle = _metadata.AddMethodDefinition(
                spec.Attributes,
                MethodImplAttributes.IL,
                _metadata.GetOrAddString(spec.Name),
                spec.Signature,
                bodyOffset,
                MetadataTokens.ParameterHandle(1));
            _nextMethodRow++;
            if (spec.GenericParams is not null)
                for (var i = 0; i < spec.GenericParams.Length; i++)
                    _genericParams.Add((handle, i, spec.GenericParams[i]));
        }

        if (enclosing is not null)
            attributes = (attributes & ~TypeAttributes.VisibilityMask) | TypeAttributes.NestedPublic;

        var typeHandle = _metadata.AddTypeDefinition(
            attributes,
            _metadata.GetOrAddString(enclosing is null ? ns : string.Empty),
            _metadata.GetOrAddString(name),
            baseType.IsNil ? _objectRef : baseType,
            firstField,
            firstMethod);

        if (typeParams is not null)
            for (var i = 0; i < typeParams.Length; i++)
                _genericParams.Add((typeHandle, i, typeParams[i]));

        if (enclosing is { } owner)
            _nestedTypes.Add((typeHandle, owner));

        if (rawOtherAttrBlob is not null)
            _metadata.AddCustomAttribute(typeHandle, _otherAttrCtor, _metadata.GetOrAddBlob(rawOtherAttrBlob));

        if (addModuleAttr)
        {
            if (rawModuleAttrBlob is not null)
            {
                _metadata.AddCustomAttribute(typeHandle, _moduleAttrPathCtor, _metadata.GetOrAddBlob(rawModuleAttrBlob));
            }
            else if (omitModuleArg)
            {
                var blob = new BlobBuilder();
                blob.WriteUInt16(0x0001);
                blob.WriteUInt16(0); // NumNamed
                _metadata.AddCustomAttribute(typeHandle, _moduleAttrNoArgCtor, _metadata.GetOrAddBlob(blob));
            }
            else
            {
                var blob = new BlobBuilder();
                blob.WriteUInt16(0x0001);
                blob.WriteSerializedString(modulePath ?? string.Empty);
                blob.WriteUInt16(0); // NumNamed
                _metadata.AddCustomAttribute(typeHandle, _moduleAttrPathCtor, _metadata.GetOrAddBlob(blob));
            }
        }

        return typeHandle;
    }

    public MethodDefinitionHandle LastMethodHandle() => MetadataTokens.MethodDefinitionHandle(_nextMethodRow - 1);

    public FieldDefinitionHandle AddStaticField(string name, BlobHandle signature)
    {
        var handle = _metadata.AddFieldDefinition(FieldAttributes.Public | FieldAttributes.Static, _metadata.GetOrAddString(name), signature);
        _nextFieldRow++;
        return handle;
    }

    public static void RetBody(InstructionEncoder encoder) => encoder.OpCode(ILOpCode.Ret);

    public static Action<InstructionEncoder> CallRetBody(EntityHandle target) => encoder =>
    {
        encoder.OpCode(ILOpCode.Call);
        encoder.Token(target);
        encoder.OpCode(ILOpCode.Ret);
    };

    public static Action<InstructionEncoder> CalliRetBody(StandaloneSignatureHandle signature) => encoder =>
    {
        encoder.OpCode(ILOpCode.Ldc_i4_0);
        encoder.OpCode(ILOpCode.Calli);
        encoder.Token(signature);
        encoder.OpCode(ILOpCode.Ret);
    };

    public void WriteTo(string path)
    {
        foreach (var (nested, enclosing) in _nestedTypes)
            _metadata.AddNestedType(nested, enclosing);

        foreach (var (owner, order, name) in _genericParams.OrderBy(static p => CodedIndex.TypeOrMethodDef(p.Owner)).ThenBy(static p => p.Order))
            _metadata.AddGenericParameter(owner, GenericParameterAttributes.None, _metadata.GetOrAddString(name), order);

        var pe = new ManagedPEBuilder(
            PEHeaderBuilder.CreateLibraryHeader(),
            new MetadataRootBuilder(_metadata),
            _il);
        var blob = new BlobBuilder();
        pe.Serialize(blob);
        using var stream = File.Create(path);
        blob.WriteContentTo(stream);
    }

    internal sealed record MethodSpec(
        string Name,
        BlobHandle Signature,
        MethodAttributes Attributes = MethodAttributes.Public | MethodAttributes.Static,
        Action<InstructionEncoder>? Body = null,
        string[]? GenericParams = null,
        StandaloneSignatureHandle LocalSignature = default,
        int MaxStack = 4);
}
