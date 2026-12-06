import { useEffect, useMemo, useState, type ReactNode } from 'react';
import { useForm } from 'react-hook-form';
import { Link } from '@tanstack/react-router';
import {
  Alert,
  Badge,
  Button,
  Card,
  CardLabel,
  Field,
  Icon,
  Input,
  PageHeader,
  Select,
  Skeleton,
  type IconName,
} from '../../components/ui';
import {
  cancelAppointment,
  getAppointment,
  markAppointmentAttended,
  rescheduleAppointment,
  statusMeta,
  type Appointment,
} from '../../features/appointments';
import { getRescheduleAvailability } from '../../features/availability';
import { listProfessionals } from '../../features/professionals';
import { formatCurrency, formatLongDate, formatTime, toSalonDateInput } from '../../lib/dates';
import { useAsyncData } from '../../lib/use-async-data';

interface AppointmentDetailPageProps {
  appointmentId: string;
}

export function AppointmentDetailPage({ appointmentId }: AppointmentDetailPageProps) {
  const { data: appointment, loading, error, reload } = useAsyncData(
    () => getAppointment(appointmentId),
    [appointmentId],
    null as Appointment | null,
  );
  const [notice, setNotice] = useState<string | null>(null);
  const [actionError, setActionError] = useState<string | null>(null);
  const [busy, setBusy] = useState<'attended' | 'cancel' | null>(null);
  const [rescheduling, setRescheduling] = useState(false);

  async function handleAttended() {
    setBusy('attended');
    setActionError(null);
    setNotice(null);
    try {
      await markAppointmentAttended(appointmentId);
      setNotice('Turno marcado como atendido.');
      reload();
    } catch (cause) {
      setActionError(cause instanceof Error ? cause.message : 'No se pudo marcar el turno como atendido.');
    } finally {
      setBusy(null);
    }
  }

  async function handleCancel() {
    if (!window.confirm('¿Cancelar este turno? El horario quedará libre.')) return;

    setBusy('cancel');
    setActionError(null);
    setNotice(null);
    try {
      await cancelAppointment(appointmentId);
      setNotice('Turno cancelado. El horario quedó libre.');
      setRescheduling(false);
      reload();
    } catch (cause) {
      setActionError(cause instanceof Error ? cause.message : 'No se pudo cancelar el turno.');
    } finally {
      setBusy(null);
    }
  }

  if (loading && !appointment) {
    return (
      <div className="mx-auto w-full max-w-3xl space-y-4">
        <Skeleton className="h-9 w-40" />
        <Skeleton className="h-64 w-full rounded-3xl" />
        <Skeleton className="h-40 w-full rounded-3xl" />
      </div>
    );
  }

  if (error || !appointment) {
    return (
      <div className="mx-auto w-full max-w-3xl space-y-4">
        <Link to="/dashboard" className="inline-flex items-center gap-1.5 text-xs font-semibold text-muted hover:text-ink">
          <Icon name="chevron-left" size={14} />
          Volver a la agenda
        </Link>
        <Alert tone="error" title="No pudimos cargar el turno">
          <div className="flex flex-wrap items-center gap-3">
            <span>{error ?? 'El turno no existe o ya no está disponible.'}</span>
            <Button variant="secondary" size="sm" onClick={reload}>
              Reintentar
            </Button>
          </div>
        </Alert>
      </div>
    );
  }

  const status = statusMeta[appointment.status];
  const isOpen = appointment.status === 'scheduled' || appointment.status === 'confirmed';
  const localDate = toSalonDateInput(new Date(appointment.startAt));

  return (
    <div className="mx-auto w-full max-w-3xl space-y-5">
      <Link to="/dashboard" className="inline-flex items-center gap-1.5 text-xs font-semibold text-muted transition-colors hover:text-ink">
        <Icon name="chevron-left" size={14} />
        Volver a la agenda
      </Link>

      <PageHeader
        eyebrow="Detalle del turno"
        title={`${formatTime(appointment.startAt)} · ${appointment.clientName}`}
        description={`${formatLongDate(localDate)} · ${appointment.serviceName}`}
        actions={<Badge tone={status.tone}>{status.label}</Badge>}
      />

      {notice && (
        <Alert tone="success" title="Listo" onDismiss={() => setNotice(null)}>
          {notice}
        </Alert>
      )}

      {actionError && (
        <Alert tone="error" title="No pudimos completar la acción" onDismiss={() => setActionError(null)}>
          {actionError}
        </Alert>
      )}

      <Card className="space-y-5">
        <div className="flex items-center gap-3">
          <span className="flex size-12 items-center justify-center rounded-2xl bg-brand-soft/70 text-brand-dark">
            <Icon name="calendar" size={22} />
          </span>
          <div>
            <CardLabel>Horario</CardLabel>
            <p className="font-display text-xl text-ink">
              {formatTime(appointment.startAt)}–{formatTime(appointment.endAt)}
            </p>
          </div>
        </div>

        <div className="grid gap-4 sm:grid-cols-2">
          <DetailBlock icon="user" label="Cliente">
            <p className="font-semibold text-ink">{appointment.clientName}</p>
            <p className="mt-0.5 inline-flex items-center gap-1.5 text-sm text-muted">
              <Icon name="phone" size={13} />
              {appointment.clientPhone}
            </p>
            <Link
              to="/clients/$clientId"
              params={{ clientId: appointment.clientId }}
              className="mt-2 inline-flex items-center gap-1 text-xs font-semibold text-brand transition-colors hover:text-brand-dark"
            >
              Ver ficha
              <Icon name="chevron-right" size={12} />
            </Link>
          </DetailBlock>

          <DetailBlock icon="scissors" label="Servicio">
            <p className="font-semibold text-ink">{appointment.serviceName}</p>
            <p className="mt-0.5 text-sm text-muted">{appointment.professionalName}</p>
          </DetailBlock>

          <DetailBlock icon="clock" label="Duración">
            <p className="font-semibold text-ink">{appointment.durationMinutes} min</p>
            <p className="mt-0.5 text-sm text-muted">
              {appointment.bufferMinutes > 0 ? `${appointment.bufferMinutes} min de limpieza` : 'Sin buffer de limpieza'}
            </p>
          </DetailBlock>

          <DetailBlock icon="briefcase" label="Precio">
            <p className="font-semibold text-ink">{formatCurrency(appointment.price)}</p>
            <p className="mt-0.5 text-sm text-muted">Precio congelado al reservar</p>
          </DetailBlock>
        </div>
      </Card>

      {isOpen ? (
        <Card className="space-y-4">
          <div>
            <CardLabel>Acciones</CardLabel>
            <p className="mt-1 text-sm text-muted">Actualizá el estado del turno o movelo a otro horario.</p>
          </div>

          <div className={`grid gap-2 ${appointment.status === 'confirmed' ? 'sm:grid-cols-3' : 'sm:grid-cols-2'}`}>
            {appointment.status === 'confirmed' && (
              <Button onClick={handleAttended} loading={busy === 'attended'} disabled={busy !== null}>
                <Icon name="check" size={16} />
                Marcar atendido
              </Button>
            )}
            <Button
              variant="secondary"
              onClick={() => setRescheduling((value) => !value)}
              disabled={busy !== null}
            >
              <Icon name="calendar" size={16} />
              {rescheduling ? 'Cerrar reprogramación' : 'Reprogramar'}
            </Button>
            <Button variant="danger" onClick={handleCancel} loading={busy === 'cancel'} disabled={busy !== null}>
              <Icon name="close" size={16} />
              Cancelar turno
            </Button>
          </div>
        </Card>
      ) : (
        <Alert tone="info" title="Turno cerrado">
          Este turno ya no admite cambios de estado ni reprogramación.
        </Alert>
      )}

      {isOpen && rescheduling && (
        <RescheduleForm
          appointment={appointment}
          onDone={() => {
            setRescheduling(false);
            setNotice('Turno reprogramado.');
            setActionError(null);
            reload();
          }}
          onCancel={() => setRescheduling(false)}
        />
      )}
    </div>
  );
}

