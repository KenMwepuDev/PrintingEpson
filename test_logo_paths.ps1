# Test logo path resolution
Write-Host "Testing Logo Path Resolution" -ForegroundColor Green
Write-Host "=============================" -ForegroundColor Green
Write-Host ""

# Get current directory
$currentDir = Get-Location
Write-Host "Current Directory: $currentDir" -ForegroundColor Yellow

# Test different logo paths
$logoPaths = @(
    "images/logo.png",
    "PrintingEpson/images/logo.png",
    ".\images\logo.png",
    ".\PrintingEpson\images\logo.png"
)

Write-Host "Testing logo file existence:" -ForegroundColor Cyan
foreach ($path in $logoPaths) {
    $fullPath = Join-Path $currentDir $path
    if (Test-Path $fullPath) {
        Write-Host "✓ Found: $fullPath" -ForegroundColor Green
    } else {
        Write-Host "✗ Not found: $fullPath" -ForegroundColor Red
    }
}

Write-Host ""
Write-Host "Testing from PrintingEpson directory:" -ForegroundColor Cyan
Set-Location "PrintingEpson"
$currentDir = Get-Location
Write-Host "Current Directory: $currentDir" -ForegroundColor Yellow

foreach ($path in $logoPaths) {
    $fullPath = Join-Path $currentDir $path
    if (Test-Path $fullPath) {
        Write-Host "✓ Found: $fullPath" -ForegroundColor Green
    } else {
        Write-Host "✗ Not found: $fullPath" -ForegroundColor Red
    }
}

Write-Host ""
Write-Host "Logo path test completed!" -ForegroundColor Green
