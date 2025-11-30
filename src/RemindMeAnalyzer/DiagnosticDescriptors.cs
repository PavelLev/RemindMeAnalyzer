using System.Collections.Immutable;
using Microsoft.CodeAnalysis;

namespace RemindMeAnalyzer;

public class DiagnosticDescriptors
{
    public static DiagnosticDescriptor MessageOnNamespaceChange { get; } = new(
        "RM1000",
        "Message on namespace change",
        "Message \"{0}\" is shown because namespace was changed from {1}",
        nameof(RemindMeDiagnosticAnalyzer),
        DiagnosticSeverity.Error,
        true);

    public static ImmutableArray<DiagnosticDescriptor> All { get; } = ImmutableArray.Create(
        MessageOnNamespaceChange);
}