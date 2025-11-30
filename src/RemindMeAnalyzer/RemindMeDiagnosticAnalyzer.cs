using System.Collections.Immutable;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;
using RemindMeAnalyzer.Markers;

namespace RemindMeAnalyzer;

[DiagnosticAnalyzer(LanguageNames.CSharp)]
public class RemindMeDiagnosticAnalyzer : DiagnosticAnalyzer
{
    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics => DiagnosticDescriptors.All;
    
    public override void Initialize(AnalysisContext analysisContext)
    {
        analysisContext.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);
        
        analysisContext.EnableConcurrentExecution();

        analysisContext.RegisterSymbolAction(AnalyzePropertySymbol, SymbolKind.Property, SymbolKind.NamedType);
    }

    private void AnalyzePropertySymbol(SymbolAnalysisContext symbolAnalysisContext)
    {
        var symbol = symbolAnalysisContext.Symbol;
        
        var targetAttributeData = GetTargetAttributeDataOrDefault(symbol);

        if (targetAttributeData == null)
        {
            return;
        }
        
        var message = targetAttributeData.ConstructorArguments[0].Value!.ToString()!;
        var namespaceName = targetAttributeData.ConstructorArguments[1].Value!.ToString()!;
        
        var currentNamespaceName = symbol.ContainingNamespace.ToString();

        if (namespaceName == currentNamespaceName)
        {
            return;
        }
        
        var diagnostic = Diagnostic.Create(
            DiagnosticDescriptors.MessageOnNamespaceChange,
            symbol.Locations[0],
            message,
            namespaceName);
        
        symbolAnalysisContext.ReportDiagnostic(diagnostic);
    }

    private AttributeData? GetTargetAttributeDataOrDefault(ISymbol symbol)
        => symbol.GetAttributes()
            .FirstOrDefault(x => IsTargetAttribute(x.AttributeClass));

    bool IsTargetAttribute(ISymbol? symbol)
        => symbol is not null
            && symbol.Name == nameof(ErrorOnNamespaceChangeAttribute)
            && symbol.ToDisplayString() == typeof(ErrorOnNamespaceChangeAttribute).FullName;
}