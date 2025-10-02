# API Testing for data verification
Write-Host "=== API Testing ===" -ForegroundColor Green

# Function to perform HTTP request
function Test-Api {
    param(
        [string]$Url,
        [string]$ServiceName
    )
    
    try {
        Write-Host "`nTesting $ServiceName ($Url):" -ForegroundColor Yellow
        $response = Invoke-RestMethod -Uri $Url -Method GET -TimeoutSec 10
        Write-Host "✓ $ServiceName is working" -ForegroundColor Green
        return $true
    }
    catch {
        Write-Host "✗ $ServiceName is not responding: $($_.Exception.Message)" -ForegroundColor Red
        return $false
    }
}

# Test main services
$services = @(
    @{Url="http://localhost:5000"; Name="Auth Service"},
    @{Url="http://localhost:5006"; Name="Client Service"},
    @{Url="http://localhost:5008"; Name="Room Service"},
    @{Url="http://localhost:5010"; Name="Accom Service"},
    @{Url="http://localhost:5002"; Name="Booking Service"},
    @{Url="http://localhost:5181"; Name="Web Gateway"}
)

foreach ($service in $services) {
    Test-Api -Url $service.Url -ServiceName $service.Name
}

Write-Host "`n=== Testing completed ===" -ForegroundColor Green