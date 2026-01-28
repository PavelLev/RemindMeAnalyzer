using System;
using System.Diagnostics;

namespace RemindMeAnalyzer.Markers;

[Conditional("REMIND_ME_ANALYZER_USAGES")]
public class ErrorOnNamespaceChangeAttribute(
    string message,
    string namespaceName)
    : Attribute
{
    public string Message { get; } = message;
    
    public string NamespaceName { get; } = namespaceName;
}