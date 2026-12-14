# Reglas de negocio — PeluAR

> Estado: **decisiones de negocio resueltas** (2026-12-06). Reglas en revisión final.
> Alcance: MVP con agenda, catálogo, reserva online y clientes; sin seña, pago online ni caja. SaaS: cada salón paga una suscripción (fuera de este módulo).

## Entidades base

| Entidad | Nombre canónico | Descripción |
|---------|-----------------|-------------|
| Salón | `Tenant` | Cliente del SaaS; agrupa una o varias sucursales. |
| Sucursal | `Branch` | Local físico donde se atienden turnos. |
| Cliente | `Client` | Persona que reserva o recibe un servicio. |
| Profesional | `Professional` | Persona que atiende turnos. |
| Servicio | `Service` | Prestación con duración, buffer de limpieza, precio y profesionales habilitados. |
| Turno | `Appointment` | Reserva de un servicio con un profesional en una sucursal, fecha y hora. |
| Historial | `AppointmentHistory` | Registro de reprogramaciones; conserva fecha, hora y profesional anteriores. |
| Horario | `Schedule` | Disponibilidad semanal recurrente de un profesional o de la sucursal. |
| Excepción | `TimeOff` | Bloqueo puntual: vacaciones, feriado, ausencia. |
| Pago | `Payment` | Cobro asociado a un turno atendido. |
| Espera | `WaitlistEntry` | Pedido de un cliente para un horario sin disponibilidad. |

## Turnos

| ID | Regla | Etapa |
|----|-------|-------|
| BR-001 | Todo `Appointment` tiene `Branch`, `Client`, `Service`, `Professional`, `startAt`, `endAt` y `status`. | MVP |
| BR-002 | Fechas y horarios se guardan en UTC; se muestran en la zona del salón (`America/Argentina/Buenos_Aires`). | MVP |
| BR-003 | Un profesional no puede tener dos turnos activos superpuestos. Activos: `scheduled`, `confirmed` y `attended`. | MVP |
| BR-004 | Un cliente no puede tener dos turnos activos superpuestos, aunque sean con profesionales distintos. | MVP |
| BR-005 | Un turno debe entrar completo dentro del horario de atención y de la disponibilidad del profesional. | MVP |
| BR-006 | No se permiten turnos nuevos ni reprogramaciones en el pasado. | MVP |
| BR-007 | La duración y el precio del servicio se congelan al crear el turno; cambios posteriores del servicio no alteran turnos existentes. | MVP |
| BR-008 | Estados permitidos: `scheduled`, `confirmed`, `attended`, `cancelled`, `no_show`. | MVP |
| BR-009 | Transiciones: `scheduled` → `confirmed`, `cancelled`, `no_show`; `confirmed` → `attended`, `cancelled`, `no_show`; `attended`, `cancelled` y `no_show` son finales. | MVP |
| BR-010 | Cancelar un turno libera su horario inmediatamente. | MVP |
| BR-011 | Reprogramar revalida solapamiento y disponibilidad; conserva el turno y registra en `AppointmentHistory` la fecha, hora y profesional anteriores. | MVP |
| BR-012 | Un turno cancelado no puede pasar a `attended` ni a `no_show`. | MVP |
| BR-013 | Un turno `attended` o `no_show` no puede volver a estado activo. | MVP |
| BR-014 | Un turno creado online nace `confirmed`; no requiere aprobación manual en el MVP. | MVP |
| BR-015 | Si dos reservas compiten por el mismo horario, solo una se crea; la otra recibe conflicto y debe elegir otro horario. | MVP |
| BR-016 | Los turnos no se eliminan: se cancelan. | MVP |
| BR-041 | El sistema marca `no_show` automáticamente si el turno sigue activo 2 horas después de `startAt` y no fue marcado `attended`. | MVP |

## Clientes

| ID | Regla | Etapa |
|----|-------|-------|
| BR-017 | La reserva online exige nombre y teléfono; no exige crear cuenta. | MVP |
| BR-018 | El teléfono se normaliza y es único por cliente; si ya existe, se reutiliza la ficha. | MVP |
| BR-019 | Las notas internas del cliente no son visibles para el cliente. | MVP |
| BR-020 | El historial del cliente conserva turnos atendidos, cancelados y ausencias. | MVP |

## Servicios y profesionales

