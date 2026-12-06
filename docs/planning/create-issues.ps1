<#
Creates GitHub labels, milestones and issues from docs/planning.

  Dry run (default):  .\docs\planning\create-issues.ps1
  Create for real:    .\docs\planning\create-issues.ps1 -Apply

Requires the GitHub CLI (gh), signed in with `gh auth login`, and must be run
from inside the cloned repository. Existing issues with the same title are skipped.
Not yet tested against your account: read the dry-run output first.
#>
param([switch]$Apply)
$ErrorActionPreference = 'Stop'
$planning = $PSScriptRoot
$meta = Import-Csv (Join-Path $planning 'ticket-meta.csv')

function Run([string]$what, [scriptblock]$action) {
    if ($Apply) { & $action } else { Write-Host "[dry run] $what" }
}

# Labels
$labels = @('ticket', 'spike') + ($meta | ForEach-Object { $_.epic } | Sort-Object -Unique)
foreach ($l in $labels) {
    Run "label $l" { gh label create $l --force | Out-Null }
}

# Milestones
$existingMilestones = @(gh api "repos/{owner}/{repo}/milestones?state=all&per_page=100" | ConvertFrom-Json | ForEach-Object { $_.title })
foreach ($m in ($meta | ForEach-Object { $_.milestone } | Sort-Object -Unique)) {
    if ($existingMilestones -contains $m) { Write-Host "milestone exists: $m"; continue }
    Run "milestone $m" { gh api "repos/{owner}/{repo}/milestones" -f "title=$m" | Out-Null }
}

# Issues
$existingIssues = @(gh issue list --state all --limit 500 --json title | ConvertFrom-Json | ForEach-Object { $_.title })
foreach ($row in $meta) {
    $file = Get-ChildItem (Join-Path $planning 'tickets') -Filter "$($row.id)-*.md" | Select-Object -First 1
    if (-not $file) { Write-Warning "No ticket file for $($row.id)"; continue }
    $lines = Get-Content $file.FullName -Encoding UTF8
    $title = $lines[0] -replace '^#\s*', ''
    if ($existingIssues -contains $title) { Write-Host "issue exists: $title"; continue }
    $bodyPath = Join-Path ([System.IO.Path]::GetTempPath()) ("issue-" + $row.id + ".md")
    [System.IO.File]::WriteAllLines($bodyPath, [string[]]($lines | Select-Object -Skip 1), (New-Object System.Text.UTF8Encoding $false))
    $issueLabels = @('ticket', $row.epic)
    if ($title -like '*Spike*') { $issueLabels += 'spike' }
    $labelArg = $issueLabels -join ','
    $milestone = $row.milestone
    Run "issue: $title [$labelArg] milestone '$milestone'" {
        gh issue create --title $title --body-file $bodyPath --label $labelArg --milestone $milestone | Out-Null
    }
    Remove-Item $bodyPath -Force
}
Write-Host "Done. Mode: $(if ($Apply) { 'APPLIED' } else { 'DRY RUN (no changes made)' })"
