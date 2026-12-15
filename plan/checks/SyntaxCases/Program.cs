extern alias samples;
global using System;
global using System.Collections.Generic;
global using System.Linq;
global using System.Threading.Tasks;
using SyntaxCases;

if (!await SyntaxCases.Forms.Forms.Run() || samples::CycleCase.Run() != 42 || ILegacy.Answer() != 42 ||
    !Version15.Run() || !Expressions.Run() || !Statements.Run() ||
    !Patterns.Run() || !Types.Run() || !References.Run() ||
    !MoreForms.SpanBinding([12, 30]) || !Variants.Run(true) || !Variants.Run(false) || await Variants.ReadAsync() != 42 ||
    !Strings.Run() || !Functions.Run() || !await Streams.Run())
{
    throw new InvalidOperationException("C# behavior mismatch");
}
Console.WriteLine("C# 15 PASS: expressions, statements, patterns, types, refs, strings, functions, streams, version 15, legacy interface");
