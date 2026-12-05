# Database First: genera el modelo a partir de TechStoreDB (creada con el script SQL)
# Ejecutar desde la raiz de la solucion.
dotnet ef dbcontext scaffold "Server=localhost;Database=TechStoreDB;Trusted_Connection=True;TrustServerCertificate=True" `
  Microsoft.EntityFrameworkCore.SqlServer `
  --project src/TechStore.Ef `
  --output-dir ModelsDb --context TechStoreDbFirstContext `
  --namespace TechStore.Ef.ModelsDb --context-namespace TechStore.Ef.ModelsDb --force
