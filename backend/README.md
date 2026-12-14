# PeluAR — Backend

API REST en ASP.NET Core 10 con Entity Framework Core y SQLite. Implementa agenda, catálogo, reservas online, clientes, cancelaciones/reprogramaciones y recordatorios.

## Requisitos

- .NET SDK 10.
- `dotnet-ef` 10 para administrar migraciones (`dotnet tool install --global dotnet-ef`).

## Estructura

```
backend/
├── api/            Controllers, autenticación, middleware, hosted services
├── application/    Casos de uso, DTOs, validadores y contratos
├── domain/         Entidades, enums y reglas e invariantes
├── data/           DbContext, configuraciones EF Core, repositorios y migraciones
├── crosscutting/   Utilidades transversales
└── test/
    ├── domain/
    ├── application/
    ├── data/
    └── api/
```

Dependencias: `api → application → domain`; `data` implementa contratos de `domain`/`application`; `crosscutting` no depende de capas de negocio.

## Configuración y secretos

La configuración no secreta vive en `backend/api/appsettings.json`:

- `Jwt:Issuer`, `Jwt:Audience`, `Jwt:ExpiryMinutes`.
- `Seed:TenantName`, `Seed:BranchName`, `Seed:AdminEmail`.
- `Cors:AllowedOrigins`.
- `ReverseProxy:KnownProxies`: direcciones IP de proxies confiables; vacío deshabilita los encabezados reenviados.
- `WhatsApp:Enabled` (por defecto `false`).

Los secretos se cargan por user-secrets en Development o variables de entorno en otros entornos. Nunca se commitean.

```bash
dotnet user-secrets init --project backend/api
dotnet user-secrets set "ConnectionStrings:Default" "Data Source=peluar.db" --project backend/api
dotnet user-secrets set "Jwt:Key" "UNA_CLAVE_DE_AL_MENOS_32_BYTES" --project backend/api
dotnet user-secrets set "Seed:AdminPassword" "CAMBIAR" --project backend/api
```

Equivalentes por entorno: `ConnectionStrings__Default`, `Jwt__Key`, `Seed__AdminPassword`.

## Base de datos

Los feriados nacionales se consultan automáticamente a ArgentinaDatos, una fuente pública no oficial. Se conservan en memoria durante 12 horas; si no es posible consultar los datos de un año, la API responde 503 y no habilita reservas sin verificarlos. Los días puente no se bloquean automáticamente.

La API usa `ConnectionStrings:Default` y, si no está configurada, `Data Source=peluar.db`. La ruta relativa se resuelve desde el directorio de trabajo del proceso. Al iniciarse, crea el archivo si hace falta y aplica las migraciones pendientes; si falla la migración, la API no inicia. El archivo de la base contiene datos de la aplicación y no debe commitearse.

En producción configurá `ConnectionStrings__Default` con una ruta absoluta en un volumen persistente local, fuera de la carpeta publicada, y restringí el acceso al usuario del servicio. La API necesita poder escribir en ese directorio para crear los archivos auxiliares de SQLite. Evitá bases en volúmenes de red o varias instancias de escritura sin validar sus garantías de bloqueo. SQLite admite un escritor a la vez: monitoreá errores de bloqueo y verificá la concurrencia bajo la carga prevista.

Para respaldar una base activa, usá la API de backup de SQLite (por ejemplo con `sqlite3` instalado) y guardá el resultado cifrado en otra ubicación. No copies solo el archivo `.db` mientras la aplicación está escribiendo: podría haber datos pendientes en el WAL.

```bash
sqlite3 /ruta/persistente/peluar.db ".backup '/ruta/backups/peluar-backup.db'"
sqlite3 /ruta/backups/peluar-backup.db "PRAGMA integrity_check;"
```

El resultado de `integrity_check` debe ser `ok`. Programá el backup según el objetivo de pérdida de datos aceptable y probá periódicamente la restauración. Para restaurar, detené todas las instancias de la API, preservá la base actual y sus archivos auxiliares, y restaurá el backup íntegro en la ruta configurada antes de reiniciar. Usá un directorio limpio para no mezclar el backup con un WAL anterior.

Para aplicar migraciones manualmente:

```bash
# PowerShell
$env:PELUAR_CONNECTION_STRING = "Data Source=peluar.db"
dotnet ef database update --project backend/data --startup-project backend/data
```

El factory de diseño usa `PELUAR_CONNECTION_STRING` o, si no existe, `Data Source=peluar.db`. Los user-secrets de la API no se leen desde `dotnet ef` con `--startup-project backend/data`; usá una ruta absoluta para apuntar al mismo archivo que la API.

Migraciones incluidas:

- `InitialSqlite` crea el esquema SQLite inicial.
- `UniqueAdminEmail` establece la unicidad global del email de administrador.

Al iniciar, si `Seed:AdminPassword` está configurado, la API crea tenant/sucursal/admin iniciales de forma idempotente. Un fallo del seed se registra como warning.

## Ejecutar

```bash
dotnet run --project backend/api
```

En Development, el perfil abre Swagger en `http://localhost:5186/swagger` (perfil `http`) o `https://localhost:7009/swagger` (perfil `https`).

## Operación