function DetailBlock({ icon, label, children }: { icon: IconName; label: string; children: ReactNode }) {
  return (
    <div className="flex gap-3 rounded-2xl border border-line/80 bg-canvas/40 p-3.5">
      <span className="mt-0.5 flex size-8 shrink-0 items-center justify-center rounded-xl bg-surface text-brand">
        <Icon name={icon} size={15} />
      </span>
      <div className="min-w-0">
        <CardLabel>{label}</CardLabel>
        <div className="mt-1">{children}</div>
      </div>
    </div>
  );
}

interface RescheduleFormValues {
  professionalId: string;
  date: string;
  startAt: string;
}

interface RescheduleFormProps {
  appointment: Appointment;
  onDone: () => void;
  onCancel: () => void;
}

function RescheduleForm({ appointment, onDone, onCancel }: RescheduleFormProps) {
  const today = useMemo(() => toSalonDateInput(), []);
  const {
    register,
    handleSubmit,
    setValue,
    setError,
    watch,
    formState: { errors, isSubmitting },
  } = useForm<RescheduleFormValues>({
    defaultValues: {
      professionalId: appointment.professionalId,
      date: toSalonDateInput(new Date(appointment.startAt)),
      startAt: '',
    },
  });

  const professionalId = watch('professionalId');
  const date = watch('date');
  const startAt = watch('startAt');

  const professionals = useAsyncData(listProfessionals, [], []);
  const availableProfessionals = useMemo(
    () =>
      professionals.data.filter(
        (item) =>
          item.isActive &&
          item.branchId === appointment.branchId &&
          item.serviceIds.includes(appointment.serviceId),
      ),
    [professionals.data, appointment.branchId, appointment.serviceId],
  );

  useEffect(() => {
    if (availableProfessionals.length === 0) return;
    const selected = availableProfessionals.some((item) => item.id === professionalId)
      ? professionalId
      : availableProfessionals[0].id;
    setValue('professionalId', selected);
  }, [availableProfessionals, professionalId, setValue]);

  useEffect(() => {
    setValue('startAt', '');
  }, [professionalId, date, setValue]);

  const canLoadSlots = Boolean(professionalId && date);
  const availability = useAsyncData(
    () =>
      canLoadSlots
        ? getRescheduleAvailability(appointment.id, date, professionalId)
        : Promise.resolve(null),
    [appointment.id, professionalId, date, canLoadSlots],
    null,
  );

  const currentAvailability =
    availability.data &&
    availability.data.professionalId === professionalId &&
    availability.data.date === date
      ? availability.data
      : null;

  const slots = (currentAvailability?.startTimes ?? []).filter(
    (slot) => new Date(slot).getTime() !== new Date(appointment.startAt).getTime(),
  );

  const onSubmit = handleSubmit(async (values) => {
    try {
      await rescheduleAppointment(appointment.id, {
        startAt: values.startAt,
        professionalId: values.professionalId,
      });
      onDone();
    } catch (cause) {
      setError('root', {
        message: cause instanceof Error ? cause.message : 'No se pudo reprogramar el turno.',
      });
    }
  });

  return (
    <Card className="space-y-5">
      <div>
        <CardLabel>Reprogramar turno</CardLabel>
        <p className="mt-1 text-sm text-muted">Elegí profesional, fecha y un horario disponible.</p>
      </div>

      {errors.root?.message && <Alert tone="error">{errors.root.message}</Alert>}

      <form className="space-y-5" onSubmit={onSubmit} noValidate>
        <div className="grid gap-4 sm:grid-cols-2">
          <Field label="Profesional" htmlFor="reschedule-professional" required>
            <Select
              id="reschedule-professional"
              invalid={Boolean(errors.professionalId)}
              {...register('professionalId', { required: 'Elegí un profesional.' })}
            >
              <option value="">Elegí un profesional</option>
              {availableProfessionals.map((item) => (
                <option key={item.id} value={item.id}>
                  {item.fullName}
                </option>
              ))}
            </Select>
          </Field>

          <Field label="Fecha" htmlFor="reschedule-date" required>
            <Input
              id="reschedule-date"
              type="date"
              min={today}
              invalid={Boolean(errors.date)}
              {...register('date', { required: 'Elegí una fecha.' })}
            />
          </Field>
        </div>

        <div className="space-y-2">
          <p className="text-sm font-medium text-ink">Horario disponible</p>
          <input type="hidden" {...register('startAt', { required: 'Elegí un horario disponible.' })} />
          {!canLoadSlots ? (
            <p className="text-sm text-muted">Elegí profesional y fecha para ver los horarios.</p>
          ) : availability.error ? (
            <Alert tone="error" title="No pudimos cargar la disponibilidad">
              {availability.error}
            </Alert>
          ) : availability.loading || !currentAvailability ? (
            <div className="grid grid-cols-3 gap-2 sm:grid-cols-4">
              {Array.from({ length: 6 }).map((_, index) => (
                <Skeleton key={index} className="h-9 w-full rounded-full" />
              ))}
            </div>
          ) : slots.length === 0 ? (
            <p className="text-sm text-muted">No hay horarios disponibles para esa fecha.</p>
          ) : (
            <div className="grid grid-cols-3 gap-2 sm:grid-cols-4">
              {slots.map((slot) => (
                <button
                  key={slot}
                  type="button"
                  onClick={() => setValue('startAt', slot, { shouldValidate: true })}
                  className={`h-9 rounded-full border text-sm font-semibold transition-colors ${
                    startAt === slot
                      ? 'border-brand bg-brand text-white'
                      : 'border-line bg-surface text-ink hover:border-brand/40 hover:bg-brand-soft/40'
                  }`}
                >
                  {formatTime(slot)}
                </button>
              ))}
            </div>
          )}
          {errors.startAt && <p className="text-xs font-medium text-danger">{errors.startAt.message}</p>}
        </div>

        <div className="flex flex-col gap-2 sm:flex-row sm:justify-end">
          <Button type="button" variant="ghost" onClick={onCancel}>
            Volver
          </Button>
          <Button type="submit" loading={isSubmitting}>
            Confirmar cambio
          </Button>
        </div>
      </form>
    </Card>
  );
}
