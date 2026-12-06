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
import { PublicShell } from '../../components/layout';
import { statusMeta, type Appointment } from '../../features/appointments';
import type { Availability } from '../../features/availability';
import {
  cancelPublicAppointment,
  forgetBookingPhone,
  getPublicAppointment,
  getPublicCatalog,
  getPublicRescheduleAvailability,
  getRememberedBookingPhone,
  rememberBookingPhone,
  reschedulePublicAppointment,
  saveLastBooking,
  type PublicCatalog,
} from '../../features/public-booking';
import type { Professional } from '../../features/professionals';
import { formatCurrency, formatLongDate, formatTime, toSalonDateInput } from '../../lib/dates';
import { useAsyncData } from '../../lib/use-async-data';

interface ManageAppointmentPageProps {
  appointmentId: string;
}

export function ManageAppointmentPage({ appointmentId }: ManageAppointmentPageProps) {
  const [phone, setPhone] = useState<string | null>(() => getRememberedBookingPhone(appointmentId));
  const [phoneVersion, setPhoneVersion] = useState(0);
  const [notice, setNotice] = useState<string | null>(null);
  const [actionError, setActionError] = useState<string | null>(null);
  const [busy, setBusy] = useState<'cancel' | null>(null);
  const [confirmingCancel, setConfirmingCancel] = useState(false);
  const [rescheduling, setRescheduling] = useState(false);
  const [copied, setCopied] = useState(false);

  const phoneForm = useForm<{ phone: string }>({ defaultValues: { phone: phone ?? '' } });

  const appointmentState = useAsyncData(
    () => (phone ? getPublicAppointment(appointmentId, phone) : Promise.resolve(null)),
    [appointmentId, phone, phoneVersion],
    null as Appointment | null,
  );
  const catalog = useAsyncData(getPublicCatalog, [], null as PublicCatalog | null);
  const appointment = appointmentState.data;

  useEffect(() => {
    if (!appointment) return;
    saveLastBooking({
      id: appointment.id,
      clientName: appointment.clientName,
      startAt: appointment.startAt,
    });
  }, [appointment]);

  const handlePhoneSubmit = phoneForm.handleSubmit((values) => {
    const normalized = values.phone.trim();
    rememberBookingPhone(appointmentId, normalized);
    setPhone(normalized);
    setPhoneVersion((value) => value + 1);
    setNotice(null);
    setActionError(null);
    setRescheduling(false);
    setConfirmingCancel(false);
    phoneForm.clearErrors();
  });

  const changePhone = () => {
    forgetBookingPhone(appointmentId);
    setPhone(null);
    setPhoneVersion((value) => value + 1);
    setNotice(null);
    setActionError(null);
    setRescheduling(false);
    setConfirmingCancel(false);
  };

  const handleCancel = async () => {
    if (!phone) return;
    setBusy('cancel');
    setActionError(null);
    setNotice(null);
    try {
      await cancelPublicAppointment(appointmentId, phone);
      setConfirmingCancel(false);
      setRescheduling(false);
      setNotice('Tu turno quedó cancelado.');
      appointmentState.reload();
    } catch (cause) {
      setActionError(cause instanceof Error ? cause.message : 'No pudimos cancelar el turno.');
    } finally {
      setBusy(null);
    }
  };

  const copyCode = async () => {
    try {
      await navigator.clipboard.writeText(appointmentId);
      setCopied(true);
      window.setTimeout(() => setCopied(false), 2000);
    } catch {
      // Clipboard is unavailable in some browsers; the code stays visible.
    }
  };

  if (!phone || (appointmentState.error && !appointment)) {
    return (
      <PublicShell>
        <div className="mx-auto w-full max-w-2xl space-y-5 px-4 py-8 sm:px-6">
          <PageHeader
            eyebrow="Mi turno"
            title="Verificá tu turno"
            description="Ingresá el teléfono con el que reservaste para ver y gestionar el turno."
          />

          {appointmentState.error && (
            <Alert tone="error" title="No pudimos verificar el turno">
              Revisá el teléfono o el código de la reserva. {appointmentState.error}
            </Alert>
          )}

          <Card className="space-y-4">
            <div>
              <CardLabel>Acceso a tu turno</CardLabel>
              <p className="mt-1 text-sm text-muted">Usamos el teléfono como verificación de la reserva.</p>
            </div>
            <form className="space-y-4" onSubmit={handlePhoneSubmit} noValidate>
              <Field label="Teléfono" htmlFor="manage-phone" required error={phoneForm.formState.errors.phone?.message}>
                <Input
                  id="manage-phone"
                  type="tel"
                  placeholder="El teléfono con el que reservaste"
                  autoComplete="tel"
                  invalid={Boolean(phoneForm.formState.errors.phone)}
                  {...phoneForm.register('phone', {
                    required: 'Ingresá el teléfono de la reserva.',
                    validate: (value) => /\d/.test(value) || 'El teléfono no es válido.',
                  })}
                />
              </Field>
              <Button type="submit" fullWidth loading={phoneForm.formState.isSubmitting}>
                Ver mi turno
              </Button>
            </form>
            <Link to="/mi-turno" className="block text-center text-xs font-semibold text-muted hover:text-ink">
              Buscar con otro código
            </Link>
            {phone && (
              <Button type="button" variant="ghost" size="sm" onClick={changePhone} fullWidth>
                Usar otro teléfono
              </Button>
            )}
          </Card>
        </div>
      </PublicShell>
    );
  }

  if (appointmentState.loading && !appointment) {
    return (
      <PublicShell>
        <div className="mx-auto w-full max-w-2xl space-y-4 px-4 py-8 sm:px-6">
          <Skeleton className="h-9 w-48" />
          <Skeleton className="h-64 w-full rounded-3xl" />
          <Skeleton className="h-40 w-full rounded-3xl" />
        </div>
      </PublicShell>
    );
  }

  if (!appointment) {
    return (
      <PublicShell>
        <div className="mx-auto w-full max-w-2xl space-y-4 px-4 py-8 sm:px-6">
          <Alert tone="error" title="No pudimos cargar el turno">
            El turno no existe o el enlace es incorrecto.
          </Alert>
          <Link to="/mi-turno" className="text-sm font-semibold text-brand hover:text-brand-dark">
            Volver a buscar
          </Link>
        </div>
      </PublicShell>
    );
  }

  const status = statusMeta[appointment.status];
  const localDate = toSalonDateInput(new Date(appointment.startAt));
  const isActive = appointment.status === 'scheduled' || appointment.status === 'confirmed';
  const canManage = isActive && new Date(appointment.startAt).getTime() - Date.now() >= 24 * 60 * 60 * 1000;
  const rescheduleProfessionals =
    catalog.data?.professionals.filter(
      (professional) =>
        professional.isActive &&
        professional.branchId === appointment.branchId &&
        professional.serviceIds.includes(appointment.serviceId),
    ) ?? [];

  return (
    <PublicShell>
      <div className="mx-auto w-full max-w-2xl space-y-5 px-4 py-8 sm:px-6">
        <Link to="/mi-turno" className="inline-flex items-center gap-1.5 text-xs font-semibold text-muted hover:text-ink">
          <Icon name="chevron-left" size={14} />
          Buscar otro turno
        </Link>

        <PageHeader
          eyebrow="Tu turno"
          title={`${formatTime(appointment.startAt)} · ${appointment.serviceName}`}
          description={`${formatLongDate(localDate)} · ${appointment.professionalName}`}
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

          <div className="grid gap-3 sm:grid-cols-2">
            <InfoBlock icon="user" label="Cliente">
              <p className="font-semibold text-ink">{appointment.clientName}</p>
              <p className="mt-0.5 text-sm text-muted">{appointment.clientPhone}</p>
            </InfoBlock>
            <InfoBlock icon="scissors" label="Servicio">
              <p className="font-semibold text-ink">{appointment.serviceName}</p>
              <p className="mt-0.5 text-sm text-muted">{appointment.professionalName}</p>
            </InfoBlock>
            <InfoBlock icon="clock" label="Duración">
              <p className="font-semibold text-ink">{appointment.durationMinutes} min</p>
              <p className="mt-0.5 text-sm text-muted">Precio {formatCurrency(appointment.price)}</p>
            </InfoBlock>
            <InfoBlock icon="list" label="Código de turno">
              <p className="break-all font-mono text-[11px] leading-relaxed text-ink">{appointment.id}</p>
              <button
                type="button"
                onClick={() => void copyCode()}
                className="mt-1 inline-flex items-center gap-1 text-xs font-semibold text-brand transition-colors hover:text-brand-dark"
              >
                <Icon name={copied ? 'check' : 'list'} size={13} />
                {copied ? 'Copiado' : 'Copiar código'}
              </button>
            </InfoBlock>
          </div>
        </Card>

        {isActive ? (
          canManage ? (
            <Card className="space-y-4">
              <div>
                <CardLabel>Gestioná tu turno</CardLabel>
                <p className="mt-1 text-sm text-muted">Podés reprogramar o cancelar hasta 24 horas antes.</p>
              </div>

              {confirmingCancel ? (
                <Alert tone="warning" title="¿Cancelar tu turno?">
                  <p>El horario quedará libre. Esta acción no se puede deshacer.</p>
                  <div className="mt-3 flex flex-wrap gap-2">
                    <Button variant="danger" size="sm" onClick={() => void handleCancel()} loading={busy === 'cancel'}>
                      Sí, cancelar
                    </Button>
                    <Button variant="ghost" size="sm" onClick={() => setConfirmingCancel(false)}>
                      Volver
                    </Button>
                  </div>
                </Alert>
              ) : (
                <div className="grid gap-2 sm:grid-cols-2">
                  <Button variant="secondary" onClick={() => setRescheduling((value) => !value)} disabled={busy !== null}>
                    <Icon name="calendar" size={16} />
                    {rescheduling ? 'Cerrar reprogramación' : 'Reprogramar'}
                  </Button>
                  <Button variant="danger" onClick={() => setConfirmingCancel(true)} disabled={busy !== null}>
                    <Icon name="close" size={16} />
                    Cancelar turno
                  </Button>
                </div>
              )}
            </Card>
          ) : (
            <Alert tone="warning" title="La gestión online ya cerró">
              Faltan menos de 24 horas para tu turno. Para cancelar o reprogramar, contactá directamente al salón.
            </Alert>
          )
        ) : (
          <Alert tone="info" title="Turno cerrado">
            {appointment.status === 'cancelled'
              ? 'Este turno está cancelado.'
              : appointment.status === 'attended'
                ? 'Este turno ya fue atendido.'
                : 'Este turno quedó registrado como no-show.'}
          </Alert>
        )}

        {canManage && rescheduling && (
          <PublicRescheduleForm
            appointment={appointment}
            phone={phone}
            professionals={rescheduleProfessionals}
            catalogError={catalog.error}
            catalogLoading={catalog.loading}
            onDone={() => {
              setRescheduling(false);
              setNotice('Tu turno quedó reprogramado.');
              setActionError(null);
              appointmentState.reload();
            }}
            onCancel={() => setRescheduling(false)}
          />
        )}

        <div className="flex flex-col items-center gap-2 text-sm">
          <ManageFooterLinks />
        </div>
      </div>
    </PublicShell>
  );
}

