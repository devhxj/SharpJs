using System.Collections.Immutable;
using System.Reflection.Metadata;
using System.Reflection.Metadata.Ecma335;
using SharpJs.Compiler.Bindings;
using SharpJs.Compiler.Dispatching;
using SharpJs.Compiler.Metadata;
using SharpJs.Compiler.Modules;

namespace SharpJs.Compiler.Reachability;

internal static partial class ReachabilityAnalyzer
{
    internal sealed partial class State
    {
        private string InstanceKey(LoadedAssembly assembly, EntityHandle handle, string instantiationKey) =>
            $"{set.IndexOf(assembly)}|{MetadataTokens.GetToken(handle):X8}|{instantiationKey}";

        /// <summary>按声明类型确定依赖归属。每个来源都要登记边，因此调用方必须先于成员去重执行此操作。</summary>
        private ModuleRecord? RecordDependency(ModuleRecord from, LoadedAssembly assembly, TypeDefinitionHandle declaring, string member)
        {
            if (!catalog.ByType.TryGetValue((set.IndexOf(assembly), MetadataTokens.GetToken(declaring)), out var module))
                return null;
            if (!from.SameFile(module) && !bindings.IsProducer(from.Assembly) && !bindings.IsProducer(assembly))
                _edges.Add(new ModuleEdge(from.OutputPath, module.OutputPath, member));
            return module;
        }

        /// <summary>从目标签名转到对应自举实现。直接调用、委托和默认值工厂共享队列。</summary>
        private void RecordBindingHit(string fullSignature, BindingEntry binding, ModuleRecord fromModule)
        {
            _bound.TryAdd(fullSignature, new BoundReference(fullSignature, binding));
            if (binding.SelfHosted is { } sh)
            {
                var declaring = sh.Assembly.Metadata.GetMethodDefinition(sh.Handle).GetDeclaringType();
                EnqueueMethod(new ResolvedMethod(sh.Assembly, sh.Handle, Instantiation.Empty, declaring), "binding:" + fullSignature, fromModule);
            }
        }

        // 字段、局部量与 initobj 共用声明的默认值工厂。必须先展开它的 CIL，
        // 否则到发射阶段才发现的工厂会缺少私有调用、静态初始化器和传递依赖。
        // 只有确实需要构造值的操作才展开嵌套工厂。返回值表示最外层是否已由自举工厂接管。
        private bool RecordConstructedDefault(TypeInfo type, ModuleRecord fromModule)
        {
            var plan = DefaultValuePlan.Resolve(set, _formatter, bindings, type);
            if (plan.Factory is { } factory) RecordDefaultFactory(factory, fromModule);
            if (plan.Layout is { } layout)
            {
                // 即使没有 ldfld / newobj 站点，外层的默认初始化器也会构造这些值字段。
                // 只登记所需的布局，引用字段及未赋值的 Nullable<T> 不需要展开泛型参数。
                if (FrameworkAssembly.IsFramework(layout.Assembly))
                    _frameworkBodies.RegisterLayout(set, bindings, layout.Assembly, layout.Type, layout.Inst, _formatter);
                RecordType(layout.Assembly, layout.Type, layout.Inst.TypeArgs);
                QueueStaticConstructor(layout.Assembly, layout.Type, layout.Inst, fromModule);
            }
            if (plan.Error is { } error)
                diagnostics.Add(new(Diagnostics.DiagnosticIds.UnmappedApi, Diagnostics.DiagnosticSeverity.Error, $"{fromModule.TypeName}：{error}"));
            foreach (var argument in plan.Arguments)
                if (argument.Type is { } input) RecordConstructedDefault(input, fromModule);
            return plan.Factory != null;
        }

        private void RecordDefaultFactory(BindingEntry factory, ModuleRecord fromModule)
        {
            // 字段初始化没有独立的调用指令，不能只依靠 LowerBindingCall 报告被拒绝的工厂。
            if (factory.Status == BindingStatus.Refused)
            {
                diagnostics.Add(new(Diagnostics.DiagnosticIds.UnmappedApi, Diagnostics.DiagnosticSeverity.Error,
                    $"{fromModule.TypeName} 的默认值工厂被明确拒绝：{factory.FullSignature}（{factory.FidelityNote}）。"));
                return;
            }
            RecordBindingHit(factory.FullSignature, factory, fromModule);
        }

        private readonly HashSet<LoadedAssembly> _initializedImages = [];

