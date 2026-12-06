# PeluAR

Sistema de gestión para peluquerías con reserva de turnos online para clientes.

El proyecto combina dos caras del mismo negocio:

- **Gestión interna**: clientes, servicios, profesionales, turnos y horarios.
- **Reservas online**: los clientes eligen servicio, profesional y horario disponible desde la web.

## Stack

| Capa | Tecnología |
|------|------------|
| Backend | C# / ASP.NET Core |
| Frontend | React + Node.js |
| Base de datos | PostgreSQL |
| ORM | Entity Framework Core (Npgsql) |
| Estilos | Tailwind CSS |
| Routing | TanStack Router |
| Formularios | React Hook Form |

## Estructura esperada

```
PeluAR/
├── backend/
│   ├── api/            # Endpoints, controladores, configuración
│   ├── application/    # Casos de uso y servicios
│   ├── crosscutting/   # Utilidades transversales (logging, config, helpers)
│   ├── data/           # EF Core, DbContext, migraciones, repositorios
│   ├── domain/         # Entidades y reglas de negocio
│   └── test/
│       ├── domain/         # Tests de reglas de negocio
│       ├── application/    # Tests de casos de uso
│       ├── data/           # Tests de EF Core / SQLite
│       └── api/            # Tests de endpoints
├── frontend/
│   ├── src/
│   │   ├── features/   # Screaming Architecture: un módulo por dominio
│   │   │   └── appointments/   # clients, services, auth, ...
│   │   │       ├── components/
│   │   │       ├── hooks/
│   │   │       └── services/
│   │   ├── components/
│   │   │   ├── ui/     # Componentes compartidos (Atomic Design como criterio)
│   │   │   └── layout/ # Shell, header, sidebar
│   │   ├── routes/     # Rutas file-based (TanStack Router)
│   │   ├── app/        # Router, providers y páginas generales
│   │   └── lib/        # Cliente HTTP y utilidades
│   └── ...
└── docs/               # Documentación funcional y técnica
```

## Requisitos

- .NET SDK 10
- Node.js 20 o superior

## Puesta en marcha

```bash
# Backend (requiere PostgreSQL y secretos, ver backend/README.md)
dotnet run --project backend/api

# Tests backend
dotnet test

# Frontend
cd frontend
npm install
npm run dev
```

## Flujo de trabajo

- `dev` es la rama de integración; no se trabaja directo sobre ella.
- Cada funcionalidad se desarrolla en una rama corta `feat/...` (o `fix/...` para correcciones).
- Un commit por ticket de backend o frontend. Incluir el ID del ticket y una descripción corta en inglés:
  - `feat: B-12 online booking`
  - `fix: B-16 reschedule window`
- Integrar a `dev` mediante Pull Request.
- No commitear secretos, `node_modules/`, `bin/` ni `obj/`.

## Estado

Backend MVP implementado (API, EF Core/PostgreSQL, auth, agenda, reservas, cancelaciones/reprogramaciones, clientes y recordatorios). Configuración, migraciones y endpoints en [backend/README.md](backend/README.md). El frontend base está creado (React, TanStack Router y Tailwind CSS). Ver [docs/conventions.md](docs/conventions.md) para las convenciones de trabajo.