function ManageFooterLinks() {
  return (
    <>
      <Link to="/reservar" className="font-semibold text-brand hover:text-brand-dark">
        Reservar otro turno
      </Link>
      <Link to="/" className="text-xs text-muted hover:text-ink">
        Volver al inicio
      </Link>
    </>
  );
}

function InfoBlock({ icon, label, children }: { icon: IconName; label: string; children: ReactNode }) {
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

interface PublicRescheduleFormProps {
  appointment: Appointment;
  phone: string;
  professionals: Professional[];
  catalogError: string | null;
  catalogLoading: boolean;
  onDone: () => void;
  onCancel: () => void;
}

interface RescheduleFormValues {
  professionalId: string;
  date: string;
  startAt: string;
}

function PublicRescheduleForm({
  appointment,
  phone,
  professionals,
  catalogError,
  catalogLoading,
  onDone,
  onCancel,
}: PublicRescheduleFormProps) {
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

  useEffect(() => {
    if (professionals.length === 0) return;
    const selected = professionals.some((professional) => professional.id === professionalId)
      ? professionalId
      : professionals[0].id;
    setValue('professionalId', selected);
  }, [professionals, professionalId, setValue]);

  useEffect(() => {
    setValue('startAt', '');
  }, [professionalId, date, setValue]);

  const canLoadSlots = Boolean(professionalId && date);
  const availability = useAsyncData(
    () =>
      canLoadSlots
        ? getPublicRescheduleAvailability(appointment.id, phone, date, professionalId)
        : Promise.resolve(null),
    [appointment.id, phone, professionalId, date, canLoadSlots],
    null as Availability | null,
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
      await reschedulePublicAppointment(appointment.id, phone, values.startAt, values.professionalId);
      onDone();
    } catch (cause) {
      setError('root', {
        message: cause instanceof Error ? cause.message : 'No pudimos reprogramar el turno.',
      });
    }
  });

  return (
    <Card className="space-y-5">
      <div>
        <CardLabel>Reprogramar</CardLabel>
        <p className="mt-1 text-sm text-muted">Elegí profesional, fecha y un horario disponible.</p>
      </div>

      {catalogError && <Alert tone="error" title="No pudimos cargar los profesionales">{catalogError}</Alert>}
      {catalogLoading ? (
        <div className="space-y-2">
          <Skeleton className="h-11 w-full" />
          <Skeleton className="h-11 w-full" />
        </div>
      ) : professionals.length === 0 ? (
        <Alert tone="warning" title="Sin profesionales disponibles">
          Contactá al salón para reprogramar este turno.
        </Alert>
      ) : (
        <form className="space-y-5" onSubmit={onSubmit} noValidate>
          {errors.root?.message && <Alert tone="error">{errors.root.message}</Alert>}

          <div className="grid gap-4 sm:grid-cols-2">
            <Field label="Profesional" htmlFor="public-reschedule-professional" required>
              <Select
                id="public-reschedule-professional"
                invalid={Boolean(errors.professionalId)}
                {...register('professionalId', { required: 'Elegí un profesional.' })}
              >
                <option value="">Elegí un profesional</option>
                {professionals.map((professional) => (
                  <option key={professional.id} value={professional.id}>
                    {professional.fullName}
                  </option>
                ))}
              </Select>
            </Field>

            <Field label="Fecha" htmlFor="public-reschedule-date" required>
              <Input
                id="public-reschedule-date"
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
                    aria-pressed={startAt === slot}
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
      )}
    </Card>
  );
}
