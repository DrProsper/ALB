[CmdletBinding()]
param()

$ErrorActionPreference = 'Stop'

$inventoryDirectory = Split-Path -Parent $PSScriptRoot
$exportDirectory = Join-Path $inventoryDirectory 'VBA'
$indexDirectory = Join-Path $inventoryDirectory 'obj\VbaSearch'
$exportExtensions = @('.bas', '.cls')
$indexSuffix = '.md'

$exports = @(Get-ChildItem -LiteralPath $exportDirectory -File |
    Where-Object Extension -in $exportExtensions)
$null = [IO.Directory]::CreateDirectory($indexDirectory)
$indexNames = [System.Collections.Generic.HashSet[string]]::new([StringComparer]::OrdinalIgnoreCase)

foreach ($export in $exports) {
    # The final .md suffix makes codebase-memory admit the file as text. Copying bytes preserves line numbers.
    $indexName = $export.Name + $indexSuffix
    $null = $indexNames.Add($indexName)
    $destination = Join-Path $indexDirectory $indexName
    $temporaryCopy = Join-Path $indexDirectory ('.' + [Guid]::NewGuid().ToString('N') + '.tmp')

    try {
        [IO.File]::Copy($export.FullName, $temporaryCopy)
        if ([IO.File]::Exists($destination)) {
            [IO.File]::Replace($temporaryCopy, $destination, [NullString]::Value)
        } else {
            [IO.File]::Move($temporaryCopy, $destination)
        }
    } finally {
        [IO.File]::Delete($temporaryCopy)
    }
}

foreach ($copy in Get-ChildItem -LiteralPath $indexDirectory -File) {
    $exportExtension = [IO.Path]::GetExtension($copy.BaseName)
    if ($copy.Extension -eq $indexSuffix -and $exportExtension -in $exportExtensions -and
        -not $indexNames.Contains($copy.Name)) {
        Remove-Item -LiteralPath $copy.FullName
    }
}

[pscustomobject]@{
    IndexDirectory = $indexDirectory
    Files = $exports.Count
}
