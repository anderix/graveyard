# FileShareReport.ps1
# Recursively walks a directory and outputs a CSV of all files.
# Usage: .\FileShareReport.ps1 C:\path\to\share > report.csv
#
# Author: David M. Anderson
# Built with AI assistance (Claude, Anthropic)

param(
    [Parameter(Position=0)]
    [string]$Path
)

if (-not $Path) {
    Write-Host "Usage: .\FileShareReport.ps1 <path>"
    Write-Host "  Recursively lists all files under <path> as CSV."
    Write-Host "  Example: .\FileShareReport.ps1 \\server\share > report.csv"
    exit 0
}

if (-not (Test-Path $Path)) {
    Write-Error "Path not found: $Path"
    exit 1
}

Get-ChildItem -Path $Path -Recurse -File -ErrorAction SilentlyContinue |
    Select-Object Name, DirectoryName, FullName, CreationTime, LastWriteTime, Length |
    ConvertTo-Csv -NoTypeInformation
