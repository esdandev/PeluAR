import { useEffect, useMemo, useState } from 'react';
import { useForm } from 'react-hook-form';
import { Link, useNavigate } from '@tanstack/react-router';
import {
  Alert,
  Button,
  Card,
  CardLabel,
  Field,
  Icon,
  Input,
  PageHeader,
  Select,
  Skeleton,
  cn,
} from '../../components/ui';
import { createAppointment } from '../../features/appointments';
import { useBranchSelection } from '../../features/branches';
import { getAvailability } from '../../features/availability';
import { searchClients, getClient, type ClientDetail, type ClientSummary } from '../../features/clients';
import { listProfessionals } from '../../features/professionals';
import { listServices } from '../../features/services';
import { formatCurrency, formatLongDate, formatTime, toSalonDateInput } from '../../lib/dates';
import { useAsyncData } from '../../lib/use-async-data';

type ClientMode = 'existing' | 'new';

interface NewAppointmentFormValues {
  branchId: string;
  serviceId: string;
  professionalId: string;
  date: string;
  startAt: string;
  clientMode: ClientMode;
  clientId: string;
  clientName: string;
  clientPhone: string;
}

export function NewAppointmentPage() {
  const navigate = useNavigate();
  const today = useMemo(() => toSalonDateInput(), []);
  const { branchId: selectedBranchId, branch: selectedBranch, loading: branchesLoading } = useBranchSelection();
  const services = useAsyncData(listServices, [], []);
  const professionals = useAsyncData(listProfessionals, [], []);

  const {
    register,
    handleSubmit,
    setValue,
    setError,
    clearErrors,
    watch,
    formState: { errors, isSubmitting },
  } = useForm<NewAppointmentFormValues>({
    defaultValues: {
      branchId: '',
      serviceId: '',
      professionalId: '',
      date: today,
      startAt: '',
      clientMode: 'existing',
      clientId: '',
      clientName: '',
      clientPhone: '',
    },
  });

  const branchId = watch('branchId');
  const serviceId = watch('serviceId');
  const professionalId = watch('professionalId');
  const date = watch('date');
  const startAt = watch('startAt');
  const clientMode = watch('clientMode');

  const [clientQuery, setClientQuery] = useState('');
  const [selectedClient, setSelectedClient] = useState<ClientSummary | null>(null);
  const [clientResults, setClientResults] = useState<ClientSummary[] | null>(null);
  const [clientSearching, setClientSearching] = useState(false);
  const [clientSearchError, setClientSearchError] = useState<string | null>(null);

  useEffect(() => {
    if (selectedBranchId && selectedBranchId !== branchId) setValue('branchId', selectedBranchId);
  }, [selectedBranchId, branchId, setValue]);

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

  const branchServices = services.data.filter((item) => item.branchId === branchId && item.isActive);
  const branchProfessionals = professionals.data.filter(
    (item) =>
      item.isActive &&
      item.branchId === branchId &&
      (!serviceId || item.serviceIds.includes(serviceId)),
  );
  const selectedService = branchServices.find((item) => item.id === serviceId);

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

  const clientDetail = useAsyncData(
    () => (selectedClient ? getClient(selectedClient.id) : Promise.resolve(null)),
    [selectedClient?.id],
    null as ClientDetail | null,
  );
  const clientBusy = (clientDetail.data?.history ?? []).filter(
    (appointment) =>
      appointment.status === 'scheduled' || appointment.status === 'confirmed' || appointment.status === 'attended',
  );
  const slots = (currentAvailability?.startTimes ?? []).filter((slot) => {
    const start = new Date(slot).getTime();
    const end = start + (selectedService?.durationMinutes ?? 0) * 60_000;
    return !clientBusy.some(
      (appointment) => new Date(appointment.startAt).getTime() < end && start < new Date(appointment.endAt).getTime(),
    );
  });

  function changeClientMode(mode: ClientMode) {
    setValue('clientMode', mode);
    setValue('clientId', '');
    setSelectedClient(null);
    setClientResults(null);
    setClientSearchError(null);
    clearErrors(['clientId', 'clientName', 'clientPhone']);
  }

  function clearSelectedClient() {
    setSelectedClient(null);
    setValue('clientId', '');
    setClientResults(null);
  }

  async function handleClientSearch() {
    const query = clientQuery.trim();
    if (!query) {
      setClientSearchError('Ingresá un nombre o teléfono para buscar.');
      return;
    }

    setClientSearching(true);
    setClientSearchError(null);
    try {
      const results = await searchClients(query);
      setClientResults(results);
      if (results.length === 0) {
        setClientSearchError('No encontramos clientes con ese dato. Podés crear una ficha nueva.');
      }
    } catch (cause) {
      setClientSearchError(cause instanceof Error ? cause.message : 'No pudimos buscar clientes.');
    } finally {
      setClientSearching(false);
    }
  }

  function selectClient(client: ClientSummary) {
    setSelectedClient(client);
    setValue('clientId', client.id, { shouldValidate: true });
    setClientResults(null);
    setClientSearchError(null);
  }

  const onSubmit = handleSubmit(async (values) => {
    if (values.clientMode === 'existing' && !values.clientId) {
      setError('clientId', { message: 'Elegí un cliente de la búsqueda.' });
      return;
    }

    try {
      const created = await createAppointment({
        branchId: values.branchId,
        serviceId: values.serviceId,
        professionalId: values.professionalId,
        startAt: values.startAt,
        ...(values.clientMode === 'existing'
          ? { clientId: values.clientId }
          : { clientName: values.clientName.trim(), clientPhone: values.clientPhone.trim() }),
      });
      await navigate({ to: '/appointments/$appointmentId', params: { appointmentId: created.id } });
    } catch (cause) {
      setError('root', { message: cause instanceof Error ? cause.message : 'No se pudo crear el turno.' });
    }
  });

  return (
    <div className="mx-auto w-full max-w-3xl space-y-5">
      <Link to="/dashboard" className="inline-flex items-center gap-1.5 text-xs font-semibold text-muted transition-colors hover:text-ink">
        <Icon name="chevron-left" size={14} />
        Volver a la agenda
      </Link>

      <PageHeader
        eyebrow="Agenda"
        title="Nuevo turno"
        description="Cargá un turno manual para un cliente existente o una ficha nueva."
      />

      <form className="space-y-5" onSubmit={onSubmit} noValidate>
        {errors.root?.message && <Alert tone="error" title="No pudimos crear el turno">{errors.root.message}</Alert>}

        <Card className="space-y-5">
          <div>
            <CardLabel>Turno</CardLabel>
            <p className="mt-1 text-sm text-muted">Elegí sucursal, servicio, profesional y horario.</p>
          </div>

          <div className="grid gap-4 sm:grid-cols-2">
            <Field label="Sucursal" htmlFor="new-branch" error={errors.branchId?.message}>
              <input id="new-branch" type="hidden" {...register('branchId', { required: 'Elegí una sucursal.' })} />
              {branchesLoading ? (
                <Skeleton className="h-11 w-full" />
              ) : (
                <div className="flex h-11 items-center rounded-2xl border border-line bg-canvas/70 px-4 text-sm text-ink">
                  {selectedBranch?.name ?? 'Elegí una sucursal'}
                </div>
              )}
            </Field>

            <Field label="Servicio" htmlFor="new-service" required error={errors.serviceId?.message}>
              {services.loading ? (
                <Skeleton className="h-11 w-full" />
              ) : (
                <Select
                  id="new-service"
                  disabled={!branchId}
                  invalid={Boolean(errors.serviceId)}
                  {...register('serviceId', { required: 'Elegí un servicio.' })}
                >
                  <option value="">Elegí un servicio</option>
                  {branchServices.map((item) => (
                    <option key={item.id} value={item.id}>
                      {item.name}
                    </option>
                  ))}
                </Select>
              )}
            </Field>

            <Field label="Profesional" htmlFor="new-professional" required error={errors.professionalId?.message}>
              {professionals.loading ? (
                <Skeleton className="h-11 w-full" />
              ) : (
                <Select
                  id="new-professional"
                  disabled={!serviceId}
                  invalid={Boolean(errors.professionalId)}
                  {...register('professionalId', { required: 'Elegí un profesional.' })}
                >
                  <option value="">Elegí un profesional</option>
                  {branchProfessionals.map((item) => (
                    <option key={item.id} value={item.id}>
                      {item.fullName}
                    </option>
                  ))}
                </Select>
              )}
            </Field>

            <Field label="Fecha" htmlFor="new-date" required error={errors.date?.message}>
              <Input
                id="new-date"
                type="date"
                min={today}
                invalid={Boolean(errors.date)}
                {...register('date', { required: 'Elegí una fecha.' })}
              />
            </Field>
          </div>

          {selectedService && (
            <p className="text-xs text-muted">
              {selectedService.durationMinutes} min · {formatCurrency(selectedService.price)}
              {selectedService.bufferMinutes > 0 ? ` · ${selectedService.bufferMinutes} min de limpieza` : ''}
            </p>
          )}

          {services.error && (
            <Alert tone="error" title="No pudimos cargar los servicios">
              {services.error}
            </Alert>
          )}
          {professionals.error && (
            <Alert tone="error" title="No pudimos cargar los profesionales">
              {professionals.error}
            </Alert>
          )}

          <div className="space-y-2">
            <p className="text-sm font-medium text-ink">Horario disponible</p>
            <input type="hidden" {...register('startAt', { required: 'Elegí un horario disponible.' })} />
            {!canLoadSlots ? (
              <p className="text-sm text-muted">Completá sucursal, servicio, profesional y fecha para ver los horarios.</p>
            ) : availability.error ? (
              <Alert tone="error" title="No pudimos cargar la disponibilidad">
                {availability.error}
              </Alert>
            ) : availability.loading || !currentAvailability || (selectedClient && clientDetail.loading) ? (
              <div className="grid grid-cols-3 gap-2 sm:grid-cols-4">
                {Array.from({ length: 8 }).map((_, index) => (
                  <Skeleton key={index} className="h-9 w-full rounded-full" />
                ))}
              </div>
            ) : slots.length === 0 ? (
              <p className="text-sm text-muted">No hay horarios disponibles para esa fecha. Probá otro día o profesional.</p>
            ) : (
              <div className="grid grid-cols-3 gap-2 sm:grid-cols-4">
                {slots.map((slot) => (
                  <button
                    key={slot}
                    type="button"
                    onClick={() => setValue('startAt', slot, { shouldValidate: true })}
                    className={cn(
                      'h-9 rounded-full border text-sm font-semibold transition-colors',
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
            {errors.startAt && <p className="text-xs font-medium text-danger">{errors.startAt.message}</p>}
          </div>
        </Card>

        <Card className="space-y-5">
          <div>
            <CardLabel>Cliente</CardLabel>
            <p className="mt-1 text-sm text-muted">Reutilizá una ficha existente o cargá los datos del cliente.</p>
          </div>

          <div className="grid grid-cols-2 gap-2">
            <button
              type="button"
              onClick={() => changeClientMode('existing')}
              className={cn(
                'h-11 rounded-2xl border text-sm font-semibold transition-colors',
                clientMode === 'existing'
                  ? 'border-brand bg-brand text-white'
                  : 'border-line bg-surface text-muted hover:border-brand/40 hover:text-ink',
              )}
            >
              Cliente existente
            </button>
            <button
              type="button"
              onClick={() => changeClientMode('new')}
              className={cn(
                'h-11 rounded-2xl border text-sm font-semibold transition-colors',
                clientMode === 'new'
                  ? 'border-brand bg-brand text-white'
                  : 'border-line bg-surface text-muted hover:border-brand/40 hover:text-ink',
              )}
            >
              Ficha nueva
            </button>
          </div>

          <input type="hidden" {...register('clientId')} />

          {clientMode === 'existing' ? (
            <div className="space-y-3">
              {selectedClient ? (
                <div className="flex items-center gap-3 rounded-2xl border border-success/20 bg-success-soft/50 p-3">
                  <span className="flex size-9 shrink-0 items-center justify-center rounded-xl bg-surface text-success">
                    <Icon name="user" size={16} />
                  </span>
                  <div className="min-w-0 flex-1">
                    <p className="truncate text-sm font-semibold text-ink">{selectedClient.fullName}</p>
                    <p className="text-xs text-muted">{selectedClient.phone}</p>
                  </div>
                  <Button type="button" variant="ghost" size="sm" onClick={clearSelectedClient}>
                    Cambiar
                  </Button>
                </div>
              ) : (
                <>
                  <Field label="Buscar cliente" htmlFor="client-search" error={errors.clientId?.message}>
                    <div className="flex gap-2">
                      <Input
                        id="client-search"
                        value={clientQuery}
                        onChange={(event) => setClientQuery(event.target.value)}
                        placeholder="Nombre o teléfono"
                      />
                      <Button type="button" variant="secondary" onClick={handleClientSearch} loading={clientSearching}>
                        Buscar
                      </Button>
                    </div>
                  </Field>

                  {clientSearchError && (
                    <p className="text-xs font-medium text-warning">{clientSearchError}</p>
                  )}

                  {clientResults && clientResults.length > 0 && (
                    <div className="space-y-2">
                      {clientResults.map((client) => (
                        <button
                          key={client.id}
                          type="button"
                          onClick={() => selectClient(client)}
                          className="flex w-full items-center justify-between gap-3 rounded-2xl border border-line bg-canvas/40 px-3 py-2.5 text-left transition-colors hover:border-brand/40 hover:bg-brand-soft/30"
                        >
                          <span className="min-w-0">
                            <span className="block truncate text-sm font-semibold text-ink">{client.fullName}</span>
                            <span className="block text-xs text-muted">{client.phone}</span>
                          </span>
                          <Icon name="arrow-right" size={15} className="shrink-0 text-muted" />
                        </button>
                      ))}
                    </div>
                  )}
                </>
              )}
            </div>
          ) : (
            <div className="grid gap-4 sm:grid-cols-2">
              <Field label="Nombre" htmlFor="client-name" required error={errors.clientName?.message}>
                <Input
                  id="client-name"
                  placeholder="Nombre y apellido"
                  invalid={Boolean(errors.clientName)}
                  {...register('clientName', {
                    validate: (value, values) =>
                      values.clientMode === 'new' && !value.trim() ? 'Ingresá el nombre del cliente.' : true,
                  })}
                />
              </Field>

              <Field label="Teléfono" htmlFor="client-phone" required error={errors.clientPhone?.message}>
                <Input
                  id="client-phone"
                  type="tel"
                  placeholder="11 5555 1234"
                  invalid={Boolean(errors.clientPhone)}
                  {...register('clientPhone', {
                    validate: (value, values) => {
                      if (values.clientMode !== 'new') return true;
                      if (!value.trim()) return 'Ingresá el teléfono del cliente.';
                      return /\d/.test(value) ? true : 'El teléfono no es válido.';
                    },
                  })}
                />
              </Field>
            </div>
          )}
        </Card>

        <div className="flex flex-col gap-2 sm:flex-row sm:justify-end">
          <Link
            to="/dashboard"
            className="inline-flex h-11 items-center justify-center rounded-full px-5 text-sm font-semibold text-muted transition-colors hover:bg-ink/5 hover:text-ink"
          >
            Cancelar
          </Link>
          <Button type="submit" loading={isSubmitting}>
            <Icon name="check" size={16} />
            Crear turno
          </Button>
        </div>

        <p className="text-center text-xs text-muted">
          El turno se crea como confirmado para {formatLongDate(date)}.
        </p>
      </form>
    </div>
  );
}
