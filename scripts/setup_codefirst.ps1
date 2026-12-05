# Code First: crea la migracion inicial y la base TechStoreDB_CF
# Ejecutar desde la raiz de la solucion:  ./scripts/setup_codefirst.ps1
dotnet tool install --global dotnet-ef 2>$null
dotnet ef migrations add Inicial --project src/TechStore.Ef --output-dir Migrations
dotnet ef database update --project src/TechStore.Ef
Write-Host "Ahora ejecuta sql/03_seed_TechStoreDB_CF.sql para llenar TechStoreDB_CF."
