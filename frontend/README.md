# PeluAR · Frontend

Aplicación web de PeluAR: panel del salón y reserva pública de turnos.

## Stack

- React 19 + TypeScript.
- Vite 8.
- TanStack Router file-based (`src/routes`).
- React Hook Form.
- Tailwind CSS 4.
- Vitest + Testing Library.

## Requisitos

- Node.js 24+.
- API de PeluAR corriendo (por defecto `http://localhost:5186`).
- PostgreSQL con la base y los datos demo cargados.

El frontend **no** accede a PostgreSQL: todo pasa por la API.

## Puesta en marcha

```bash
cd frontend
npm install
cp .env.example .env
npm run dev
```

`.env.example`:

```env
VITE_API_URL=http://localhost:5186
```

Abrir `http://localhost:5173`.

## Probar desde el celular

El celular y la PC tienen que estar en la misma red.

```bash
npm run dev:lan
```

Eso expone Vite en `0.0.0.0`. Buscá la IP local de la PC con `ipconfig`
(por ejemplo `192.168.1.3`) y abrí desde el celular:

```text
http://192.168.1.3:5173/login
```

El frontend usa rutas relativas `/api` en desarrollo y Vite las redirige a
`http://127.0.0.1:5186`; no hace falta exponer la API ni tocar CORS.

Si no carga:

- Permitir **Node.js JavaScript Runtime** en el Firewall de Windows para redes
  privadas y públicas.
- Verificar que el router no tenga aislamiento de clientes (AP isolation).
- Como alternativa, si la PC y el celular tienen Tailscale, usar la IP de
  Tailscale que muestra Vite al iniciar.

## Scripts

| Script | Qué hace |
|---|---|
| `npm run dev` | Servidor de desarrollo con HMR. |
| `npm run build` | Build de producción + chequeo TypeScript. |
| `npm run preview` | Sirve el build. |
| `npm test` | Corre Vitest una vez. |
| `npm run test:watch` | Vitest en modo watch. |

## Acceso del salón

- URL: `http://localhost:5173/login`
- Email: `admin@peluar.local`
- Contraseña: la definida en el user-secret `Seed:AdminPassword` de la API.
  En el entorno local de referencia está anotada en
  `C:\Users\danie\AppData\Local\PeluAR\CREDENCIALES-Y-ARRANQUE.txt` (fuera del repo).

No commitear contraseñas ni archivos `.env` con credenciales.

## Rutas

### Públicas

| Ruta | Pantalla |
|---|---|
| `/` | Landing con acceso a reserva y al panel. |
| `/reservar` | Reserva online: sucursal, servicio, profesional, fecha, horario y datos del cliente. |
| `/mi-turno` | Búsqueda por código de turno + teléfono; muestra el último turno del dispositivo. |
| `/mi-turno/:appointmentId` | Detalle público con cancelación y reprogramación dentro de la ventana de 24 h. |
| `/login` | Ingreso del personal. |

### Panel del salón (`/_app`)

| Ruta | Pantalla |
|---|---|
| `/_app/dashboard` | Agenda diaria, filtros y resumen. |
| `/_app/appointments/new` | Alta manual de turno. |
| `/_app/appointments/:id` | Detalle, marcar atendido, cancelar y reprogramar. |
| `/_app/clients` | Búsqueda de clientes. |
| `/_app/clients/:id` | Ficha, notas e historial. |
| `/_app/catalog` | Sucursales, servicios y profesionales. |
| `/_app/schedules` | Horarios semanales, bloqueos y feriados. |
| `/_app/settings` | Enlaces públicos, estado de WhatsApp y datos del sistema. |

## API consumida

Base: `VITE_API_URL`. El cliente está en `src/lib/api.ts`; agrega el Bearer token
en las rutas privadas y traduce `ProblemDetails` a `ApiError`.

### Autenticación y panel

- `POST /api/auth/login`
- `GET /api/branches`, `POST /api/branches`, `PUT /api/branches/{id}`
- `GET /api/services`, `POST /api/services`, `PUT /api/services/{id}`
- `GET /api/professionals`, `POST /api/professionals`, `PUT /api/professionals/{id}`
- `GET /api/schedules`, `POST /api/schedules`, `DELETE /api/schedules/{id}`
- `GET /api/time-offs`, `POST /api/time-offs`, `DELETE /api/time-offs/{id}`
- `GET /api/clients`, `GET /api/clients/{id}`, `PUT /api/clients/{id}`
- `GET /api/appointments`, `GET /api/appointments/{id}`, `POST /api/appointments`
- `POST /api/appointments/{id}/attended`
- `POST /api/appointments/{id}/cancel`
- `POST /api/appointments/{id}/reschedule`
- `GET /api/appointments/{id}/availability`
- `GET /api/availability?branchId=&serviceId=&professionalId=&date=`

### Públicas

- `GET /api/public/catalog`
- `POST /api/bookings`
- `GET /api/bookings/{id}?phone=`
- `GET /api/bookings/{id}/availability?phone=&date=&professionalId=`
- `POST /api/bookings/{id}/cancel`
- `POST /api/bookings/{id}/reschedule`

La API devuelve fechas en UTC. La conversión a `America/Argentina/Buenos_Aires`
se hace en `src/lib/dates.ts`, que también concentra el formateo de fechas,
horarios y moneda.

## Organización

```text
src/
├── app/
│   ├── pages/          Pantallas que componen los flujos
│   └── router.ts       Router de TanStack
├── components/
│   ├── layout/         DashboardShell y PublicShell
│   └── ui/             Botones, cards, inputs, alerts, skeletons, etc.
├── features/           Un módulo por dominio
│   ├── appointments/
│   ├── auth/
│   ├── availability/
│   ├── branches/
│   ├── catalog/
│   ├── clients/
│   ├── professionals/
│   ├── public-booking/
│   ├── schedules/
│   ├── services/
│   └── time-offs/
├── lib/                Cliente HTTP, fechas y hooks transversales
├── routes/             Rutas file-based
└── test/               Setup y factories de tests
```

Cada feature expone su API pública en `index.ts`. Un feature no importa archivos
internos de otro. El estado de sesión se guarda en `localStorage`; para la
consulta pública, el teléfono se guarda en `sessionStorage` por turno.

## Tests

```bash
npm test
```

Actualmente cubren:

- Login: validación y login exitoso.
- Agenda: resumen/tarjeta y estado vacío.
- Reserva pública: selección de horario, datos del cliente y confirmación.

Los tests mockean la API y el router; no requieren PostgreSQL ni la API levantada.

## Flujo de ramas

- `dev` es la rama de integración.
- El trabajo del MVP vive en `feat/frontend-mvp`.
- Commits: `feat:`, `fix:`, `test:`, `docs:` o `security:` + descripción corta en inglés, con el ID del ticket (`F-12`, `B-24`).
- No commitear `node_modules`, `.env` con credenciales ni secretos.

## Limitaciones conocidas

- Los recordatorios por WhatsApp están deshabilitados; el proveedor real es el
  ticket **B-21** del backend. La pantalla de configuración es un placeholder.
- La consulta pública requiere **código de turno + teléfono**. Por privacidad no
  se listan todos los turnos de un teléfono.
- Las acciones públicas de cancelar/reprogramar dependen de la ventana de 24 h
  que valida la API.
- No hay pagos online, lista de espera ni multi-sucursal en este MVP.
- Los tests son de componentes; todavía no hay E2E con navegador real (F-15 deja
  la base para ampliarlos).
