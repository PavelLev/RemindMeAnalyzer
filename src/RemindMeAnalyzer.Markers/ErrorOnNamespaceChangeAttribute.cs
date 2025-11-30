using System;

namespace RemindMeAnalyzer.Markers;

public class ErrorOnNamespaceChangeAttribute(
    string message,
    string namespaceName)
    : Attribute
{
    public string Message { get; } = message;
    
    public string NamespaceName { get; } = namespaceName;
}