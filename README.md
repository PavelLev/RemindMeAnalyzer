# RemindMeAnalyzer

This project has a .NET Roslyn analyzer that allows you to get a reminder on namespace change.

| Package          | NuGet                                                                                                             |
|------------------|-------------------------------------------------------------------------------------------------------------------|
| RemindMeAnalyzer | [![NuGet](https://img.shields.io/nuget/v/RemindMeAnalyzer.svg)](https://www.nuget.org/packages/RemindMeAnalyzer/) |

## Features

The only feature is to remind you via a diagnostic error about namespace change with a custom message.

## Usage:

Let's condsider the next use case. You've implemented versioning of stored models or public API contracts to avoid breaking changes. Sometimes you need to do some drastic changes and you issue a new version. But sometimes you want to do a small naming change. It doesn't make sense to issue a new version just for that. You can just write a comment but you can miss it if you have a lot of files. This library allows you to mark such properties:

```c#
namespace MyContracts.V1;

public record Person(
    [property: ErrorOnNamespaceChange("Rename to FullName", "MyContracts.V1")]
    string Name);
```

This won't produce any diagnostics, since namespace in the attribute is the same as the namespace of the class. When you introduce a new version by copying old one and changing namespaces you'll get the next code:

```c#
namespace MyContracts.V2;

public record Person(
    [property: ErrorOnNamespaceChange("Rename to FullName", "MyContracts.V1")]
    string Name);
```

This one will produce an error:

```text
Warning RM1000 : Message "Rename to FullName" is shown because namespace was changed from MyContracts.V1
```

To add a package reference to the analyzer:
```xml
        <PackageReference Include="RemindMeAnalyzer" Version="0.1.1" PrivateAssets="all" ExcludeAssets="runtime" />
```