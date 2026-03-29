# Count data in Base64.txt and Original.txt files

Write-Host "=== Data Count Analysis ===" -ForegroundColor Green

# Count Base64 images
try {
    $base64Content = Get-Content "Base64.txt" -Raw -ErrorAction Stop
    $delimiter = "|---|"
    $images = $base64Content -split [regex]::Escape($delimiter)
    $validImages = $images | Where-Object { $_.Trim() -ne "" }
    Write-Host "Base64.txt contains: $($validImages.Count) images" -ForegroundColor Yellow
} catch {
    Write-Host "Error reading Base64.txt: $($_.Exception.Message)" -ForegroundColor Red
}

# Count Original text labels
try {
    $originalLines = Get-Content "Original.txt" -ErrorAction Stop
    $validLabels = $originalLines | Where-Object { $_.Trim() -ne "" -and $_.Trim() -ne "," }
    Write-Host "Original.txt contains: $($validLabels.Count) text labels" -ForegroundColor Yellow
} catch {
    Write-Host "Error reading Original.txt: $($_.Exception.Message)" -ForegroundColor Red
}

# Show first few labels for verification
Write-Host "`nFirst 10 labels from Original.txt:" -ForegroundColor Cyan
$originalLines | Select-Object -First 10 | ForEach-Object { Write-Host "  $_" }

Write-Host "`nAnalysis complete!" -ForegroundColor Green