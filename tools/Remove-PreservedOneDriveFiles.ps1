<#
.SYNOPSIS
  Removes from OneDrive the Multimine files that are now preserved in this
  git repository.

.DESCRIPTION
  Reads history/file-metadata.csv from the history branches. For each row
  whose original_location is a file in OneDrive, the file is removed only if
  all of these hold:
    - it still exists,
    - its size and SHA-256 match the CSV row,
    - its exact bytes are a blob in one of the history branches
      (checked with `git hash-object --no-filters`).
  Files that were changed on the way in (the visitor logs, whose IP addresses
  were masked) never match and are never removed.

  Without -Delete it only reports what it would do. With -Delete, files go to
  the Windows Recycle Bin (and so the OneDrive recycle bin), not deleted
  outright. Every run writes a CSV report next to this script.

  Push the branches to GitHub before running with -Delete, so the files exist
  somewhere other than this one clone.

.PARAMETER Delete
  Actually send the matching files to the Recycle Bin.

.PARAMETER RemoveEmptyFolders
  After deleting, also remove folders that the deletions left empty.

.EXAMPLE
  .\tools\Remove-PreservedOneDriveFiles.ps1
  Dry run: lists what would be removed.

.EXAMPLE
  .\tools\Remove-PreservedOneDriveFiles.ps1 -Delete
#>
[CmdletBinding()]
param(
    [switch]$Delete,
    [switch]$RemoveEmptyFolders,
    [string[]]$Branches = @('history/src-evolution', 'history/csharp', 'website/2003', 'website/2006'),
    [string]$OneDriveRoot = $env:OneDrive
)

$ErrorActionPreference = 'Stop'
$repo = Split-Path -Parent $PSScriptRoot
Push-Location $repo
try {
    if (-not $OneDriveRoot -or -not (Test-Path -LiteralPath $OneDriveRoot)) {
        throw "OneDrive folder not found: '$OneDriveRoot'"
    }

    # 1. Every blob in the history branches.
    Write-Host "Reading git objects from: $($Branches -join ', ')"
    $blobs = [System.Collections.Generic.HashSet[string]]::new()
    git rev-list --objects @Branches | ForEach-Object { [void]$blobs.Add(($_ -split ' ', 2)[0]) }
    if ($LASTEXITCODE -ne 0) { throw 'git rev-list failed. Are all the branches present?' }

    # 2. Every OneDrive file listed in the metadata CSVs (one row per file).
    $rows = @{}
    foreach ($b in $Branches) {
        $csv = git show "${b}:history/file-metadata.csv" 2>$null
        if ($LASTEXITCODE -ne 0) { Write-Warning "No history/file-metadata.csv on $b"; continue }
        foreach ($r in ($csv | ConvertFrom-Csv)) {
            if ($r.original_location -notlike 'OneDrive/*') { continue }
            if ($r.original_location -like '*(IP addresses masked)*') { continue }
            $rel = $r.original_location.Substring('OneDrive/'.Length)
            if (-not $rows.ContainsKey($rel)) { $rows[$rel] = $r }
        }
    }
    Write-Host "OneDrive files listed in the metadata: $($rows.Count)"

    # 3. Check each file and act.
    Add-Type -AssemblyName Microsoft.VisualBasic
    $report = foreach ($rel in ($rows.Keys | Sort-Object)) {
        $r = $rows[$rel]
        $full = Join-Path $OneDriveRoot ($rel -replace '/', '\')
        $status = $null
        if (-not (Test-Path -LiteralPath $full -PathType Leaf)) {
            $status = 'missing (already gone)'
        } else {
            $item = Get-Item -LiteralPath $full -Force
            if ($item.Length -ne [int64]$r.size) {
                $status = 'KEPT: size differs from CSV'
            } elseif ((Get-FileHash -LiteralPath $full -Algorithm SHA256).Hash -ne $r.sha256.ToUpper()) {
                $status = 'KEPT: SHA-256 differs from CSV'
            } else {
                $blob = (git hash-object --no-filters -- "$full").Trim()
                if (-not $blobs.Contains($blob)) {
                    $status = 'KEPT: bytes not found in git'
                } elseif ($Delete) {
                    [Microsoft.VisualBasic.FileIO.FileSystem]::DeleteFile($full,
                        [Microsoft.VisualBasic.FileIO.UIOption]::OnlyErrorDialogs,
                        [Microsoft.VisualBasic.FileIO.RecycleOption]::SendToRecycleBin)
                    $status = 'removed (Recycle Bin)'
                } else {
                    $status = 'would remove'
                }
            }
        }
        [pscustomobject]@{ status = $status; onedrive_path = $full; repo_path = $r.repo_path; stage = $r.stage }
    }

    if ($Delete -and $RemoveEmptyFolders) {
        $dirs = $report | Where-Object status -like 'removed*' |
            ForEach-Object { Split-Path -Parent $_.onedrive_path } | Sort-Object -Unique -Descending
        foreach ($d in $dirs) {
            while ($d -and $d.Length -gt $OneDriveRoot.Length -and (Test-Path -LiteralPath $d) -and
                   -not (Get-ChildItem -LiteralPath $d -Force)) {
                Remove-Item -LiteralPath $d -Force
                $d = Split-Path -Parent $d
            }
        }
    }

    $stamp = Get-Date -Format 'yyyyMMdd-HHmmss'
    $out = Join-Path $PSScriptRoot "onedrive-cleanup-$stamp.csv"
    $report | Export-Csv -NoTypeInformation -Encoding utf8 -LiteralPath $out
    $report | Group-Object status | Sort-Object Name | Format-Table Count, Name -AutoSize
    Write-Host "Report: $out"
    if (-not $Delete) { Write-Host 'Dry run only. Run again with -Delete to send these files to the Recycle Bin.' }
}
finally {
    Pop-Location
}
