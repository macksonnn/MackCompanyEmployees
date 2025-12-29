# Script para testar conexão com SQL Server
# Execute: .\scripts\test-connection.ps1

$server = "localhost,1433"
$database = "CompanyEmployees"
$username = "sa"
$password = "YourStrong@Passw0rd"

Write-Host "Testando conexão com SQL Server..." -ForegroundColor Yellow
Write-Host "Servidor: $server" -ForegroundColor Cyan
Write-Host "Banco: $database" -ForegroundColor Cyan
Write-Host "Usuário: $username" -ForegroundColor Cyan
Write-Host ""

# Teste via docker exec
Write-Host "Testando via Docker exec..." -ForegroundColor Yellow
$result = docker exec company-employees-sqlserver /opt/mssql-tools18/bin/sqlcmd -S localhost -U sa -P 'YourStrong@Passw0rd' -C -Q "SELECT @@VERSION" 2>&1
if ($LASTEXITCODE -eq 0) {
    Write-Host "✓ Conexão via Docker exec: OK" -ForegroundColor Green
} else {
    Write-Host "✗ Conexão via Docker exec: FALHOU" -ForegroundColor Red
    Write-Host $result
}

Write-Host ""
Write-Host "Para conectar usando SSMS ou Azure Data Studio:" -ForegroundColor Yellow
Write-Host "Servidor: $server" -ForegroundColor White
Write-Host "Autenticação: SQL Server Authentication" -ForegroundColor White
Write-Host "Usuário: $username" -ForegroundColor White
Write-Host "Senha: $password" -ForegroundColor White
Write-Host "Banco de dados: $database" -ForegroundColor White
Write-Host ""
Write-Host "Connection String:" -ForegroundColor Yellow
Write-Host "Server=$server;Database=$database;User Id=$username;Password=$password;TrustServerCertificate=True;" -ForegroundColor White