| ID | Regla | Etapa |
|----|-------|-------|
| BR-021 | Un servicio tiene nombre, duración, buffer de limpieza, precio y estado activo/inactivo. | MVP |
| BR-022 | Un servicio con historial no se elimina: se desactiva y deja de ofrecerse. | MVP |
| BR-023 | Un profesional tiene nombre, estado activo/inactivo, servicios habilitados y horarios. | MVP |
| BR-024 | Solo los profesionales habilitados para un servicio aparecen como opción al reservar. | MVP |
| BR-025 | Un profesional inactivo no recibe turnos nuevos; sus turnos históricos se conservan. | MVP |
| BR-026 | El horario recurrente se define por día de la semana; `TimeOff` y feriados lo anulan. | MVP |
| BR-027 | Los feriados nacionales cierran todas las sucursales para reservas; los días puente no se bloquean automáticamente. | MVP |
| BR-042 | No hay grilla fija de 15/30/60 min: la duración la define el servicio y el buffer de limpieza (5–10 min) se cuenta después del turno al calcular disponibilidad. | MVP |

## Disponibilidad y reserva

| ID | Regla | Etapa |
|----|-------|-------|
| BR-028 | Los horarios disponibles se calculan con el horario del profesional, la duración del servicio, el buffer de limpieza, los turnos activos y los bloqueos. La apertura y el cierre de la sucursal se derivan de los horarios de sus profesionales. | MVP |
| BR-029 | Solo se ofrecen horarios donde el turno entra completo antes del cierre. | MVP |
| BR-030 | La reserva online y la carga manual en el dashboard aplican las mismas validaciones. | MVP |
| BR-031 | No hay anticipación mínima ni máxima en el MVP: se ofrece cualquier horario futuro disponible, sujeto a BR-006. | MVP |
| BR-032 | El cliente puede cancelar o reprogramar hasta 24 horas antes de `startAt` y sin penalidad; dentro de esa ventana, solo el salón desde el dashboard. | MVP |

## Acceso y roles

| ID | Regla | Etapa |
|----|-------|-------|
| BR-043 | El dashboard tiene un único rol, `admin`: solo el personal del salón inicia sesión; los profesionales no tienen acceso en el MVP. | MVP |

## Sucursales

| ID | Regla | Etapa |
|----|-------|-------|
| BR-044 | Cada salón (tenant SaaS) puede tener varias sucursales; turnos, profesionales, servicios y horarios pertenecen a una sucursal. | MVP |
| BR-045 | La reserva online requiere elegir sucursal; disponibilidad y solapamientos se calculan dentro de esa sucursal. | MVP |

## Notificaciones

| ID | Regla | Etapa |
|----|-------|-------|
| BR-046 | Los recordatorios se envían por WhatsApp 24 horas y 5 horas antes del turno. | MVP |

## Espera y walk-ins

| ID | Regla | Etapa |
|----|-------|-------|
| BR-033 | Estar en la lista de espera no reserva ni bloquea un horario. | Después |
| BR-034 | La lista de espera se ordena por llegada dentro de la misma franja preferida; la asignación es manual en el MVP. | Después |
| BR-035 | Un walk-in ocupa un horario libre y queda registrado como turno, con origen `walk_in`. | Después |

## Caja

| ID | Regla | Etapa |
|----|-------|-------|
| BR-036 | Solo los turnos `attended` generan ingresos. | Después |
| BR-037 | El monto del pago usa el precio congelado del turno, no el precio actual del servicio. | Después |
| BR-038 | Cada pago registra medio de pago y monto; hay un pago por turno. | Después |
| BR-039 | El total del día es la suma de pagos, no de precios del catálogo. | Después |
| BR-040 | Una caja cerrada es de solo lectura; las correcciones requieren un ajuste administrativo. | Después |

## Decisiones resueltas

| # | Decisión | Regla |
|---|----------|-------|
| 1 | Dashboard solo para el personal del salón, con un único rol `admin`; los profesionales no inician sesión. | BR-043 |
| 2 | La duración depende del servicio, sin grilla fija; buffer de limpieza de 5–10 minutos. | BR-021, BR-028, BR-042 |
| 3 | Sin anticipación mínima ni máxima; solo horarios futuros. | BR-006, BR-031 |
| 4 | Cancelación sin penalidad hasta 24 horas antes. | BR-032 |
| 5 | El cliente cancela o reprograma hasta 24 horas antes; después, solo el salón. | BR-032 |
| 6 | Sin seña ni pago online en el MVP; caja y cobros quedan después. El salón paga suscripción SaaS, fuera de este módulo. | BR-036–BR-040 |
| 7 | La reprogramación conserva el turno y su historial anterior. | BR-011 |
| 8 | `no_show` automático a las 2 horas del inicio si no se marcó `attended`. | BR-041 |
| 9 | Teléfono suficiente como identificación y canal de aviso. | BR-017, BR-046 |
| 10 | Lista de espera y walk-ins fuera del MVP. | BR-033–BR-035 |
| 11 | Varias sucursales por salón (tenant SaaS). | BR-044, BR-045 |
| 12 | Recordatorios por WhatsApp 24 horas y 5 horas antes. | BR-046 |
