# AGENTS.md

Guía para agentes de IA y colaboradores que trabajen en PeluAR.

## Contexto del producto

PeluAR es un sistema de gestión de peluquería con reserva de turnos online.
Dos públicos: el personal del local (gestión) y los clientes (reservas).
Todo cambio debe considerar ambos flujos cuando corresponda.

## Stack

- Backend: C# / ASP.NET Core (API REST).
- Frontend: React + Node.js.
- Routing: TanStack Router (file-based).
- Base de datos: SQLite (EF Core con proveedor SQLite).
- ORM: Entity Framework Core. Prisma no es compatible con .NET: no usarlo.

## Estructura

```
backend/
├── api/            Endpoints y controladores (capa de entrada)
├── application/    Casos de uso y servicios
├── crosscutting/   Utilidades transversales (logging, config, helpers)
├── data/           EF Core: DbContext, migraciones, repositorios
├── domain/         Entidades y reglas de negocio
└── test/
    ├── domain/         Tests de reglas de negocio
    ├── application/    Tests de casos de uso
    ├── data/           Tests de EF Core / SQLite
    └── api/            Tests de endpoints
frontend/
├── src/features/        Screaming Architecture: un módulo por dominio
├── src/components/ui/   Componentes compartidos (Atomic Design como criterio)
├── src/components/layout/ Estructura de pantalla: shell, header, sidebar
├── src/routes/          Rutas file-based de TanStack Router
├── src/app/             Router, providers y páginas generales
└── src/lib/             Cliente HTTP y utilidades
docs/               Documentación
```

Dependencias entre capas: `api` → `application` → `domain`; `data` implementa contratos de `domain`/`application`; `crosscutting` no depende de capas de negocio. El frontend consume la API, nunca accede a la base de datos.

## Exploración del código

- Antes de recorrer o leer archivos del proyecto, consultar siempre el grafo existente en [`graphify-out/`](graphify-out/) (por ejemplo [`graphify-out/GRAPH_REPORT.md`](graphify-out/GRAPH_REPORT.md) y [`graphify-out/graph.json`](graphify-out/graph.json)) para ubicar módulos, dependencias y símbolos relevantes sin leer todo el repositorio.

## Comandos

```bash
dotnet run --project backend/api    # API
dotnet test                         # Tests backend
cd frontend && npm install          # Instalar frontend
cd frontend && npm run dev          # Frontend en desarrollo
cd frontend && npm test             # Tests frontend
```

## Convenciones

Documento canónico: [docs/conventions.md](docs/conventions.md). Resumen operativo:

- Todo el código, nombres y comentarios en inglés; textos de UI y mensajes al usuario en español.
- Clases, entidades, DTOs y componentes en PascalCase e inglés, con el mismo nombre en backend y frontend; funciones en camelCase.
- Comentarios simples en inglés; firmas de funciones en una línea, sin un parámetro por línea.
- Ponytail: el mínimo código que resuelve la tarea. Un subagente implementa, otro verifica y otro testea; sin sobretestear.
- Backend: controllers delgados, lógica en servicios, DTOs para entrada/salida (no exponer entidades EF).
- FluentValidation para validar requests/DTOs; dependencias inyectadas por interfaz y registradas en DI (nada de `new` para servicios/repositorios).
- Errores de API con `ProblemDetails` y códigos HTTP correctos.
- Frontend: componentes funcionales, TypeScript, sin llamadas HTTP fuera de la capa de servicios.
- Skeletons al cargar datos en pantallas que consumen la API; sin spinners genéricos.
- TanStack Router con rutas file-based en `src/routes` (`@tanstack/router-plugin` genera `src/routeTree.gen.ts`, que no se edita a mano) y React Hook Form para todos los formularios.
- Tailwind CSS para estilos, con los tokens de diseño en el tema; sin CSS suelto salvo estilos globales.
- Mobile first: diseño y validación en viewport de celular (~390px); toda prueba visual se muestra en DevTools con tamaño de celular.
- Screaming Architecture: cada dominio en `src/features/<feature>/` (con sus `components`, `hooks`, `services` internos). No crear carpetas globales por tipo.
- Un feature no importa código interno de otro; solo a través de su API pública (`index.ts`).
- Atomic Design como criterio de composición, no como taxonomía de carpetas: componentes compartidos en `src/components/ui`; estructura de pantalla en `src/components/layout`. No crear `atoms/`, `molecules/`, etc.
- Extraer un componente a compartido solo cuando se reutiliza; lo específico de un dominio se queda en su feature.
- Páginas generales en `src/app/pages`; una página compone y conecta rutas, sin lógica de negocio.
- Fechas y horarios en UTC en la API; la conversión a hora local (America/Argentina/Buenos_Aires) es responsabilidad del frontend.
- No agregar dependencias sin justificarlo.
- Validar siempre en el borde: entradas de API y formularios.

## Kanban

- Tableros de Obsidian: `C:\Users\danie\Desktop\Second Brain\00 - Projects\00 - Kanban\02 - PeluAR` (backend y frontend).
- Para cada cambio de código, corrección de errores o tarea de desarrollo, crear un ticket en el kanban si todavía no existe uno para ese trabajo; reutilizar el ticket existente para evitar duplicados.
- Al comenzar el trabajo, mover el ticket a `In progress`. Al terminar la implementación y las verificaciones correspondientes, moverlo a `Done`.

## Tests

- Un cambio de lógica de negocio (turnos, disponibilidad, precios) requiere al menos un test.
- Correr los tests del área tocada antes de dar una tarea por terminada.

## Git

- Ramas: `dev` es la rama de integración; trabajo en ramas cortas `feat/...`, `fix/...`.
- Commits: `feat:`, `fix:`, `chore:` o `security:` + descripción corta en inglés natural (ej. `feat: appointment overlap validation`).
- Un commit por ticket de backend o frontend; incluir el ID (`B-12`) en el mensaje.
- No commitear secretos, `appsettings.Development.json` con credenciales, ni `node_modules`.

## Lo que NO hacer

- No crear funcionalidades no pedidas (pagos online, notificaciones, multi-sucursal) sin confirmarlo.
- No cambiar el stack ni la estructura de carpetas sin acordarlo.
- No borrar ni reescribir trabajo existente sin revisarlo antes.
