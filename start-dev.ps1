$ErrorActionPreference = "Stop"

$projectPath = Join-Path $PSScriptRoot "source\Portal.GestionWeb\Portal.GestionWeb.csproj"
$projectExe = Join-Path $PSScriptRoot "source\Portal.GestionWeb\bin\Debug\net8.0\Portal.GestionWeb.exe"
$runningProject = Get-Process -Name "Portal.GestionWeb" -ErrorAction SilentlyContinue |
    Where-Object { $_.Path -eq $projectExe }

if ($runningProject) {
    Write-Host "Cerrando instancia anterior de la app..."
    $runningProject | Stop-Process -Force
    Start-Sleep -Seconds 1
}

Write-Host "Usando PostgreSQL local en 127.0.0.1:5432..."
dotnet run --project $projectPath --urls http://localhost:5043
