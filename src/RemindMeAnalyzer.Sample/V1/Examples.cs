using RemindMeAnalyzer.Markers;

namespace RemindMeAnalyzer.Sample.V1;

public record Examples(
    [property: ErrorOnNamespaceChange("Example message", "RemindMeAnalyzer.Sample.V1")]
    string Name);