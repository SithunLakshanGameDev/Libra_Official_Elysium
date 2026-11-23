[CmdletBinding()]
param()

$ErrorActionPreference = 'Stop'
$repo = (Resolve-Path -LiteralPath (Join-Path $PSScriptRoot '..\..\..\..')).Path
$webPath = 'src/web/elysium-web'
$shellCommit = '7342498ceff01e4f6c35c45e715c9310ff5b18a7'
$previewRelative = 'evidence/generated/identity-web-integration/run-' + [Guid]::NewGuid().ToString('N')
$preview = Join-Path $repo $previewRelative
$zip = Join-Path ([IO.Path]::GetTempPath()) ('elysium-web-' + [Guid]::NewGuid().ToString('N') + '.zip')
$shellPatch = Join-Path $PSScriptRoot 'identity-shell.patch'

Push-Location -LiteralPath $repo
try {
    & git archive --format=zip --output=$zip $shellCommit -- $webPath
    if ($LASTEXITCODE) { throw 'Could not read the frontend commit. Run git fetch origin and retry.' }
    Add-Type -AssemblyName System.IO.Compression.FileSystem
    [IO.Compression.ZipFile]::ExtractToDirectory($zip, $preview)
    & git apply --check --ignore-space-change --directory=$previewRelative -- $shellPatch
    if ($LASTEXITCODE) { throw 'The shell patch did not match the preview.' }
    & git apply --ignore-space-change --directory=$previewRelative -- $shellPatch
    if ($LASTEXITCODE) { throw 'Could not apply the Identity changes to the preview.' }
    $feature = "$webPath/src/features/identity"
    Copy-Item -LiteralPath (Join-Path $repo $feature) -Destination (Join-Path $preview "$webPath/src/features") -Recurse
    Write-Output (Join-Path $preview $webPath)
} finally {
    Pop-Location
    if (Test-Path -LiteralPath $zip) { Remove-Item -LiteralPath $zip }
}
