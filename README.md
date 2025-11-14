# LAMA Members Single App

Aplicación **Blazor Server + ASP.NET Core** para administrar miembros de LAMA desde una única experiencia: un **backend REST** (CRUD, filtros avanzados, import/export CSV, panel de métricas) y la interfaz interactuando con la misma API mediante `HttpClient`.

## Características
- Gestión completa de miembros (`GET/POST/PUT/DELETE` con EF Core + SQLite).
- Búsqueda dinámica, filtros por ciudad/rango y ordenamiento con paginación.
- Dashboard con métricas (crecimiento, rangos, ciudades, insights y reportes sugeridos).
- Exportación CSV (`GET /api/miembros/export`) e importación masiva (`POST /api/miembros/import`).
- Autenticación por cookies lista para integrarse con B2C u otros proveedores sociales.
- Swagger UI incluido para explorar y probar la API (`/swagger` en Development).

## Stack
- [.NET 8 SDK](https://dotnet.microsoft.com/download)
- ASP.NET Core (Web API + Blazor Server)
- Entity Framework Core 8 + SQLite local (`miembros.db`)
- Swagger / Swashbuckle

## Requisitos previos
1. .NET SDK 8 instalado (`dotnet --version` debe ser 8.x).
2. Permisos de escritura en el directorio para que SQLite pueda crear `miembros.db`.
3. (Opcional) Git configurado si deseas clonar o publicar cambios.

## Puesta en marcha local
```powershell
git clone https://github.com/ziuvar/LAMA-HACKATON.git
cd LAMA-HACKATON
dotnet restore        # Restaura las dependencias
dotnet build          # Verifica que la solución compile
dotnet run --project LamaMembers.App.csproj
```

La app quedará disponible en `https://localhost:5005` (y `http://localhost:5006`). El archivo SQLite y los datos seed se generan automáticamente en el primer arranque (`DbInitializer.Seed`).

### Configuración relevante (`appsettings.json`)
| Clave | Descripción |
| --- | --- |
| `ConnectionStrings:DefaultConnection` | Ruta del archivo SQLite (por defecto `miembros.db` en la raíz). |
| `ApiBaseUrl` | Base utilizada por el `MiembroApiClient`; debe coincidir con la URL pública de la API. |
| `AzureAdB2C` | Placeholder para integrar un proveedor externo (no obligatorio en local). |
| `SocialProviders` | IDs/redirects para Google/Facebook; puedes eliminarlos o reemplazarlos con tus credenciales. |

> Consejo: Si quieres reiniciar la data demo, bastará con eliminar `miembros.db` y ejecutar nuevamente `dotnet run`.

## Endpoints principales

| Método | Ruta | Descripción |
| --- | --- | --- |
| `GET` | `/api/miembros` | Lista paginada con filtros `search`, `ciudad`, `rango`, `sort`, `page`, `pageSize`. |
| `GET` | `/api/miembros/{id}` | Obtiene un miembro específico. |
| `POST` | `/api/miembros` | Crea un miembro (requiere payload `MiembroDto`). |
| `PUT` | `/api/miembros/{id}` | Actualiza un registro existente. |
| `DELETE` | `/api/miembros/{id}` | Elimina un miembro. |
| `GET` | `/api/miembros/dashboard` | Retorna `DashboardStatsDto` con métricas. |
| `GET` | `/api/miembros/export` | Exporta la lista actual a CSV (respeta los mismos filtros). |
| `POST` | `/api/miembros/import` | Importa archivo CSV (`multipart/form-data`, campo `file`). |

Toda la superficie se puede inspeccionar desde Swagger navegando a `https://localhost:5005/swagger`.

## Desarrollo
- **Autenticación:** configurada con Cookies para escenarios on-prem, pero la solución expone secciones en `appsettings.json` para futuras integraciones (Azure AD B2C y proveedores sociales).
- **Actualización de esquema:** `DbSchemaUpdater.EnsureColumns` añade columnas faltantes sin necesidad de migraciones manuales.
- **Cliente Blazor:** `Services/MiembroApiClient.cs` consume la API desde los componentes para mantener una sola fuente de verdad.

## Publicación
1. Ajusta la `ApiBaseUrl` y los secretos antes de publicar.
2. Ejecuta `dotnet publish -c Release`.
3. Lleva los artefactos a tu hosting preferido (IIS, contenedor, Azure App Service, etc.).

¡Lista la base para continuar el hackatón! Documenta cualquier cambio futuro aquí para mantener al equipo alineado.
