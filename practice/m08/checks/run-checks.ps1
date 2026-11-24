param(
    [string]$ProjectRoot = (Resolve-Path (Join-Path $PSScriptRoot '../../..')).Path,
    [string]$WorkRoot = (Join-Path $env:TEMP ('TaskTracker-M08-' + (Get-Date -Format 'yyyyMMdd-HHmmssfff'))),
    [string]$DotnetPath = 'dotnet'
)
$ErrorActionPreference = 'Stop'
if (Test-Path -LiteralPath $WorkRoot) { throw 'WorkRoot must be a new directory: existing data is never deleted.' }
$WorkRoot = [IO.Path]::GetFullPath($WorkRoot)
New-Item -ItemType Directory -Path $WorkRoot | Out-Null
$source = Join-Path $WorkRoot 'source'
$app = Join-Path $WorkRoot 'app'
$evidence = Join-Path $WorkRoot 'evidence'
New-Item -ItemType Directory -Path $source,$app,$evidence | Out-Null
$original = Join-Path $ProjectRoot 'src'
$sourceHashes = @()
Get-ChildItem -LiteralPath $original -Recurse -File | Where-Object { $_.Extension -in @('.cs','.csproj') -and $_.FullName -notmatch '[\\/](bin|obj)[\\/]' } | ForEach-Object {
    $relative = [IO.Path]::GetRelativePath($original,$_.FullName)
    $target = Join-Path $source $relative
    New-Item -ItemType Directory -Path (Split-Path $target -Parent) -Force | Out-Null
    Copy-Item -LiteralPath $_.FullName -Destination $target
    $sourceHashes += @{ file=('src/' + $relative.Replace('\','/')); sha256=(Get-FileHash -LiteralPath $_.FullName -Algorithm SHA256).Hash.ToLowerInvariant() }
}
& $DotnetPath build (Join-Path $source 'TaskTracker/TaskTracker.csproj') --configuration Release --output $app -p:DebugType=None -p:DebugSymbols=false -p:RestoreIgnoreFailedSources=true
if ($LASTEXITCODE -ne 0) { throw 'Application build failed' }
if (-not ('TaskTrackerConsoleSession' -as [type])) { Add-Type -Path (Join-Path $PSScriptRoot 'ConsoleSession.cs') }
function Plain([string]$text) {
    $text = [regex]::Replace($text,'\x1B\][^\x07]*(?:\x07|\x1B\\)','')
    $text = [regex]::Replace($text,'\x1B\[[0-?]*[ -/]*[@-~]','')
    return $text.Replace("`r",'')
}
function FileState([string]$path) {
    if (Test-Path -LiteralPath $path -PathType Container) { return @{kind='directory';text=$null} }
    if (Test-Path -LiteralPath $path -PathType Leaf) { return @{kind='file';text=[IO.File]::ReadAllText($path)} }
    return @{kind='missing';text=$null}
}
function Check([bool]$condition,[string]$message) { if (-not $condition) { throw $message } }
$seed = @(
    @{Id=2;Title='Начальная задача 2';Description='Исходные данные';Assignee='';Priority=1;Status=0;DueDate=$null;CreatedAt='2026-11-01T12:00:00'},
    @{Id=7;Title='Начальная задача 7';Description='Исходные данные';Assignee='';Priority=0;Status=2;DueDate=$null;CreatedAt='2026-11-01T12:00:00'}
)
$cases = Get-Content -LiteralPath (Join-Path $PSScriptRoot 'cases.json') -Raw | ConvertFrom-Json
$results = @()
foreach ($case in $cases) {
    $caseDir = Join-Path $WorkRoot $case.id
    $out = Join-Path $evidence $case.id
    New-Item -ItemType Directory -Path $caseDir,$out | Out-Null
    $path = Join-Path $caseDir 'data/tasks.json'
    if ($case.initial -ne 'missing') {
        New-Item -ItemType Directory -Path (Split-Path $path -Parent) | Out-Null
        switch ($case.initial) {
            'seed' { [IO.File]::WriteAllText($path,($seed | ConvertTo-Json -Depth 6 -Compress)) }
            'whitespace' { [IO.File]::WriteAllText($path,"  `n  ") }
            'json-null' { [IO.File]::WriteAllText($path,'null') }
            'directory' { New-Item -ItemType Directory -Path $path | Out-Null }
        }
    }
    $before = FileState $path
    $started = [DateTime]::Now
    $session = [TaskTrackerConsoleSession]::new((Join-Path $app 'TaskTracker.exe'),$caseDir)
    try {
        $n = $session.WaitFor('Выберите действие:')
        $session.SendLine('2'); $n = $session.WaitFor('Название:',$n)
        $session.SendLine($case.title); $n = $session.WaitFor('Описание:',$n)
        $session.SendLine($case.description); $n = $session.WaitFor('Исполнитель:',$n)
        $session.SendLine($case.assignee); $n = $session.WaitFor('Приоритет 1-Low',$n)
        $session.SendLine($case.priority); $n = $session.WaitFor('Статус 1-New',$n)
        $session.SendLine($case.status); $n = $session.WaitFor('Срок дд.мм.гггг',$n)
        $session.SendLine($case.date); $n = $session.WaitFor('Нажмите Enter для продолжения...',$n)
        $atPause = FileState $path
        Check ($atPause.kind -eq $before.kind -and $atPause.text -ceq $before.text) ($case.id + ': storage changed before Pause')
        $pauseOutput = Plain $session.Transcript
        if ($case.reject) { Check ($pauseOutput.Contains('Ошибка: Название задачи не может быть пустым.')) ($case.id + ': rejection message missing') }
        else { Check ($pauseOutput.Contains('Задача создана. ID:')) ($case.id + ': success message missing') }
        if ($case.dateWarning) { Check ($pauseOutput.Contains('Неверный формат даты, срок не изменён.')) 'Missing date warning' }
        $session.SendLine('')
        if ($case.saveFailure) {
            $session.WaitExit()
            $output = Plain $session.Transcript
            Check ($session.ExitCode -ne 0 -and $output.Contains('UnauthorizedAccessException')) 'Expected unhandled storage error'
            $after = FileState $path
            Check ($after.kind -eq 'directory') 'Storage obstruction changed unexpectedly'
        } else {
            $n = $session.WaitFor('Выберите действие:',$n)
            $after = FileState $path
            Check ($after.kind -eq 'file') 'No saved JSON after Pause'
            $tasks = @(ConvertFrom-Json -InputObject $after.text)
            $expectedCount = $(if ($case.initial -eq 'seed') {2} else {0}) + $(if ($case.reject) {0} else {1})
            Check ($tasks.Count -eq $expectedCount) ($case.id + ': wrong number of tasks')
            if ($case.initial -eq 'seed') {
                Check ($tasks[0].Id -eq 2 -and $tasks[1].Id -eq 7 -and $tasks[0].Title -eq $seed[0].Title -and $tasks[1].Title -eq $seed[1].Title) 'Seed records changed'
            }
            if (-not $case.reject) {
                $task = $tasks[-1]
                Check ($task.Id -eq $case.expectedId -and $task.Title -ceq $case.title -and $task.Description -ceq $case.description -and $task.Assignee -ceq $case.assignee) 'Task identity/text mismatch'
                Check ($task.Priority -eq $case.expectedPriority -and $task.Status -eq $case.expectedStatus) 'Enum mismatch'
                if ($null -eq $case.expectedDate) { Check ($null -eq $task.DueDate) 'Expected empty date' }
                else { Check (([DateTime]$task.DueDate).ToString('yyyy-MM-dd') -eq $case.expectedDate) 'Date mismatch' }
                $created = [DateTime]$task.CreatedAt
                Check ($created -ge $started.AddSeconds(-1) -and $created -le [DateTime]::Now.AddSeconds(1)) 'CreatedAt outside actual run interval'
            }
            $session.SendLine('0'); $session.WaitExit(); Check ($session.ExitCode -eq 0) 'Unexpected exit status'
            $output = Plain $session.Transcript
        }
        $result = [ordered]@{id=$case.id;name=$case.name;passed=$true;level='console';started=$started.ToString('o');finished=[DateTime]::Now.ToString('o');exitCode=$session.ExitCode;before=$before;atPause=$atPause;after=$after}
        $result | ConvertTo-Json -Depth 10 | Set-Content -LiteralPath (Join-Path $out 'result.json') -Encoding UTF8
        [IO.File]::WriteAllText((Join-Path $out 'console.txt'),$output)
        $sent = @('2',$case.title,$case.description,$case.assignee,$case.priority,$case.status,$case.date,'')
        if (-not $case.saveFailure) { $sent += '0' }
        [IO.File]::WriteAllText((Join-Path $out 'input.txt'),($sent -join "`n"))
        $results += $result
        Write-Output ($case.id + ' PASS ' + $case.name)
    } finally { $session.Dispose() }
}
$domain = Join-Path $WorkRoot 'domain'
New-Item -ItemType Directory -Path $domain | Out-Null
Copy-Item -LiteralPath (Join-Path $PSScriptRoot 'DomainCheck.cs') -Destination (Join-Path $domain 'Program.cs')
$reference = [Security.SecurityElement]::Escape((Join-Path $app 'TaskTracker.dll'))
$project = '<Project Sdk="Microsoft.NET.Sdk"><PropertyGroup><OutputType>Exe</OutputType><TargetFramework>net8.0</TargetFramework><ImplicitUsings>enable</ImplicitUsings><Nullable>enable</Nullable><DebugType>none</DebugType></PropertyGroup><ItemGroup><Reference Include="TaskTracker"><HintPath>'+$reference+'</HintPath></Reference></ItemGroup></Project>'
[IO.File]::WriteAllText((Join-Path $domain 'DomainCheck.csproj'),$project)
& $DotnetPath build (Join-Path $domain 'DomainCheck.csproj') --configuration Release --output (Join-Path $domain 'bin') -p:RestoreIgnoreFailedSources=true
if ($LASTEXITCODE -ne 0) { throw 'Domain check build failed' }
$domainText = & (Join-Path $domain 'bin/DomainCheck.exe')
if ($LASTEXITCODE -ne 0) { throw 'Null-argument check failed' }
$domainResult = $domainText | ConvertFrom-Json
Check $domainResult.passed 'Domain check failed'
$results += $domainResult
$domainText | Set-Content -LiteralPath (Join-Path $evidence 'C11.json') -Encoding UTF8
$sha = (& git -C $ProjectRoot rev-parse HEAD).Trim()
$summary = [ordered]@{observedAt=[DateTime]::Now.ToString('o');timeZone=[TimeZoneInfo]::Local.Id;sourceCommit=$sha;sourceHashes=$sourceHashes;appSha256=(Get-FileHash -LiteralPath (Join-Path $app 'TaskTracker.dll') -Algorithm SHA256).Hash.ToLowerInvariant();sdk=(& $DotnetPath --version);cases=$results;passed=$results.Count;failed=0}
$summary | ConvertTo-Json -Depth 12 | Set-Content -LiteralPath (Join-Path $evidence 'summary.json') -Encoding UTF8
Write-Output ('PASS ' + $results.Count + '/' + $results.Count + '; evidence: ' + $evidence)
