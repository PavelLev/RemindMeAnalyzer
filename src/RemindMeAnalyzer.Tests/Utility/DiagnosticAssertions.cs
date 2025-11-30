using System.Collections.Immutable;
using FluentAssertions;
using FluentAssertions.Execution;
using Microsoft.CodeAnalysis;

namespace RemindMeAnalyzer.Tests.Utility;

public static class DiagnosticAssertions
{
    public static void ShouldBeSingle(
        this ImmutableArray<Diagnostic> diagnostics,
        string descriptorId,
        int line,
        int column)
    {
        using var assertionScope = new AssertionScope();
        
        diagnostics.Length.Should().Be(1);
        var diagnostic = diagnostics[0];
        
        diagnostic.Descriptor.Id.Should().Be(descriptorId);
        var lineSpan = diagnostic.Location.GetLineSpan();
        lineSpan.StartLinePosition.Line.Should().Be(line);
        lineSpan.StartLinePosition.Character.Should().Be(column);
    }
}