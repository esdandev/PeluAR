# PeluAR — Backend

API REST en ASP.NET Core 10 con Entity Framework Core y PostgreSQL. Implementa agenda, catálogo, reservas online, clientes, cancelaciones/reprogramaciones y recordatorios.

## Requisitos

- .NET SDK 10.
- PostgreSQL 16 o superior.
- `dotnet-ef` 10 (`dotnet tool install --global dotnet-ef`).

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
- `WhatsApp:Enabled` (por defecto `false`).

Los secretos se cargan por user-secrets en Development o variables de entorno en otros entornos. Nunca se commitean.

```bash
dotnet user-secrets init --project backend/api
dotnet user-secrets set "ConnectionStrings:Default" "Host=localhost;Database=peluar;Username=peluar;Password=CAMBIAR" --project backend/api
dotnet user-secrets set "Jwt:Key" "UNA_CLAVE_DE_AL_MENOS_32_BYTES" --project backend/api
dotnet user-secrets set "Seed:AdminPassword" "CAMBIAR" --project backend/api
```

Equivalentes por entorno: `ConnectionStrings__Default`, `Jwt__Key`, `Seed__AdminPassword`.

## Base de datos

Crear la base y el usuario (ejemplo):

```sql
CREATE DATABASE peluar;
CREATE USER peluar WITH PASSWORD 'CAMBIAR';
GRANT ALL PRIVILEGES ON DATABASE peluar TO peluar;
-- Conectado a la base peluar:
GRANT ALL ON SCHEMA public TO peluar;
```

Aplicar migraciones:

```bash
# PowerShell
$env:PELUAR_CONNECTION_STRING = "Host=localhost;Database=peluar;Username=peluar;Password=CAMBIAR"
dotnet ef database update --project backend/data --startup-project backend/data
```

El factory de diseño usa `PELUAR_CONNECTION_STRING` o, si no existe, `Host=localhost;Database=peluar` (sin credenciales). Los user-secrets de la API no se leen desde `dotnet ef` con `--startup-project backend/data`.

Migraciones incluidas:

- `InitialCreate`
- `AddAdminUsers`
- `AddAppointmentBufferMinutes`
- `AddUniqueActiveAppointmentStart`
- `AddAppointmentReminders`

La API **no** aplica migraciones automáticamente. Al iniciar, si la base es alcanzable y `Seed:AdminPassword` está configurado, crea tenant/sucursal/admin iniciales de forma idempotente. Si la base no responde, registra un warning y arranca igual.

## Ejecutar

```bash
dotnet run --project backend/api
```

En Development, el perfil abre Swagger en `http://localhost:5186/swagger` (perfil `http`) o `https://localhost:7009/swagger` (perfil `https`).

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
- `GET /api/clients?search=`, `GET|PUT /api/clients/{id}`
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

Cobertura actual: 171 tests (dominio, aplicación, datos y API) al 2026-12-06.

- Los tests de datos y de API usan SQLite en memoria/archivo. La migración y el SQL específico de PostgreSQL se verifican con `dotnet ef migrations script`, no se aplican contra un PostgreSQL real en este entorno.
- Los tests de API usan `WebApplicationFactory`, base SQLite temporal, login real, flujo disponibilidad → reserva → agenda → asistencia, reserva concurrente y aislamiento por tenant.
- Verificar que no haya cambios de modelo pendientes:

```bash
dotnet ef migrations has-pending-model-changes --project backend/data --startup-project backend/data
```

## Decisiones y limitaciones conocidas

- La granularidad de inicio de turnos es de 15 minutos; la duración la define cada servicio y el buffer se suma aparte.
- El filtrado por fecha de disponibilidad, agenda, no-show y recordatorios se hace en memoria para mantener compatibilidad con SQLite en tests. Conviene moverlo a filtros del proveedor cuando crezca el volumen.
- Las reprogramaciones conservan `AppointmentHistory` y reinician los recordatorios enviados.
- No hay pagos online, seña, lista de espera ni walk-ins en el MVP.
- El proyecto usa `Tenant`/`Branch`: un salón puede tener varias sucursales y todos los datos se aíslan por tenant.
