import { useEffect, useMemo } from 'react';
import { useForm } from 'react-hook-form';
import { Link, useNavigate } from '@tanstack/react-router';
import {
  Alert,
  Badge,
  Button,
  Card,
  CardLabel,
  EmptyState,
  Field,
  Icon,
  Input,
  PageHeader,
  Skeleton,
  cn,
  type IconName,
} from '../../components/ui';
import { PublicShell } from '../../components/layout';
import { getAvailability } from '../../features/availability';
import {
  createPublicBooking,
  getPublicCatalog,
  rememberBookingPhone,
  saveLastBooking,
  type PublicCatalog,
} from '../../features/public-booking';
import { formatCurrency, formatLongDate, formatTime, toSalonDateInput } from '../../lib/dates';
import { useAsyncData } from '../../lib/use-async-data';

interface BookingFormValues {
  branchId: string;
  serviceId: string;
  professionalId: string;
  date: string;
  startAt: string;
  clientName: string;
  clientPhone: string;
}

export function BookingPage() {
  const navigate = useNavigate();
  const today = useMemo(() => toSalonDateInput(), []);
  const catalog = useAsyncData(getPublicCatalog, [], null as PublicCatalog | null);

  const {
    register,
    handleSubmit,
    setValue,
    setError,
    watch,
    formState: { errors, isSubmitting },
  } = useForm<BookingFormValues>({
    defaultValues: {
      branchId: '',
      serviceId: '',
      professionalId: '',
      date: today,
      startAt: '',
      clientName: '',
      clientPhone: '',
    },
  });

  const branchId = watch('branchId');
  const serviceId = watch('serviceId');
  const professionalId = watch('professionalId');
  const date = watch('date');
  const startAt = watch('startAt');

  const branches = useMemo(() => catalog.data?.branches ?? [], [catalog.data]);
  const branchServices = useMemo(
    () => catalog.data?.services.filter((service) => service.branchId === branchId && service.isActive) ?? [],
    [catalog.data, branchId],
  );
  const serviceProfessionals = useMemo(
    () =>
      catalog.data?.professionals.filter(
        (professional) =>
          professional.isActive &&
          professional.branchId === branchId &&
          serviceId.length > 0 &&
          professional.serviceIds.includes(serviceId),
      ) ?? [],
    [catalog.data, branchId, serviceId],
  );

  const selectedService = branchServices.find((service) => service.id === serviceId);
  const selectedProfessional = serviceProfessionals.find((professional) => professional.id === professionalId);

  useEffect(() => {
    if (!branchId && branches.length > 0) setValue('branchId', branches[0].id);
  }, [branches, branchId, setValue]);

  useEffect(() => {
    setValue('serviceId', '');
    setValue('professionalId', '');
    setValue('startAt', '');
  }, [branchId, setValue]);

  useEffect(() => {
    setValue('professionalId', '');
    setValue('startAt', '');
  }, [serviceId, setValue]);

  useEffect(() => {
    setValue('startAt', '');
  }, [professionalId, date, setValue]);

  useEffect(() => {
    if (!serviceId && branchServices.length === 1) setValue('serviceId', branchServices[0].id);
  }, [branchServices, serviceId, setValue]);

  useEffect(() => {
    if (!professionalId && serviceProfessionals.length === 1) setValue('professionalId', serviceProfessionals[0].id);
  }, [serviceProfessionals, professionalId, setValue]);

  const canLoadSlots = Boolean(branchId && serviceId && professionalId && date);
  const availability = useAsyncData(
    () =>
      canLoadSlots
        ? getAvailability({ branchId, serviceId, professionalId, date })
        : Promise.resolve(null),
    [branchId, serviceId, professionalId, date, canLoadSlots],
    null,
  );
  const currentAvailability =
    availability.data &&
    availability.data.branchId === branchId &&
    availability.data.serviceId === serviceId &&
    availability.data.professionalId === professionalId &&
    availability.data.date === date
      ? availability.data
      : null;
  const slots = currentAvailability?.startTimes ?? [];

  const onSubmit = handleSubmit(async (values) => {
    try {
      const created = await createPublicBooking({
        branchId: values.branchId,
        serviceId: values.serviceId,
        professionalId: values.professionalId,
        startAt: values.startAt,
        clientName: values.clientName.trim(),
        clientPhone: values.clientPhone.trim(),
      });
      rememberBookingPhone(created.id, values.clientPhone.trim());
      saveLastBooking({ id: created.id, clientName: created.clientName, startAt: created.startAt });
      await navigate({ to: '/mi-turno/$appointmentId', params: { appointmentId: created.id } });
    } catch (cause) {
      setError('root', {
        message: cause instanceof Error ? cause.message : 'No se pudo confirmar el turno.',
      });
    }
  });

  return (
    <PublicShell>
      <div className="mx-auto w-full max-w-3xl space-y-5 px-4 py-8 sm:px-6">
        <PageHeader
          eyebrow="Reserva online"
          title="Elegí tu turno"
          description="Seleccioná servicio, profesional y horario. Confirmás en un minuto."
          actions={<Badge tone="brand">Sin cuenta</Badge>}
        />

        {catalog.error && (
          <Alert tone="error" title="No pudimos cargar la disponibilidad del salón">
            <div className="flex flex-wrap items-center gap-3">
              <span>{catalog.error}</span>
              <Button variant="secondary" size="sm" onClick={catalog.reload}>
                Reintentar
              </Button>
            </div>
          </Alert>
        )}

        {catalog.loading && !catalog.data ? (
          <div className="space-y-4">
            <Skeleton className="h-64 w-full rounded-3xl" />
            <Skeleton className="h-40 w-full rounded-3xl" />
            <Skeleton className="h-32 w-full rounded-3xl" />
          </div>
        ) : !catalog.data || catalog.data.branches.length === 0 ? (
          <EmptyState
            icon="calendar"
            title="La reserva online no está disponible"
            description="El salón todavía no configuró sus servicios y horarios. Probá más tarde o contactalo directamente."
            action={
              <Link to="/" className="text-sm font-semibold text-brand hover:text-brand-dark">
                Volver al inicio
              </Link>
            }
          />
        ) : (
          <form className="space-y-5" onSubmit={onSubmit} noValidate>
            {errors.root?.message && (
              <Alert tone="error" title="No pudimos confirmar el turno">
                {errors.root.message}
              </Alert>
            )}

            <input type="hidden" {...register('branchId', { required: 'Elegí una sucursal.' })} />
            <input type="hidden" {...register('serviceId', { required: 'Elegí un servicio.' })} />
            <input type="hidden" {...register('professionalId', { required: 'Elegí un profesional.' })} />
            <input type="hidden" {...register('startAt', { required: 'Elegí un horario disponible.' })} />

            <Card className="space-y-6">
              <div>
                <CardLabel>Paso 1 · Servicio</CardLabel>
                <p className="mt-1 text-sm text-muted">Elegí qué te vas a hacer.</p>
              </div>

              <div className="space-y-2">
                <p className="text-sm font-medium text-ink">Sucursal</p>
                {errors.branchId?.message && <p className="text-xs font-medium text-danger">{errors.branchId.message}</p>}
                <div className="grid gap-2 sm:grid-cols-2">
                  {branches.map((branch) => (
                    <ChoiceCard
                      key={branch.id}
                      selected={branchId === branch.id}
                      onClick={() => setValue('branchId', branch.id)}
                      icon="briefcase"
                      title={branch.name}
                      subtitle="Sucursal"
                    />
                  ))}
                </div>
              </div>

              <div className="space-y-2">
                <p className="text-sm font-medium text-ink">Servicio</p>
                {errors.serviceId?.message && <p className="text-xs font-medium text-danger">{errors.serviceId.message}</p>}
                {branchServices.length === 0 ? (
                  <p className="text-sm text-muted">Esta sucursal todavía no tiene servicios disponibles.</p>
                ) : (
                  <div className="grid gap-2 sm:grid-cols-2">
                    {branchServices.map((service) => (
                      <ChoiceCard
                        key={service.id}
                        selected={serviceId === service.id}
                        onClick={() => setValue('serviceId', service.id)}
                        icon="scissors"
                        title={service.name}
                        subtitle={`${service.durationMinutes} min · ${formatCurrency(service.price)}`}
                      />
                    ))}
                  </div>
                )}
              </div>

              <div className="space-y-2">
                <p className="text-sm font-medium text-ink">Profesional</p>
                {errors.professionalId?.message && (
                  <p className="text-xs font-medium text-danger">{errors.professionalId.message}</p>
                )}
                {!serviceId ? (
                  <p className="text-sm text-muted">Elegí un servicio para ver los profesionales disponibles.</p>
                ) : serviceProfessionals.length === 0 ? (
                  <p className="text-sm text-muted">No hay profesionales habilitados para este servicio.</p>
                ) : (
                  <div className="grid gap-2 sm:grid-cols-2">
                    {serviceProfessionals.map((professional) => (
                      <ChoiceCard
                        key={professional.id}
                        selected={professionalId === professional.id}
                        onClick={() => setValue('professionalId', professional.id)}
                        icon="user"
                        title={professional.fullName}
                        subtitle="Profesional"
                      />
                    ))}
                  </div>
                )}
              </div>
            </Card>

            <Card className="space-y-5">
              <div>
                <CardLabel>Paso 2 · Fecha y horario</CardLabel>
                <p className="mt-1 text-sm text-muted">Solo mostramos horarios que el salón tiene libres.</p>
              </div>

              <Field label="Fecha" htmlFor="booking-date" error={errors.date?.message}>
                <Input
                  id="booking-date"
                  type="date"
                  min={today}
                  invalid={Boolean(errors.date)}
                  {...register('date', { required: 'Elegí una fecha.' })}
                />
              </Field>

              <div className="space-y-2">
                <p className="text-sm font-medium text-ink">Horario disponible</p>
                {!canLoadSlots ? (
                  <p className="text-sm text-muted">Completá servicio y profesional para ver los horarios.</p>
                ) : availability.error ? (
                  <Alert tone="error" title="No pudimos cargar los horarios">
                    {availability.error}
                  </Alert>
                ) : availability.loading || !currentAvailability ? (
                  <div className="grid grid-cols-3 gap-2 sm:grid-cols-4">
                    {Array.from({ length: 8 }).map((_, index) => (
                      <Skeleton key={index} className="h-10 w-full rounded-full" />
                    ))}
                  </div>
                ) : slots.length === 0 ? (
                  <p className="text-sm text-muted">No hay horarios disponibles para esa fecha. Probá otro día.</p>
                ) : (
                  <div className="grid grid-cols-3 gap-2 sm:grid-cols-4">
                    {slots.map((slot) => (
                      <button
                        key={slot}
                        type="button"
                        aria-pressed={startAt === slot}
                        onClick={() => setValue('startAt', slot, { shouldValidate: true })}
                        className={cn(
                          'h-10 rounded-full border text-sm font-semibold transition-colors',
                          startAt === slot
                            ? 'border-brand bg-brand text-white'
                            : 'border-line bg-surface text-ink hover:border-brand/40 hover:bg-brand-soft/40',
                        )}
                      >
                        {formatTime(slot)}
                      </button>
                    ))}
                  </div>
                )}
                {errors.startAt?.message && <p className="text-xs font-medium text-danger">{errors.startAt.message}</p>}
              </div>
            </Card>

            <Card className="space-y-5">
              <div>
                <CardLabel>Paso 3 · Tus datos</CardLabel>
                <p className="mt-1 text-sm text-muted">Usamos el teléfono para identificar tu turno.</p>
              </div>

              <div className="grid gap-4 sm:grid-cols-2">
                <Field label="Nombre" htmlFor="booking-name" required error={errors.clientName?.message}>
                  <Input
                    id="booking-name"
                    placeholder="Nombre y apellido"
                    autoComplete="name"
                    invalid={Boolean(errors.clientName)}
                    {...register('clientName', {
                      required: 'Ingresá tu nombre.',
                      maxLength: { value: 150, message: 'El nombre no puede superar los 150 caracteres.' },
                    })}
                  />
                </Field>

                <Field label="Teléfono" htmlFor="booking-phone" required error={errors.clientPhone?.message}>
                  <Input
                    id="booking-phone"
                    type="tel"
                    placeholder="11 5555 1234"
                    autoComplete="tel"
                    invalid={Boolean(errors.clientPhone)}
                    {...register('clientPhone', {
                      required: 'Ingresá tu teléfono.',
                      validate: (value) => /\d/.test(value) || 'El teléfono no es válido.',
                    })}
                  />
                </Field>
              </div>
            </Card>

            {selectedService && selectedProfessional && startAt && (
              <div className="rounded-2xl border border-brand/20 bg-brand-soft/35 p-4">
                <p className="text-sm font-semibold text-ink">
                  {selectedService.name} · {formatCurrency(selectedService.price)}
                </p>
                <p className="mt-1 text-sm text-muted">
                  {selectedProfessional.fullName} · {formatLongDate(toSalonDateInput(new Date(startAt)))} · {formatTime(startAt)}
                </p>
              </div>
            )}

            <Button type="submit" fullWidth loading={isSubmitting}>
              Confirmar turno
              <Icon name="arrow-right" size={16} />
            </Button>
            <p className="text-center text-xs leading-relaxed text-muted">
              Al confirmar vas a recibir un código para consultar, cancelar o reprogramar tu turno.
            </p>
          </form>
        )}
      </div>
    </PublicShell>
  );
}

interface ChoiceCardProps {
  selected: boolean;
  onClick: () => void;
  icon: IconName;
  title: string;
  subtitle?: string;
}

function ChoiceCard({ selected, onClick, icon, title, subtitle }: ChoiceCardProps) {
  return (
    <button
      type="button"
      aria-pressed={selected}
      onClick={onClick}
      className={cn(
        'flex items-center gap-3 rounded-2xl border p-3.5 text-left transition-colors',
        selected
          ? 'border-brand bg-brand-soft/45 shadow-sm shadow-brand/10'
          : 'border-line bg-surface hover:border-brand/40 hover:bg-brand-soft/20',
      )}
    >
      <span className={cn('flex size-9 shrink-0 items-center justify-center rounded-xl', selected ? 'bg-brand text-white' : 'bg-canvas text-brand')}>
        <Icon name={icon} size={16} />
      </span>
      <span className="min-w-0 flex-1">
        <span className="block truncate text-sm font-semibold text-ink">{title}</span>
        {subtitle && <span className="mt-0.5 block truncate text-xs text-muted">{subtitle}</span>}
      </span>
      {selected && <Icon name="check" size={16} className="shrink-0 text-brand" />}
    </button>
  );
}
