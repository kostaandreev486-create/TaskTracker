param([string]$DotnetPath = 'dotnet')
$ErrorActionPreference = 'Stop'

$project = [Security.SecurityElement]::Escape((Resolve-Path (Join-Path $PSScriptRoot '../../src/TaskTracker/TaskTracker.csproj')).Path)
$work = Join-Path ([IO.Path]::GetTempPath()) ('TaskTracker-M11-validator-' + [Guid]::NewGuid().ToString('N'))
New-Item -ItemType Directory -Path $work | Out-Null
$projectFile = Join-Path $work 'Smoke.csproj'
@"
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <OutputType>Exe</OutputType>
    <TargetFramework>net8.0</TargetFramework>
    <ImplicitUsings>enable</ImplicitUsings>
    <Nullable>enable</Nullable>
  </PropertyGroup>
  <ItemGroup>
    <ProjectReference Include="$project" />
  </ItemGroup>
</Project>
"@ | Set-Content -LiteralPath $projectFile -Encoding utf8
@'
using TaskTracker.Models;
using TaskTracker.Services;

var cases = new[]
{
    (Id: "S01", Title: "Учебная задача", Accept: true),
    (Id: "S02", Title: "", Accept: false),
    (Id: "S03", Title: "   ", Accept: false)
};
var failures = 0;
foreach (var sample in cases)
{
    var tasks = new List<TaskItem>();
    var service = new TaskService(tasks);
    var task = new TaskItem { Title = sample.Title };
    var createdAt = task.CreatedAt;
    var rejected = false;
    try
    {
        service.Add(task);
    }
    catch (ArgumentException error) when (error.GetType() == typeof(ArgumentException))
    {
        rejected = true;
    }

    var passed = sample.Accept
        ? !rejected && tasks.Count == 1 && ReferenceEquals(tasks[0], task) && task.Id == 1 && task.Title == sample.Title
        : rejected && tasks.Count == 0 && task.Id == 0 && task.CreatedAt == createdAt;
    Console.WriteLine($"{(passed ? "PASS" : "FAIL")} {sample.Id}: {(sample.Accept ? "valid title accepted" : "invalid title rejected; list unchanged")}");
    if (!passed)
    {
        failures++;
    }
}
Console.WriteLine($"Validator: {cases.Length - failures}/{cases.Length} passed; .NET {Environment.Version}");
return failures == 0 ? 0 : 1;
'@ | Set-Content -LiteralPath (Join-Path $work 'Program.cs') -Encoding utf8

$buildOutput = & $DotnetPath build $projectFile --configuration Release --nologo --verbosity quiet 2>&1
if ($LASTEXITCODE -ne 0) {
    $buildOutput | Write-Output
    throw 'Validator test build failed.'
}
& $DotnetPath (Join-Path $work 'bin/Release/net8.0/Smoke.dll')
if ($LASTEXITCODE -ne 0) {
    throw 'Validator contract check failed.'
}