Detrás de un proxy inverso, configurá únicamente sus IP de conexión directa en `ReverseProxy__KnownProxies__0`, `ReverseProxy__KnownProxies__1`, etc. Se acepta un solo salto `X-Forwarded-For` y `X-Forwarded-Proto` desde esos proxies; sin IP configuradas se ignoran los encabezados. El proxy debe reemplazar los encabezados recibidos del cliente. Esto permite aplicar el rate limit a la IP real sin confiar en encabezados arbitrarios.

`GET /health/live` comprueba que el proceso responde y `GET /health/ready` comprueba la conexión SQLite; ambos son anónimos y no exponen detalles. Restringí su acceso en el proxy si la infraestructura lo requiere. Recolectá los logs de la API y alertá por fallos de inicio, errores de base, bloqueos y respuestas 5xx. La configuración de logging HTTP no registra cuerpos, headers ni query strings. El workflow de GitHub Actions ejecuta los tests, el build frontend y la auditoría NuGet en cada push y pull request.

## Autenticación

- `POST /api/auth/login` con `{ "email": "...", "password": "..." }`.
- Devuelve `{ token, expiresAt, email, tenantId }`.
- Enviar `Authorization: Bearer <token>`.
- Único rol: `admin`. Los profesionales no inician sesión.
- Todos los controllers requieren autenticación por defecto; solo los endpoints públicos están marcados `[AllowAnonymous]`.

Rate limits por IP: login 5/min y reservas 10/min. Al exceder, `429` con `code = rate_limit_exceeded`.

## Endpoints

Públicos:

- `GET /api/availability?branchId=&serviceId=&professionalId=&date=YYYY-MM-DD`
- `POST /api/bookings`
- `POST /api/bookings/{id}/cancel`
- `POST /api/bookings/{id}/reschedule`

Dashboard (JWT `admin`):

- `GET|POST /api/branches`, `GET|PUT /api/branches/{id}`
- `GET|POST /api/services`, `GET|PUT /api/services/{id}`
- `GET|POST /api/professionals`, `GET|PUT /api/professionals/{id}`
- `GET|POST /api/schedules`, `GET|DELETE /api/schedules/{id}`
- `GET|POST /api/time-offs`, `GET|DELETE /api/time-offs/{id}`
- `GET /api/clients?search=&offset=0&limit=100`, `GET|PUT /api/clients/{id}` (límite entre 1 y 100; paginación ordenada por nombre e ID).
- `GET /api/appointments?branchId=&date=&professionalId=&status=`
- `GET /api/appointments/{id}`
- `POST /api/appointments` (alta manual)
- `POST /api/appointments/{id}/attended`
- `POST /api/appointments/{id}/cancel`
- `POST /api/appointments/{id}/reschedule`

No hay `DELETE` para sucursales, servicios, profesionales, clientes ni turnos con historial: se desactivan o cancelan.

## Errores

Todas las respuestas de error usan `ProblemDetails` (`application/problem+json`) con un campo `code` estable y mensajes en español. Códigos HTTP: `400`, `401`, `403`, `404`, `405`, `409`, `429`, `500`.

Códigos: `validation_error`, `invalid_request`, `unauthorized`, `forbidden`, `not_found`, `conflict`, `business_rule_violation`, `concurrency_conflict`, `data_conflict`, `rate_limit_exceeded`, `internal_error`.

No se exponen stack traces, hashes ni datos internos.

## Jobs y notificaciones

- **No-show**: barrido al iniciar y cada 5 minutos; marca `no_show` los turnos `scheduled`/`confirmed` que siguen activos 2 horas después de `startAt`.
- **Recordatorios WhatsApp**: barrido al iniciar y cada 5 minutos; envía a 24 h y 5 h del turno, de forma idempotente. `WhatsApp:Enabled=false` por defecto.
  - `IWhatsAppSender` es el punto de integración. La implementación actual (`LoggingWhatsAppSender`) solo registra un warning con el teléfono enmascarado y devuelve fallo; **no envía mensajes reales**.
  - Para producción: implementar el proveedor, registrarlo en DI y habilitar `WhatsApp:Enabled=true`.

## Tests

```bash
dotnet test
```

Cobertura actual: 190 tests (dominio, aplicación, datos y API) al 2026-12-14.

- Los tests de datos usan SQLite en memoria y los de API usan SQLite en archivo con las migraciones y la configuración de servicios reales.
- Los tests de API usan `WebApplicationFactory`, base SQLite temporal, login real, flujo disponibilidad → reserva → agenda → asistencia, reserva concurrente y aislamiento por tenant.
- Verificar que no haya cambios de modelo pendientes:

```bash
dotnet ef migrations has-pending-model-changes --project backend/data --startup-project backend/data
```

## Decisiones y limitaciones conocidas

- La granularidad de inicio de turnos es de 15 minutos; la duración la define cada servicio y el buffer se suma aparte.
- El filtrado por fecha de disponibilidad, agenda, no-show y recordatorios se hace en memoria para mantener compatibilidad con SQLite. Conviene revisar filtros y paginación cuando crezca el volumen.
- Las reprogramaciones conservan `AppointmentHistory` y reinician los recordatorios enviados.
- No hay pagos online, seña, lista de espera ni walk-ins en el MVP.
- El proyecto usa `Tenant`/`Branch`: un salón puede tener varias sucursales y todos los datos se aíslan por tenant.
