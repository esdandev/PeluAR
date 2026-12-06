# PeluAR

Sistema de gestión para peluquerías con reserva de turnos online para clientes.

El proyecto combina dos caras del mismo negocio:

- **Gestión interna**: clientes, servicios, profesionales, turnos, horarios y caja.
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
│       ├── data/           # Tests de EF Core / PostgreSQL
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

- .NET SDK 8.0 o superior
- Node.js 20 o superior

## Puesta en marcha

```bash
# Backend
dotnet run --project backend

# Frontend
cd frontend
npm install
npm run dev
```

> El repositorio está en etapa inicial: la estructura y los comandos se ajustan a medida que se crean los proyectos.

## Estado

En desarrollo. Frontend base creado (React, TanStack Router y Tailwind CSS); backend pendiente. Ver [docs/conventions.md](docs/conventions.md) para las convenciones de trabajo.
