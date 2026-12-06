# Convenciones de código — PeluAR

Documento canónico de reglas del proyecto. Si una regla cambia, se actualiza acá y en `AGENTS.md`.

## Stack

- Backend: C# / ASP.NET Core (API REST).
- ORM: Entity Framework Core con proveedor Npgsql.
- Base de datos: PostgreSQL.
- Frontend: React + TypeScript + Node.js.
- Routing: TanStack Router con rutas file-based en `src/routes`.
- Prisma queda descartado: no es compatible con .NET.
- No cambiar el stack ni agregar dependencias sin justificarlo.

## Idioma y fechas

- Todo el código en inglés: nombres de archivos, clases, funciones, variables y comentarios.
- Textos de UI, mensajes al usuario y documentación en español.
- Fechas y horarios en UTC en la API y la base de datos.
- La conversión a hora local (`America/Argentina/Buenos_Aires`) es responsabilidad del frontend.

## Nombres y formato

- Clases, entidades, DTOs y componentes: inglés y PascalCase. El mismo concepto usa el mismo nombre en backend y frontend (`Appointment` en ambos).
- Funciones: inglés y camelCase.
- Comentarios: inglés, simples y directos. Solo explican el porqué que el código no muestra; sin comentarios obvios ni complejos.
- Firma de función en una sola línea, parámetros separados por coma y lógica dentro de `{}`. Nunca un parámetro por línea.

## Backend: capas

```
api → application → domain
data implementa contratos de domain/application
crosscutting es transversal
```

- **api**: endpoints, binding, autenticación y códigos HTTP. Controllers delgados, sin lógica de negocio.
- **application**: casos de uso, orquestación y validación de reglas de negocio.
- **domain**: entidades, value objects y reglas puras. Sin referencias a EF Core ni ASP.NET.
- **data**: `DbContext`, configuraciones de EF Core, migraciones y repositorios. Sin lógica de negocio.
- **crosscutting**: logging, configuración y helpers transversales. No depende de las capas de negocio.
- DTOs para entrada y salida de la API. Nunca exponer entidades de EF.
- Validación de entrada con FluentValidation: un validador por request/DTO, registrado en DI. Los controllers no validan a mano.
- Inyección de dependencias por interfaces: los contratos viven en `application`/`domain`, las implementaciones en `data`/`application`, y todo se registra en el contenedor de DI. Prohibido instanciar servicios o repositorios con `new`.
- Errores de API siempre con `ProblemDetails` y el status HTTP correcto.
- Migraciones versionadas en el repo (`dotnet ef migrations add <Nombre>`). Nunca modificar la base a mano.
- **test**: organizada por capa testeada: `test/domain`, `test/application`, `test/data` y `test/api`. Cada carpeta será un proyecto `<Layer>.Tests` (ej. `PeluAR.Application.Tests`). `crosscutting` se agrega solo si tiene lógica propia que testear. Ninguna capa de producción referencia a `test`.

## Frontend: Screaming Architecture + Atomic Design

- Cada dominio vive en `src/features/<feature>/` con sus propios `components/`, `hooks/` y `services/`.
- Prohibido crear carpetas globales por tipo (`hooks/`, `services/` sueltos fuera de `features/`).
- Un feature no importa código interno de otro: solo a través de su API pública (`index.ts`).
- Atomic Design como criterio de composición, no como estructura literal de carpetas: no crear `atoms/`, `molecules/`, etc. Componentes compartidos en `src/components/ui`; estructura de pantalla en `src/components/layout`.
- Un componente se extrae a compartido cuando se reutiliza; lo específico de un dominio queda en su feature.
- Páginas generales en `src/app/pages`; una página compone y conecta rutas, sin lógica de negocio.
- Componentes específicos de un dominio se quedan dentro de su feature, aunque sean grandes.
- Componentes funcionales y TypeScript; evitar `any`.
- Navegación con TanStack Router en modo file-based: cada ruta es un archivo en `src/routes` (`__root.tsx` para el layout raíz) y apunta a los componentes de `pages`. `src/routeTree.gen.ts` se genera con Vite y no se edita a mano.
- Formularios con React Hook Form; sin estado manual de campos ni errores.
- Estilos con Tailwind CSS: utility classes en los componentes. Los tokens de diseño (colores, tipografía, espaciado) viven en el tema de Tailwind; sin CSS suelto salvo estilos globales.
- Mobile first: todo se diseña y valida primero en viewport de celular (~390px); desktop es mejora progresiva.
- Toda prueba visual que se muestre al usuario va en DevTools con tamaño de celular, nunca en escritorio.
- Llamadas HTTP solo en la capa de `services` o en `src/lib`; los componentes no usan `fetch` directo.
- Estados de carga, vacío y error visibles en toda pantalla que consuma datos.
- Mientras cargan datos, mostrar skeletons que replican la estructura del contenido; evitar spinners genéricos.

## API REST

- Recursos en plural y sustantivos: `/api/appointments`, `/api/clients`.
- Verbos HTTP con su semántica: `GET` lectura, `POST` creación (201), `PUT/PATCH` actualización (200/204), `DELETE` borrado (204).
- Validar toda entrada en el borde (API y formularios).
- No devolver datos sensibles ni internos (hashes, ids de infraestructura, stack traces).

## Base de datos

- PostgreSQL vía EF Core/Npgsql.
- Nombres de tablas y columnas en `snake_case`.
- Toda migración se versiona; no hay cambios manuales de esquema.
- Prohibido commitear connection strings o credenciales: usar variables de entorno o user secrets.

## Tests

- Toda lógica de negocio (turnos, disponibilidad, precios) requiere al menos un test.
- Backend: `dotnet test` sobre el área tocada.
- Frontend: `npm test` sobre el área tocada.
- Un cambio no está terminado si los tests del área fallan.

## Método de trabajo

- Aplicar ponytail: el mínimo código que resuelve la tarea, ni más ni menos. Sin abstracciones, opciones ni código "para después".
- Lo que no se pidió no se construye; si ya existe en el proyecto, se reutiliza.
- Tests justos: lógica de negocio y bordes del cambio. Sin sobretestear.

## Flujo con agentes

- Un subagente implementa el código.
- Otro subagente distinto lo verifica (capas, convenciones, seguridad, regresiones).
- Otro subagente distinto lo testea.
- El que implementa no se autoaprueba.

## Git

- `dev` es la rama de integración.
- Trabajo en ramas cortas: `feat/...`, `fix/...`.
- Formato de commit: `feat:`, `fix:`, `chore:` o `security:` + descripción corta en inglés natural.
  Ejemplo: `feat: appointment overlap validation`.
- Un commit por ticket de backend o frontend; incluir el ID (`B-12`) en el mensaje.
- No commitear `node_modules/`, `bin/`, `obj/`, secretos ni archivos de IDE.

## Alcance

- No crear funcionalidades no pedidas (pagos online, notificaciones, multi-sucursal) sin confirmarlo.
- No agregar dependencias sin justificar.
- No borrar ni reescribir trabajo existente sin revisarlo antes.
- No cambiar la estructura de carpetas ni el stack sin acordarlo.

## Antes de dar una tarea por terminada

- Compila y los tests del área pasan.
- Verificado por un subagente distinto al que implementó.
- Respeta capas y reglas de importación.
- Sin secretos ni archivos generados en el diff (excepto `src/routeTree.gen.ts`, que se versiona).
- Documentación actualizada si cambió una convención.