        /// <summary>只有进入托管应用映像的方法或访问其静态存储才引入模块构造器。
        /// 读取签名或 typeof 不执行模块代码。框架和自举映像的进程初始化由宿主负责。</summary>
        private void QueueModuleConstructor(LoadedAssembly assembly, ModuleRecord fromModule)
        {
            if (!_initializedImages.Add(assembly) || FrameworkAssembly.IsFramework(assembly) || bindings.IsProducer(assembly))
                return;
            var module = assembly.ModuleType;
            if (!module.IsNil && TypeFacts.HasStaticInitializer(assembly.Metadata, assembly.Metadata.GetTypeDefinition(module)))
                QueueStaticConstructor(assembly, module, Instantiation.Empty, fromModule);
        }

        private void EnqueueMethod(ResolvedMethod target, string reason, ModuleRecord fromModule)
        {
            if (CheckShape(target.Assembly, target.DeclaringType, target.Handle)) return;
            var assemblyIndex = set.IndexOf(target.Assembly);
            var token = MetadataTokens.GetToken(target.Handle);
            var key = (assemblyIndex, token, target.Inst.Key);
            _methods.TryGetValue(key, out var existing);
            var display = existing?.DisplayName ?? target.Assembly.MethodDisplayName(target.Handle, _formatter, target.Inst);
            var module = RecordDependency(fromModule, target.Assembly, target.DeclaringType, display);
            if (existing is not null) return;
            _methods.Add(key, new ReachedMethod(target.Assembly, target.Handle, token, display, target.Inst, reason));
            QueueModuleConstructor(target.Assembly, module ?? fromModule);

            // 自举声明不是导出根。首个实际调用也要触发所属模块静态字段和初始化器的依赖发现。
            if (module != null && bindings.IsProducer(target.Assembly))
                QueueStaticConstructor(target.Assembly, target.DeclaringType, Instantiation.Empty, module);
            var method = target.Assembly.Metadata.GetMethodDefinition(target.Handle);
            if (FrameworkAssembly.IsFramework(target.Assembly))
            {
                // 虚槽声明不一定有实现。只有实际进入闭包的定义才申请方法体和初始化依赖。
                if (!_frameworkBodies.Register(set, bindings, target.Assembly, target.Handle, target.Inst, _formatter, session))
                {
                    if (reason == ".cctor")
                        diagnostics.Add(new(Diagnostics.DiagnosticIds.UnmappedApi, Diagnostics.DiagnosticSeverity.Error,
                            $"{display} 初始化失败：{_frameworkBodies.Limitation(target.Assembly, target.Handle, target.Inst)}。"));
                }
                else
                {
                    var typeInst = RecordType(target.Assembly, target.DeclaringType, target.Inst.TypeArgs);
                    var owner = target.Assembly.Metadata.GetTypeDefinition(target.DeclaringType);
                    if (TypeFacts.HasPreciseInitializer(target.Assembly.Metadata, owner))
                        QueueStaticConstructor(target.Assembly, target.DeclaringType, typeInst, fromModule);
                }
            }
            if (method.RelativeVirtualAddress == 0)
            {
                var attributes = string.Join(", ", AttributeDecoder.Decode(target.Assembly, method.GetCustomAttributes(), _formatter).Select(attribute => attribute.FullTypeName));
                External(target.Assembly.Name, "extern", display + (attributes.Length > 0 ? " [" + attributes + "]" : string.Empty));
                return;
            }

            // A static call may be the only reference to its owning type. No newobj or
            // field token will register that type or pull in its static initializer.
            if (module is null && (method.Attributes.HasFlag(System.Reflection.MethodAttributes.Static) ||
                WebProjection.IsHost(target.Assembly, target.DeclaringType))
                && !FrameworkAssembly.IsFramework(target.Assembly))
                MarkOwner(target.Declaration.Owner, fromModule);
            _queue.Enqueue(new MethodItem(target.Assembly, target.Handle, target.DeclaringType, target.Inst, module ?? fromModule));
        }

        /// <summary>
        /// Records a reached field. Fields are keyed by (field, type arguments): <c>List&lt;int32&gt;::Empty</c> and
        /// <c>List&lt;string&gt;::Empty</c> are different statics at runtime, so they are different rows here.
        /// </summary>
        private void MarkField(LoadedAssembly assembly, FieldDefinitionHandle handle, Instantiation inst, ModuleRecord fromModule)
        {
            var field = assembly.Metadata.GetFieldDefinition(handle);
            var token = MetadataTokens.GetToken(handle);
            var declaring = field.GetDeclaringType();
            var owner = new MethodDispatch.Owner(assembly, declaring, inst);
            if (TypeFacts.IsInterfaceDefinition(assembly, declaring) &&
                field.Attributes.HasFlag(System.Reflection.FieldAttributes.Static))
                _staticInterfaceTypes.Add(owner.ClassKey);
            var display = assembly.FieldDisplayName(handle, _formatter, inst);
            var module = RecordDependency(fromModule, assembly, declaring, display);
            if (!_fields.TryAdd(InstanceKey(assembly, handle, inst.Key), new ReachedField(assembly, handle, token, display, inst))) return;
            // ldsfld / ldsflda 可能是整个编译中唯一一次访问该类型。按原有队列追踪 .cctor 的依赖，
            // 避免直到发射类时才发现其读取的其他类型。模块本身已作为入口登记。
            var managed = !FrameworkAssembly.IsFramework(assembly) ||
                _frameworkBodies.RegisterField(set, bindings, assembly, handle, inst, _formatter);
            if (managed && field.Attributes.HasFlag(System.Reflection.FieldAttributes.Static))
            {
                QueueModuleConstructor(assembly, module ?? fromModule);
                QueueStaticConstructor(assembly, declaring, inst, module ?? fromModule);
            }
            // 字段已经登记模块边。仅补类型行，避免额外产生类型边。
            MarkOwner(owner, null);
        }

