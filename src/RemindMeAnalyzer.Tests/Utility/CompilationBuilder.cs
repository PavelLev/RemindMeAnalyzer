using System.Collections.Generic;
using System.Collections.Immutable;
using System.Reflection;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Diagnostics;
using RemindMeAnalyzer.Markers;

namespace RemindMeAnalyzer.Tests.Utility;

public static class CompilationBuilder
{
    private const string GeneratedAssemblyName = "CompilerGeneratedCompilation";

    public static IReadOnlyCollection<MetadataReference> DefaultMetadataReferences =
    [
        MetadataReference.CreateFromFile(
            typeof(Binder).GetTypeInfo().Assembly.Location),
        MetadataReference.CreateFromFile(
            Assembly.Load("System.Runtime, Version=10.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a").Location),
        MetadataReference.CreateFromFile(
            Assembly.Load("netstandard, Version=2.0.0.0").Location),
        MetadataReference.CreateFromFile(
            typeof(ErrorOnNamespaceChangeAttribute).GetTypeInfo().Assembly.Location)
    ];

    public static ImmutableArray<DiagnosticAnalyzer> DefaultDiagnosticAnalyzers =
    [
        new RemindMeDiagnosticAnalyzer()
    ];

    public static CompilationWithAnalyzers Create(string source)
        => CSharpCompilation.Create(
                GeneratedAssemblyName,
                [CSharpSyntaxTree.ParseText(source)],
                DefaultMetadataReferences,
                new(OutputKind.DynamicallyLinkedLibrary))
            .WithAnalyzers(DefaultDiagnosticAnalyzers);
}