
$projects = Get-ChildItem -Path "Years" -Recurse -Filter "*.csproj" |
    Where-Object {
        $_.BaseName -match '^Y\d{4}\.Day\d{2}$'
    }

if (-not $projects) {
    Write-Host "No projects found."
    exit 1
}

$results = @()

foreach ($project in $projects) {
    $projectName = $project.BaseName

    Write-Host "`n========================================"
    Write-Host "Running $projectName..."
    Write-Host "========================================"

    Push-Location $project.DirectoryName

    try {
        dotnet run -c Release -p:OptimizationPreference=Speed

        $exitCode = $LASTEXITCODE

        $results += [PSCustomObject]@{
            Project  = $projectName
            Status   = if ($exitCode -eq 0) { "Success" } else { "Failed" }
            ExitCode = $exitCode
        }
    }
    finally {
        Pop-Location
    }
}

Write-Host "`n========== SUMMARY =========="
$results | Format-Table -AutoSize

$failed = @($results | Where-Object ExitCode -ne 0)

Write-Host "Successfully executed: $($results.Count - $failed.Count)/$($results.Count)"

if ($failed.Count -gt 0) {
    exit 1
}
