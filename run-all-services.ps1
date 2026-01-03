# PowerShell script to run all microservices in separate windows
# This script opens each service in a new PowerShell window

Write-Host "========================================" -ForegroundColor Cyan
Write-Host "Starting All Microservices" -ForegroundColor Cyan
Write-Host "========================================" -ForegroundColor Cyan
Write-Host ""

$scriptPath = Split-Path -Parent $MyInvocation.MyCommand.Path
Set-Location $scriptPath

# Function to start a service in a new window
function Start-ServiceInWindow {
    param(
        [string]$ServiceName,
        [string]$ServicePath,
        [string]$Port
    )
    
    Write-Host "Starting $ServiceName on port $Port..." -ForegroundColor Yellow
    
    $serviceFullPath = Join-Path $scriptPath $ServicePath
    $command = "cd '$serviceFullPath'; dotnet run"
    
    Start-Process powershell -ArgumentList "-NoExit", "-Command", $command
    
    Start-Sleep -Seconds 2
    Write-Host "  $ServiceName started" -ForegroundColor Green
}

Write-Host "Starting services in the following order:" -ForegroundColor White
Write-Host "  1. AuthService (Port 5163)" -ForegroundColor Gray
Write-Host "  2. SearchService (Port 5234)" -ForegroundColor Gray
Write-Host "  3. EmployeeService (Port 5110)" -ForegroundColor Gray
Write-Host "  4. SkillService (Port 5212)" -ForegroundColor Gray
Write-Host "  5. ApiGateway (Port 5112)" -ForegroundColor Gray
Write-Host ""

# Start services in recommended order
Start-ServiceInWindow -ServiceName "AuthService" -ServicePath "AuthService" -Port "5163"
Start-ServiceInWindow -ServiceName "SearchService" -ServicePath "SearchService" -Port "5234"
Start-ServiceInWindow -ServiceName "EmployeeService" -ServicePath "EmployeeService" -Port "5110"
Start-ServiceInWindow -ServiceName "SkillService" -ServicePath "SkillService" -Port "5212"
Start-ServiceInWindow -ServiceName "ApiGateway" -ServicePath "ApiGateway" -Port "5112"

Write-Host ""
Write-Host "========================================" -ForegroundColor Cyan
Write-Host "All services started!" -ForegroundColor Green
Write-Host "========================================" -ForegroundColor Cyan
Write-Host ""
Write-Host "Service URLs:" -ForegroundColor White
Write-Host "  ApiGateway:    http://localhost:5112/swagger" -ForegroundColor Cyan
Write-Host "  AuthService:   http://localhost:5163/swagger" -ForegroundColor Cyan
Write-Host "  EmployeeService: http://localhost:5110/swagger" -ForegroundColor Cyan
Write-Host "  SkillService:  http://localhost:5212/swagger" -ForegroundColor Cyan
Write-Host "  SearchService: http://localhost:5234/swagger" -ForegroundColor Cyan
Write-Host ""
Write-Host "Note: Each service is running in a separate window." -ForegroundColor Yellow
Write-Host "      Close individual windows to stop specific services." -ForegroundColor Yellow
Write-Host ""
Write-Host "Press Enter to exit this script (services will continue running)..." -ForegroundColor Gray
Read-Host
