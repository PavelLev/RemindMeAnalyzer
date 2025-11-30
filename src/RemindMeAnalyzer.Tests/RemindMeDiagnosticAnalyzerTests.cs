using System.Threading.Tasks;
using FluentAssertions;
using RemindMeAnalyzer.Tests.Utility;
using Xunit;

namespace RemindMeAnalyzer.Tests;

public class RemindMeDiagnosticAnalyzerTests
{
    [Fact]
    public async Task PropertySameNamespaceNoDiagnostic()
    {
        var source = """
            using RemindMeAnalyzer.Markers;
            
            namespace Original;
            
            public record Person(
                [property: ErrorOnNamespaceChange("Example message", "Original")]
                string Name);
            """;
        var csharpCompilation = CompilationBuilder.Create(source);

        var allDiagnostics = await csharpCompilation.GetAllDiagnosticsAsync();

        allDiagnostics.Should().BeEmpty();
    }
    
    [Fact]
    public async Task PropertyDifferentNamespaceSingleDiagnostic()
    {
        var source = """
            using RemindMeAnalyzer.Markers;

            namespace NotOriginal;

            public record Person(
                [property: ErrorOnNamespaceChange("Example message", "Original")]
                string Name);
            """;
        var csharpCompilation = CompilationBuilder.Create(source);

        var allDiagnostics = await csharpCompilation.GetAllDiagnosticsAsync();

        allDiagnostics.ShouldBeSingle("RM1000", 6, 11);
    }
    
    [Fact]
    public async Task ClassSameNamespaceNoDiagnostic()
    {
        var source = """
            using RemindMeAnalyzer.Markers;

            namespace Original;

            [ErrorOnNamespaceChange("Example message", "Original")]
            public record Person(
                string Name);
            """;
        var csharpCompilation = CompilationBuilder.Create(source);

        var allDiagnostics = await csharpCompilation.GetAllDiagnosticsAsync();

        allDiagnostics.Should().BeEmpty();
    }
    
    [Fact]
    public async Task ClassDifferentNamespaceSingleDiagnostic()
    {
        var source = """
            using RemindMeAnalyzer.Markers;

            namespace NotOriginal;
            
            [ErrorOnNamespaceChange("Example message", "Original")]
            public record Person(
                string Name);
            """;
        var csharpCompilation = CompilationBuilder.Create(source);

        var allDiagnostics = await csharpCompilation.GetAllDiagnosticsAsync();

        allDiagnostics.ShouldBeSingle("RM1000", 5, 14);
    }
}