        private void MarkOwner(MethodDispatch.Owner owner, ModuleRecord? fromModule) =>
            MarkTypeInfo(new TypeInfo(owner.Assembly.TypeName(owner.Type), TypeSource.Definition, owner.Type,
                owner.Assembly, owner.Inst.TypeArgs), owner.Assembly.Metadata, fromModule);

        /// <summary>只登记类型实例。分配和显式引用对基类、模块边及初始化的要求不同，由各自的调用方处理。</summary>
        private Instantiation RecordType(LoadedAssembly assembly, TypeDefinitionHandle handle, ImmutableArray<TypeInfo> args)
        {
            var inst = new Instantiation(args, []);
            var key = inst.Key;
            if (_types.TryAdd(InstanceKey(assembly, handle, key), new ReachedType(assembly, handle,
                    MetadataTokens.GetToken(handle), assembly.TypeName(handle) + key, key, args)) &&
                !FrameworkAssembly.IsFramework(assembly) && !WebProjection.IsPlatform(assembly) &&
                TypeFacts.HasDirectBaseInSameSet(set, assembly, handle, _formatter,
                    out var parent, out var definition, out _, args) &&
                WebProjection.IsPlatform(parent) && WebPlatform.NativeBases.Contains(parent.TypeName(definition)))
                diagnostics.Add(new(Diagnostics.DiagnosticIds.UnmappedApi, Diagnostics.DiagnosticSeverity.Error,
                    $"{assembly.TypeName(handle)} 不能继承原生 [Realm] 类型 {parent.TypeName(definition)}。"));
            return inst;
        }

        private void MarkTypeInfo(TypeInfo type, MetadataReader fallbackReader, ModuleRecord? fromModule = null)
        {
            foreach (var argument in type.Args) MarkTypeInfo(argument, fallbackReader, fromModule);
            // A generic parameter that no instantiation substituted: the closure reached open generic code.
            if (type.IsGenericParameter)
            {
                External(type.Owner?.Name ?? "?", "open-generic", type.Display);
                return;
            }
            if (!type.IsNamed) return;
            if (DefinitionOf(type, fallbackReader) is not { } definition)
            {
                External(AssemblyOf(type), "type", type.Display);
                return;
            }
            var (assembly, typeHandle) = definition;
            if (fromModule is not null) RecordDependency(fromModule, assembly, typeHandle, type.Display);
            var inst = RecordType(assembly, typeHandle, type.Args);
            if (fromModule is not null && !FrameworkAssembly.IsFramework(assembly))
                QueueStaticConstructor(assembly, typeHandle, inst, fromModule);
        }

        private void QueueStaticConstructor(LoadedAssembly assembly, TypeDefinitionHandle typeHandle, Instantiation inst, ModuleRecord fromModule)
        {
            var key = InstanceKey(assembly, typeHandle, inst.Key);
            if (!_cctorsQueued.Add(key)) return;
            var def = assembly.Metadata.GetTypeDefinition(typeHandle);
            if (!FrameworkAssembly.IsFramework(assembly))
                foreach (var field in def.GetFields())
                {
                    var member = assembly.Metadata.GetFieldDefinition(field);
                    if (!member.Attributes.HasFlag(System.Reflection.FieldAttributes.Literal) && member.GetRelativeVirtualAddress() == 0)
                        RecordConstructedDefault(member.DecodeSignature(_formatter, inst), fromModule);
                }
            foreach (var mh in def.GetMethods())
            {
                if (assembly.Metadata.GetString(assembly.Metadata.GetMethodDefinition(mh).Name) == ".cctor")
                {
                    EnqueueMethod(new ResolvedMethod(assembly, mh, inst, typeHandle), ".cctor", fromModule);
                    break;
                }
            }
        }
    }
}
