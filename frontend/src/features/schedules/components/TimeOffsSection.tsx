import { useState } from 'react';
import { useForm } from 'react-hook-form';
import { Alert, Badge, Button, Card, CardLabel, EmptyState, Field, Icon, Input, Select, Skeleton } from '../../../components/ui';
import type { Professional } from '../../professionals';
import { createTimeOff, deleteTimeOff, type TimeOff } from '../../time-offs';
import {
  addDays,
  formatLongDate,
  formatTime,
  salonDateTimeInputToUtc,
  toSalonDateInput,
} from '../../../lib/dates';

interface TimeOffsSectionProps {
  branchId: string;
  professionals: Professional[];
  timeOffs: TimeOff[];
  loading: boolean;
  error: string | null;
  reload: () => void;
  filterProfessionalId: string;
}

interface TimeOffFormValues {
  professionalId: string;
  startAt: string;
  endAt: string;
  reason: string;
}

export function TimeOffsSection({
  branchId,
  professionals,
  timeOffs,
  loading,
  error,
  reload,
  filterProfessionalId,
}: TimeOffsSectionProps) {
  const [showForm, setShowForm] = useState(false);
  const [notice, setNotice] = useState<string | null>(null);
  const [actionError, setActionError] = useState<string | null>(null);
  const [deletingId, setDeletingId] = useState<string | null>(null);

  const tomorrow = addDays(toSalonDateInput(), 1);
  const {
    register,
    handleSubmit,
    reset,
    formState: { errors, isSubmitting },
  } = useForm<TimeOffFormValues>({
    defaultValues: {
      professionalId: filterProfessionalId,
      startAt: `${tomorrow}T09:00`,
      endAt: `${tomorrow}T18:00`,
      reason: '',
    },
  });

  const openCreate = () => {
    setShowForm(true);
    setNotice(null);
    reset({
      professionalId: filterProfessionalId,
      startAt: `${tomorrow}T09:00`,
      endAt: `${tomorrow}T18:00`,
      reason: '',
    });
  };

  const onSubmit = handleSubmit(async (values) => {
    setActionError(null);
    setNotice(null);
    try {
      const startAt = salonDateTimeInputToUtc(values.startAt);
      const endAt = salonDateTimeInputToUtc(values.endAt);
      if (new Date(endAt) <= new Date(startAt)) {
        setActionError('La fecha de fin debe ser posterior a la de inicio.');
        return;
      }

      await createTimeOff({
        branchId,
        professionalId: values.professionalId || null,
        startAt,
        endAt,
        reason: values.reason.trim() || null,
      });
      setShowForm(false);
      setNotice('Bloqueo creado.');
      reload();
    } catch (cause) {
      setActionError(cause instanceof Error ? cause.message : 'No se pudo crear el bloqueo.');
    }
  });

  const handleDelete = async (timeOff: TimeOff) => {
    if (!window.confirm('¿Eliminar este bloqueo?')) return;
    setDeletingId(timeOff.id);
    setActionError(null);
    try {
      await deleteTimeOff(timeOff.id);
      setNotice('Bloqueo eliminado.');
      reload();
    } catch (cause) {
      setActionError(cause instanceof Error ? cause.message : 'No se pudo eliminar el bloqueo.');
    } finally {
      setDeletingId(null);
    }
  };

  return (
    <div className="space-y-4">
      <div className="flex items-center justify-between gap-3">
        <div>
          <h2 className="font-display text-xl text-ink">Bloqueos y feriados</h2>
          <p className="mt-1 text-sm text-muted">Bloqueá un rango para todo el salón o para un profesional.</p>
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
            <CardLabel>Nuevo bloqueo</CardLabel>
            <p className="mt-1 text-sm text-muted">Para un feriado, dejá el alcance en “Todo el salón”.</p>
          </div>

          <form className="space-y-4" onSubmit={onSubmit} noValidate>
            <div className="grid gap-4 sm:grid-cols-2">
              <Field label="Alcance" htmlFor="time-off-professional">
                <Select id="time-off-professional" {...register('professionalId')}>
                  <option value="">Todo el salón</option>
                  {professionals.map((professional) => (
                    <option key={professional.id} value={professional.id}>
                      {professional.fullName}
                      {!professional.isActive ? ' (inactivo)' : ''}
                    </option>
                  ))}
                </Select>
              </Field>

              <Field label="Motivo" htmlFor="time-off-reason" error={errors.reason?.message}>
                <Input
                  id="time-off-reason"
                  placeholder="Ej. Feriado nacional"
                  invalid={Boolean(errors.reason)}
                  {...register('reason', {
                    maxLength: { value: 200, message: 'El motivo no puede superar los 200 caracteres.' },
                  })}
                />
              </Field>

              <Field label="Desde" htmlFor="time-off-start" required error={errors.startAt?.message}>
                <Input
                  id="time-off-start"
                  type="datetime-local"
                  invalid={Boolean(errors.startAt)}
                  {...register('startAt', { required: 'Ingresá la fecha de inicio.' })}
                />
              </Field>

              <Field label="Hasta" htmlFor="time-off-end" required error={errors.endAt?.message}>
                <Input
                  id="time-off-end"
                  type="datetime-local"
                  invalid={Boolean(errors.endAt)}
                  {...register('endAt', {
                    required: 'Ingresá la fecha de fin.',
                    validate: (value, values) => {
                      if (!value || !values.startAt) return true;
                      return (
                        new Date(salonDateTimeInputToUtc(value)) > new Date(salonDateTimeInputToUtc(values.startAt)) ||
                        'La fecha de fin debe ser posterior a la de inicio.'
                      );
                    },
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
        <Alert tone="error" title="No pudimos cargar los bloqueos">
          <div className="flex flex-wrap items-center gap-3">
            <span>{error}</span>
            <Button variant="secondary" size="sm" onClick={reload}>
              Reintentar
            </Button>
          </div>
        </Alert>
      ) : loading ? (
        <div className="space-y-2">
          {Array.from({ length: 2 }).map((_, index) => (
            <Skeleton key={index} className="h-24 w-full rounded-3xl" />
          ))}
        </div>
      ) : timeOffs.length === 0 ? (
        <EmptyState
          icon="calendar"
          title="Sin bloqueos próximos"
          description="Los feriados, vacaciones o bloqueos puntuales se cargan acá."
        />
      ) : (
        <div className="space-y-2">
          {timeOffs.map((timeOff) => {
            const professional = professionals.find((item) => item.id === timeOff.professionalId);
            const startDate = toSalonDateInput(new Date(timeOff.startAt));
            const endDate = toSalonDateInput(new Date(timeOff.endAt));
            const sameDay = startDate === endDate;
            return (
              <div key={timeOff.id} className="flex items-start gap-3 rounded-3xl border border-line bg-surface p-4">
                <span className="mt-0.5 flex size-10 shrink-0 items-center justify-center rounded-2xl bg-warning-soft text-warning">
                  <Icon name="calendar" size={17} />
                </span>
                <div className="min-w-0 flex-1">
                  <div className="flex flex-wrap items-center gap-2">
                    <p className="text-sm font-semibold text-ink">
                      {sameDay
                        ? `${formatLongDate(startDate)} · ${formatTime(timeOff.startAt)}–${formatTime(timeOff.endAt)}`
                        : `${formatLongDate(startDate)} ${formatTime(timeOff.startAt)} → ${formatLongDate(endDate)} ${formatTime(timeOff.endAt)}`}
                    </p>
                    <Badge tone={timeOff.professionalId ? 'brand' : 'warning'} size="sm">
                      {timeOff.professionalId ? professional?.fullName ?? 'Profesional' : 'Todo el salón'}
                    </Badge>
                  </div>
                  {timeOff.reason && <p className="mt-1 text-sm text-muted">{timeOff.reason}</p>}
                </div>
                <Button
                  variant="ghost"
                  size="sm"
                  onClick={() => void handleDelete(timeOff)}
                  loading={deletingId === timeOff.id}
                  disabled={deletingId !== null}
                >
                  <Icon name="close" size={14} />
                  Eliminar
                </Button>
              </div>
            );
          })}
        </div>
      )}
    </div>
  );
}
