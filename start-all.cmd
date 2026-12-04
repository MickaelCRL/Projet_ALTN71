@echo off
cd /d "%~dp0"

echo Starting PostgreSQL...
docker start repairit-postgres >nul 2>&1 || docker run -d --name repairit-postgres -e POSTGRES_PASSWORD=postgres -p 5432:5432 postgres:17 >nul || exit /b 1

:wait_postgres
docker exec repairit-postgres pg_isready -h 127.0.0.1 -q >nul 2>&1 || (timeout /t 1 /nobreak >nul & goto wait_postgres)

echo Building RepairIT...
dotnet build RepairIT.sln || exit /b 1

start "RepairIT.CatalogService" dotnet run --no-build --project src\RepairIT.CatalogService
start "RepairIT.UserService" dotnet run --no-build --project src\RepairIT.UserService
start "RepairIT.CustomerService" dotnet run --no-build --project src\RepairIT.CustomerService
start "RepairIT.RepairService" dotnet run --no-build --project src\RepairIT.RepairService
start "RepairIT.SalesService" dotnet run --no-build --project src\RepairIT.SalesService
start "RepairIT.Client" dotnet run --no-build --project src\RepairIT.Client

echo All services are starting. Client: http://localhost:5000
