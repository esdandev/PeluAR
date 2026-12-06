import { useState } from 'react';
import { useForm } from 'react-hook-form';
import { Alert, Button, Card, CardLabel, EmptyState, Field, Icon, Input, Select, Skeleton } from '../../../components/ui';
import type { Professional } from '../../professionals';
import { createSchedule, deleteSchedule, type Schedule } from '..';
import { timeOnlyLabel, weekDays } from '../days';

interface SchedulesSectionProps {
  branchId: string;
  professionals: Professional[];
  schedules: Schedule[];
  loading: boolean;
  error: string | null;
  reload: () => void;
  filterProfessionalId: string;
}

interface ScheduleFormValues {
  professionalId: string;
  dayOfWeek: string;
  startTime: string;
  endTime: string;
}

export function SchedulesSection({
  branchId,
  professionals,
  schedules,
  loading,
  error,
  reload,
  filterProfessionalId,
}: SchedulesSectionProps) {
  const [showForm, setShowForm] = useState(false);
  const [notice, setNotice] = useState<string | null>(null);
  const [actionError, setActionError] = useState<string | null>(null);
  const [deletingId, setDeletingId] = useState<string | null>(null);

  const {
    register,
    handleSubmit,
    reset,
    formState: { errors, isSubmitting },
  } = useForm<ScheduleFormValues>({
    defaultValues: {
      professionalId: filterProfessionalId,
      dayOfWeek: 'Monday',
      startTime: '09:00',
      endTime: '18:00',
    },
  });

  const openCreate = () => {
    setShowForm(true);
    setNotice(null);
    reset({
      professionalId: filterProfessionalId,
      dayOfWeek: 'Monday',
      startTime: '09:00',
      endTime: '18:00',
    });
  };

  const onSubmit = handleSubmit(async (values) => {
    setActionError(null);
    setNotice(null);
    try {
      await createSchedule({
        branchId,
        professionalId: values.professionalId || null,
        dayOfWeek: values.dayOfWeek,
        startTime: values.startTime,
        endTime: values.endTime,
      });
      setShowForm(false);
      setNotice('Horario creado.');
      reload();
    } catch (cause) {
      setActionError(cause instanceof Error ? cause.message : 'No se pudo crear el horario.');
    }
  });

  const handleDelete = async (schedule: Schedule) => {
    if (!window.confirm('¿Eliminar este horario?')) return;
    setDeletingId(schedule.id);
    setActionError(null);
    try {
      await deleteSchedule(schedule.id);
      setNotice('Horario eliminado.');
      reload();
    } catch (cause) {
      setActionError(cause instanceof Error ? cause.message : 'No se pudo eliminar el horario.');
    } finally {
      setDeletingId(null);
    }
  };

  const grouped = weekDays
    .map((day) => ({ ...day, items: schedules.filter((schedule) => schedule.dayOfWeek === day.value) }))
    .filter((day) => day.items.length > 0);

  return (
    <div className="space-y-4">
      <div className="flex items-center justify-between gap-3">
        <div>
          <h2 className="font-display text-xl text-ink">Horarios semanales</h2>
          <p className="mt-1 text-sm text-muted">El horario del salón y el del profesional se combinan para calcular turnos.</p>
        </div>
        <Button size="sm" onClick={openCreate} disabled={!branchId}>
          <Icon name="plus" size={15} />
          Agregar
        </Button>
      </div>

      {notice && <Alert tone="success" onDismiss={() => setNotice(null)}>{notice}</Alert>}
      {actionError && <Alert tone="error" onDismiss={() => setActionError(null)}>{actionError}</Alert>}

      {showForm && (
        <Card className="space-y-4">
          <div>
            <CardLabel>Nuevo horario</CardLabel>
            <p className="mt-1 text-sm text-muted">Cargá primero el horario del salón y después el de cada profesional.</p>
          </div>

          <form className="space-y-4" onSubmit={onSubmit} noValidate>
            <div className="grid gap-4 sm:grid-cols-2">
              <Field label="Alcance" htmlFor="schedule-professional">
                <Select id="schedule-professional" {...register('professionalId')}>
                  <option value="">Todo el salón</option>
                  {professionals.map((professional) => (
                    <option key={professional.id} value={professional.id}>
                      {professional.fullName}
                      {!professional.isActive ? ' (inactivo)' : ''}
                    </option>
                  ))}
                </Select>
              </Field>

              <Field label="Día" htmlFor="schedule-day" required error={errors.dayOfWeek?.message}>
                <Select id="schedule-day" {...register('dayOfWeek', { required: 'Elegí un día.' })}>
                  {weekDays.map((day) => (
                    <option key={day.value} value={day.value}>
                      {day.label}
                    </option>
                  ))}
                </Select>
              </Field>

              <Field label="Desde" htmlFor="schedule-start" required error={errors.startTime?.message}>
                <Input id="schedule-start" type="time" invalid={Boolean(errors.startTime)} {...register('startTime', { required: 'Ingresá la hora de inicio.' })} />
              </Field>

              <Field label="Hasta" htmlFor="schedule-end" required error={errors.endTime?.message}>
                <Input
                  id="schedule-end"
                  type="time"
                  invalid={Boolean(errors.endTime)}
                  {...register('endTime', {
                    required: 'Ingresá la hora de fin.',
                    validate: (value, values) => value > values.startTime || 'La hora de fin debe ser posterior a la de inicio.',
                  })}
                />
              </Field>
            </div>

            <div className="flex flex-col gap-2 sm:flex-row sm:justify-end">
              <Button type="button" variant="ghost" onClick={() => setShowForm(false)}>
                Cancelar
              </Button>
              <Button type="submit" loading={isSubmitting}>
                Guardar
              </Button>
            </div>
          </form>
        </Card>
      )}

      {error ? (
        <Alert tone="error" title="No pudimos cargar los horarios">
          <div className="flex flex-wrap items-center gap-3">
            <span>{error}</span>
            <Button variant="secondary" size="sm" onClick={reload}>
              Reintentar
            </Button>
          </div>
        </Alert>
      ) : loading ? (
        <div className="space-y-2">
          {Array.from({ length: 3 }).map((_, index) => (
            <Skeleton key={index} className="h-20 w-full rounded-3xl" />
          ))}
        </div>
      ) : grouped.length === 0 ? (
        <EmptyState
          icon="clock"
          title="Sin horarios cargados"
          description="Agregá el horario del salón y el de cada profesional para habilitar turnos."
        />
      ) : (
        <div className="space-y-4">
          {grouped.map((day) => (
            <div key={day.value} className="space-y-2">
              <h3 className="text-[11px] font-semibold uppercase tracking-[0.16em] text-muted">{day.label}</h3>
              <div className="space-y-2">
                {day.items.map((schedule) => {
                  const professional = professionals.find((item) => item.id === schedule.professionalId);
                  return (
                    <div key={schedule.id} className="flex items-center gap-3 rounded-2xl border border-line bg-surface p-3.5">
                      <span className="flex size-9 shrink-0 items-center justify-center rounded-xl bg-brand-soft/60 text-brand-dark">
                        <Icon name="clock" size={15} />
                      </span>
                      <div className="min-w-0 flex-1">
                        <p className="text-sm font-semibold text-ink">
                          {timeOnlyLabel(schedule.startTime)}–{timeOnlyLabel(schedule.endTime)}
                        </p>
                        <p className="text-xs text-muted">
                          {professional ? professional.fullName : 'Todo el salón'}
                        </p>
                      </div>
                      <Button
                        variant="ghost"
                        size="sm"
                        onClick={() => void handleDelete(schedule)}
                        loading={deletingId === schedule.id}
                        disabled={deletingId !== null}
                      >
                        <Icon name="close" size={14} />
                        Eliminar
                      </Button>
                    </div>
                  );
                })}
              </div>
            </div>
          ))}
        </div>
      )}
    </div>
  );
}
