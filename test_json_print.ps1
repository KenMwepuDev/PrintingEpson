# PowerShell script to test JSON print requests
Write-Host "Testing JSON Print Request with Receipt Data" -ForegroundColor Green
Write-Host "===========================================" -ForegroundColor Green
Write-Host ""

# Test simple print command (GET)
Write-Host "Testing simple print command (GET)..." -ForegroundColor Yellow
try {
    $response = Invoke-WebRequest -Uri "http://localhost:8080/?command=print" -Method GET
    Write-Host "Response: $($response.Content)" -ForegroundColor Cyan
} catch {
    Write-Host "Error: $($_.Exception.Message)" -ForegroundColor Red
}
Write-Host ""

# Test simple print command (POST)
Write-Host "Testing simple print command (POST)..." -ForegroundColor Yellow
try {
    $response = Invoke-WebRequest -Uri "http://localhost:8080/" -Method POST -Body "print" -ContentType "text/plain"
    Write-Host "Response: $($response.Content)" -ForegroundColor Cyan
} catch {
    Write-Host "Error: $($_.Exception.Message)" -ForegroundColor Red
}
Write-Host ""

# Test JSON print request with custom receipt data
Write-Host "Testing JSON print request with custom receipt data..." -ForegroundColor Yellow
$jsonData = @{
    command = "print"
    receipt = @{
        storeName = "My Custom Store"
        storeAddress = "123 Main St, City, State"
        storePhone = "(555) 123-4567"
        receiptNumber = "R20241201001"
        date = "2024-12-01T10:30:00"
        items = @(
            @{
                name = "Coffee"
                quantity = 2
                price = 3.50
                total = 7.00
            },
            @{
                name = "Sandwich"
                quantity = 1
                price = 8.99
                total = 8.99
            }
        )
        subtotal = 15.99
        tax = 1.28
        total = 17.27
        footerMessage = "Thank you for your business!"
    }
} | ConvertTo-Json -Depth 3

try {
    $response = Invoke-WebRequest -Uri "http://localhost:8080/" -Method POST -Body $jsonData -ContentType "application/json"
    Write-Host "Response: $($response.Content)" -ForegroundColor Cyan
} catch {
    Write-Host "Error: $($_.Exception.Message)" -ForegroundColor Red
}
Write-Host ""

# Test JSON print request with minimal data
Write-Host "Testing JSON print request with minimal data..." -ForegroundColor Yellow
$minimalJsonData = @{
    command = "print"
    receipt = @{
        items = @(
            @{
                name = "Test Item"
                quantity = 1
                price = 10.00
                total = 10.00
            }
        )
        subtotal = 10.00
        tax = 0.00
        total = 10.00
    }
} | ConvertTo-Json -Depth 3

try {
    $response = Invoke-WebRequest -Uri "http://localhost:8080/" -Method POST -Body $minimalJsonData -ContentType "application/json"
    Write-Host "Response: $($response.Content)" -ForegroundColor Cyan
} catch {
    Write-Host "Error: $($_.Exception.Message)" -ForegroundColor Red
}
Write-Host ""

# Test status command
Write-Host "Testing status command..." -ForegroundColor Yellow
try {
    $response = Invoke-WebRequest -Uri "http://localhost:8080/?command=status" -Method GET
    Write-Host "Response: $($response.Content)" -ForegroundColor Cyan
} catch {
    Write-Host "Error: $($_.Exception.Message)" -ForegroundColor Red
}
Write-Host ""

Write-Host "All tests completed!" -ForegroundColor Green
Read-Host "Press Enter to continue"
