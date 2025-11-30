var version = Argument<string>("version");
StartProcess(
    "dotnet", 
    $"pack ../src/RemindMeAnalyzer/RemindMeAnalyzer.csproj -c Release -o ../Packages /p:Version={version}");