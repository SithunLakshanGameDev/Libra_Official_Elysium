param([string]$IdentityPath = (Split-Path $PSScriptRoot -Parent))
$ErrorActionPreference = 'Stop'
$IdentityPath = (Resolve-Path -LiteralPath $IdentityPath).Path
$project = Join-Path $IdentityPath 'Elysium.Identity.Api\Elysium.Identity.Api.csproj'
$testProject = Join-Path $IdentityPath 'Elysium.Identity.Tests\Elysium.Identity.Tests.csproj'
$evidence = Join-Path $IdentityPath 'evidence'
New-Item -ItemType Directory -Path $evidence -Force | Out-Null
$previousSql = $env:IDENTITY_TEST_SQL
$previousLevel = $env:Logging__LogLevel__Default
$previousCache = $env:NUGET_HTTP_CACHE_PATH
$previousEvidence = $env:IDENTITY_EVIDENCE_DIRECTORY
try {
    [xml]$projectXml = Get-Content -LiteralPath $project -Raw
    $secretId = [string]$projectXml.Project.PropertyGroup.UserSecretsId
    if ([string]::IsNullOrWhiteSpace($secretId)) { throw 'API UserSecretsId is missing.' }
    $secretPath = Join-Path $env:APPDATA "Microsoft\UserSecrets\$secretId\secrets.json"
    $settings = Get-Content -LiteralPath $secretPath -Raw | ConvertFrom-Json
    $connection = $settings.'ConnectionStrings:IdentityDatabase'
    if ([string]::IsNullOrWhiteSpace($connection)) { $connection = $settings.ConnectionStrings.IdentityDatabase }
    if ([string]::IsNullOrWhiteSpace($connection)) { throw 'Configure the local IdentityDatabase user secret first.' }
    $env:IDENTITY_TEST_SQL = $connection
    $env:Logging__LogLevel__Default = 'Warning'
    $env:IDENTITY_EVIDENCE_DIRECTORY = $evidence
    Set-Content -LiteralPath (Join-Path $evidence 'http-status-evidence.jsonl') -Value ''
    $env:NUGET_HTTP_CACHE_PATH = Join-Path ([System.IO.Path]::GetTempPath()) 'Elysium-NuGet-HttpCache'
    Write-Host 'Testing with a separate temporary verification database. Existing Identity data is not changed.'
    & dotnet restore $testProject --disable-parallel -m:1 -nr:false --verbosity minimal
    if ($LASTEXITCODE -ne 0) { throw 'Restore failed. Stop here and fix the error.' }
    & dotnet test $testProject --no-restore -m:1 -nr:false --logger 'trx;LogFileName=identity-tests.trx' --results-directory $evidence 2>&1 |
        Tee-Object -FilePath (Join-Path $evidence 'test-output.txt')
    if ($LASTEXITCODE -ne 0) { throw 'Tests failed. Do not mark the issues complete.' }
    Write-Host 'Verification passed. Save the evidence files and complete the review checklist.'
}
finally {
    $env:IDENTITY_TEST_SQL = $previousSql
    $env:Logging__LogLevel__Default = $previousLevel
    $env:NUGET_HTTP_CACHE_PATH = $previousCache
    $env:IDENTITY_EVIDENCE_DIRECTORY = $previousEvidence
    Remove-Variable settings,connection -ErrorAction SilentlyContinue
}
