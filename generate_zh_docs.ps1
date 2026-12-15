param(
    [Parameter(ValueFromRemainingArguments = $true)]
    [string[]] $CommandArgs
)

$root = $PSScriptRoot
Push-Location $root
dotnet run --project (Join-Path $root "BaroAutoDocZh") -- @CommandArgs
$exitCode = $LASTEXITCODE
Pop-Location
exit $exitCode
