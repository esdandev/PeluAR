import { useEffect, useMemo, useRef, useState } from 'react';
import { useForm } from 'react-hook-form';
import { useNavigate } from '@tanstack/react-router';
import {
  Alert,
  Button,
  Card,
  CardLabel,
  EmptyState,
  Field,
  Icon,
  Input,
  Skeleton,
  cn,
  type IconName,
} from '../../components/ui';
import { PublicShell } from '../../components/layout';
import { getAvailability } from '../../features/availability';
import { getNationalHolidays, isBlockedHoliday, type NationalHoliday } from '../../features/holidays';
import {
  HolidayCalendar,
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
  const [step, setStep] = useState(0);
  const [holidayYear, setHolidayYear] = useState(() => Number(toSalonDateInput().slice(0, 4)));
  const stepHeadingRef = useRef<HTMLHeadingElement>(null);
  const errorRef = useRef<HTMLDivElement>(null);
  const previousStep = useRef(step);
  const advancing = useRef(false);
  const today = useMemo(() => toSalonDateInput(), []);
  const catalog = useAsyncData(getPublicCatalog, [], null as PublicCatalog | null);

  const {
    register,
    handleSubmit,
    setValue,
    setError,
    trigger,
    watch,
    formState: { errors, isSubmitting },
  } = useForm<BookingFormValues>({
    mode: 'onBlur',
    reValidateMode: 'onChange',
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
  const holidays = useAsyncData(() => getNationalHolidays(holidayYear), [holidayYear], [] as NationalHoliday[]);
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

  useEffect(() => {
    if (previousStep.current !== step) {
      stepHeadingRef.current?.focus({ preventScroll: true });
      stepHeadingRef.current?.scrollIntoView?.({ block: 'start' });
    }
    previousStep.current = step;
  }, [step]);

  useEffect(() => {
    if (errors.root?.message) {
      errorRef.current?.focus({ preventScroll: true });
      errorRef.current?.scrollIntoView?.({ block: 'start' });
    }
  }, [errors.root?.message]);

  const nextStep = async () => {
    if (advancing.current) return;
    advancing.current = true;
    const fields: (keyof BookingFormValues)[] = step === 0
      ? ['branchId', 'serviceId', 'professionalId']
      : ['date', 'startAt'];
    try {
      if (await trigger(fields)) setStep(step + 1);
    } finally {
      advancing.current = false;
    }
  };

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
        <section className="overflow-hidden rounded-3xl border border-line bg-brand px-6 py-8 text-white shadow-[0_24px_60px_-34px_rgb(18_17_16_/_0.5)] sm:px-9 sm:py-10">
          <p className="text-[11px] font-semibold uppercase tracking-[0.22em] text-accent">Jorge Ávalos · Reserva online</p>
          <h1 className="mt-3 max-w-lg font-display text-4xl font-normal leading-tight sm:text-5xl">Un momento para vos.</h1>
          <p className="mt-3 max-w-md text-sm leading-relaxed text-white/80 sm:text-base">
            Elegí tu servicio y encontrá el horario disponible en 25 de Mayo 412. Reservá en tres pasos, sin cuenta.
          </p>
        </section>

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
          />
        ) : (
          <form className="space-y-5 pb-32" onSubmit={(event) => { if (step < 2) { event.preventDefault(); void nextStep(); } else void onSubmit(event); }} noValidate>
            <nav aria-label={`Progreso de reserva: Paso ${step + 1} de 3`}>
              <div className="mb-2 flex items-baseline justify-between text-xs font-semibold text-muted">
                <h2 ref={stepHeadingRef} tabIndex={-1} className="scroll-mt-20 font-display text-xl font-medium text-ink outline-none">{['Servicio', 'Fecha y horario', 'Tus datos'][step]}</h2>
                <span>Paso {step + 1} de 3</span>
              </div>
              <ol className="flex gap-2">
                {['Servicio', 'Fecha y horario', 'Tus datos'].map((label, index) => (
                  <li key={label} aria-current={index === step ? 'step' : undefined} className="flex-1">
                    <span className="sr-only">{label}</span>
                    <span aria-hidden="true" className={cn('block h-1.5 w-full rounded-full transition-colors', index <= step ? 'bg-accent' : 'bg-line')} />
                  </li>
                ))}
              </ol>
            </nav>
            {errors.root?.message && (
              <div ref={errorRef} tabIndex={-1} className="scroll-mt-20 outline-none">
                <Alert tone="error" title="No pudimos confirmar el turno">
                  {errors.root.message}
                </Alert>
              </div>
            )}

            <input type="hidden" {...register('branchId', { required: 'Elegí una sucursal.' })} />
            <input type="hidden" {...register('serviceId', { required: 'Elegí un servicio.' })} />
            <input type="hidden" {...register('professionalId', { required: 'Elegí un profesional.' })} />
            <input type="hidden" {...register('startAt', { required: 'Elegí un horario disponible.' })} />

            <div hidden={step !== 0}><Card className="space-y-6">
              <div>
                <CardLabel>Paso 1 · Servicio</CardLabel>
                <p className="mt-1 text-sm text-muted">Elegí qué te vas a hacer.</p>
              </div>

              {branches.length > 1 && (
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
              )}

              <div className="space-y-2">
                <p className="text-sm font-medium text-ink">Servicio</p>
                {errors.serviceId?.message && <p className="text-xs font-medium text-danger">{errors.serviceId.message}</p>}
                {branchServices.length === 0 ? (
                  <p className="text-sm text-muted">Esta sucursal todavía no tiene servicios disponibles.</p>
                ) : (
                  <div className="grid gap-3 sm:grid-cols-2">
                    {branchServices.map((service) => {
                      const selected = serviceId === service.id;
                      return (
                        <button
                          key={service.id}
                          type="button"
                          onClick={() => setValue('serviceId', service.id)}
                          aria-pressed={selected}
                          className={cn(
                            'flex flex-col overflow-hidden rounded-2xl border p-2.5 text-left transition-all',
                            selected ? 'border-accent bg-brand-soft/80 shadow-sm' : 'border-line bg-surface hover:border-accent/60',
                          )}
                        >
                          <img
                            src={service.photoUrl ?? '/images/service-placeholder.svg'}
                            alt={service.name}
                            className="aspect-[16/9] w-full rounded-xl object-cover"
                          />
                          <div className="mt-2.5 px-1">
                            <p className="truncate font-semibold text-ink">{service.name}</p>
                            <div className="mt-1 flex items-center justify-between gap-2 text-xs">
                              <span className="text-muted">{service.durationMinutes} min</span>
                              <span className="font-semibold text-ink">{formatCurrency(service.price)}</span>
                            </div>
                          </div>
                        </button>
                      );
                    })}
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
            </Card></div>

            <div hidden={step !== 1}><Card className="space-y-5">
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
                  {...register('date', { required: 'Elegí una fecha.', validate: (value) => {
                    if (holidays.loading || holidays.error || Number(value.slice(0, 4)) !== holidayYear) return 'No se pudieron verificar los feriados de esta fecha.';
                    return !holidays.data.some((holiday) => holiday.date === value && isBlockedHoliday(holiday)) || 'No se pueden reservar turnos en feriados nacionales.';
                  }, onChange: (event) => { const year = Number(event.target.value.slice(0, 4)); if (year >= 1900 && year <= 2100) setHolidayYear(year); } })}
                />
              </Field>
              <HolidayCalendar value={date} minimum={today} holidays={holidays.data} onYearChange={setHolidayYear} onChange={(value) => setValue('date', value, { shouldValidate: true })} />
              {holidays.loading && <p className="text-xs text-muted">Consultando feriados nacionales…</p>}
              {holidays.error && <Alert tone="error" title="No pudimos consultar los feriados"><span>Reintentá antes de reservar. </span><Button type="button" variant="secondary" size="sm" onClick={holidays.reload}>Reintentar</Button></Alert>}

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
                          'min-h-12 rounded-full border text-sm font-semibold transition-colors',
                          startAt === slot
                            ? 'border-brand bg-brand text-white'
                            : 'border-line bg-surface text-ink hover:border-accent/60 hover:bg-brand-soft/50',
                        )}
                      >
                        {formatTime(slot)}
                      </button>
                    ))}
                  </div>
                )}
                {errors.startAt?.message && <p className="text-xs font-medium text-danger">{errors.startAt.message}</p>}
              </div>
            </Card></div>

            <div hidden={step !== 2}><Card className="space-y-5">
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
                    enterKeyHint="next"
                    className="min-h-12"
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
                    inputMode="tel"
                    enterKeyHint="done"
                    placeholder="381 555 1234"
                    autoComplete="tel"
                    className="min-h-12"
                    invalid={Boolean(errors.clientPhone)}
                    {...register('clientPhone', {
                      required: 'Ingresá tu teléfono.',
                      validate: (value) => /\d/.test(value) || 'El teléfono no es válido.',
                    })}
                  />
                </Field>
              </div>
            </Card></div>

            {step === 2 && selectedService && selectedProfessional && startAt && (
              <div className="rounded-2xl border border-brand/20 bg-brand-soft/35 p-4">
                <p className="text-sm font-semibold text-ink">
                  {selectedService.name} · {formatCurrency(selectedService.price)}
                </p>
                <p className="mt-1 text-sm text-muted">
                  {selectedProfessional.fullName} · {formatLongDate(toSalonDateInput(new Date(startAt)))} · {formatTime(startAt)}
                </p>
              </div>
            )}

            <div className="fixed inset-x-0 bottom-0 z-30 border-t border-line bg-surface/95 px-4 pt-3 pb-[max(0.75rem,env(safe-area-inset-bottom))] backdrop-blur shadow-[0_-8px_24px_-16px_rgb(18_17_16_/_0.25)]">
              <div className="mx-auto flex w-full max-w-3xl gap-3">
                {step > 0 && <Button type="button" variant="secondary" className="min-h-12" onClick={() => setStep((current) => current - 1)}>Atrás</Button>}
                <Button type="submit" fullWidth className="min-h-12" loading={isSubmitting}>
                  {step === 2 ? 'Confirmar turno' : 'Continuar'}
                  <Icon name="arrow-right" size={16} />
                </Button>
              </div>
            </div>
            {step === 2 && <p className="text-center text-xs leading-relaxed text-muted">
              Al confirmar vas a recibir un código para consultar, cancelar o reprogramar tu turno.
            </p>}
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
        'flex min-h-12 items-center gap-3 rounded-2xl border p-3.5 text-left transition-colors',
        selected
          ? 'border-accent bg-brand-soft/70 shadow-sm shadow-ink/5'
          : 'border-line bg-surface hover:border-accent/50 hover:bg-brand-soft/30',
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
