@echo off
setlocal

cd /d "%~dp0"

echo Cerrando instancia anterior de la app si existe...
taskkill /F /IM prueba.exe >nul 2>nul
taskkill /F /IM Portal.GestionWeb.exe >nul 2>nul

echo Usando PostgreSQL local en 127.0.0.1:5432...

echo Iniciando servidor web...
dotnet run --project "%~dp0source\Portal.GestionWeb\Portal.GestionWeb.csproj" --urls http://localhost:5043

endlocal
