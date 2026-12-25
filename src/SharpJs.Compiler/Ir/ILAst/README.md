# JS 目标语义与结构计划

包括异常与状态机在内的所有方法由 [ILSpy 访问器](../Decompiler/) 读取真实的 `ILFunction`。这里的 `StructuredMethodIr` 保存目标层的求值顺序、复制、词法区域、变量和来源，供 [ESTree 转换](../../Emit/StructuredExpressionLowerer.cs) 使用。[FinishTranslation](../Decompiler/TargetTransforms.cs) 只处理已恢复的词法结构。

[BoundMethod](../BoundMethod.cs) 把验证结果按 CIL 位置投影为无栈槽操作。此目录保留绑定和协议检查，通用结构恢复委托给 ILSpy。生产选择和拒绝原因见 [StructuredMethodPipeline](../StructuredMethodPipeline.cs)。改编代码保留上游版权头与 [MIT 许可](LICENSE)，版本及验证结果见 [接入记录](../../../../docs/ILAST-INTEGRATION.md)。
