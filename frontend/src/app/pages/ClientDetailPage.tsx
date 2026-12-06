import { useEffect, useState } from 'react';
import { useForm } from 'react-hook-form';
import { Link } from '@tanstack/react-router';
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
  Textarea,
} from '../../components/ui';
import { getClient, updateClient, type ClientDetail } from '../../features/clients';
import { statusMeta } from '../../features/appointments';
import { formatCurrency, formatShortDate, formatTime, toSalonDateInput } from '../../lib/dates';
import { useAsyncData } from '../../lib/use-async-data';

interface ClientDetailPageProps {
  clientId: string;
}

interface ClientFormValues {
  fullName: string;
  phone: string;
  notes: string;
}

export function ClientDetailPage({ clientId }: ClientDetailPageProps) {
  const { data: client, loading, error, reload } = useAsyncData(
    () => getClient(clientId),
    [clientId],
    null as ClientDetail | null,
  );
  const [notice, setNotice] = useState<string | null>(null);
  const [actionError, setActionError] = useState<string | null>(null);

  const {
    register,
    handleSubmit,
    reset,
    formState: { errors, isSubmitting, isDirty },
  } = useForm<ClientFormValues>({
    defaultValues: { fullName: '', phone: '', notes: '' },
  });

  useEffect(() => {
    if (client) reset({ fullName: client.fullName, phone: client.phone, notes: client.notes ?? '' });
  }, [client, reset]);

  const onSubmit = handleSubmit(async (values) => {
    setNotice(null);
    setActionError(null);
    try {
      await updateClient(clientId, {
        fullName: values.fullName.trim(),
        phone: values.phone.trim(),
        notes: values.notes.trim() || null,
      });
      setNotice('Ficha actualizada.');
      reload();
    } catch (cause) {
      setActionError(cause instanceof Error ? cause.message : 'No se pudo actualizar la ficha.');
    }
  });

  if (loading && !client) {
    return (
      <div className="mx-auto w-full max-w-3xl space-y-4">
        <Skeleton className="h-9 w-44" />
        <Skeleton className="h-64 w-full rounded-3xl" />
        <Skeleton className="h-48 w-full rounded-3xl" />
      </div>
    );
  }

  if (error || !client) {
    return (
      <div className="mx-auto w-full max-w-3xl space-y-4">
        <Link to="/clients" className="inline-flex items-center gap-1.5 text-xs font-semibold text-muted hover:text-ink">
          <Icon name="chevron-left" size={14} />
          Volver a clientes
        </Link>
        <Alert tone="error" title="No pudimos cargar el cliente">
          <div className="flex flex-wrap items-center gap-3">
            <span>{error ?? 'El cliente no existe o no está disponible.'}</span>
            <Button variant="secondary" size="sm" onClick={reload}>
              Reintentar
            </Button>
          </div>
        </Alert>
      </div>
    );
  }

  return (
    <div className="mx-auto w-full max-w-3xl space-y-5">
      <Link to="/clients" className="inline-flex items-center gap-1.5 text-xs font-semibold text-muted transition-colors hover:text-ink">
        <Icon name="chevron-left" size={14} />
        Volver a clientes
      </Link>

      <PageHeader
        eyebrow="Ficha del cliente"
        title={client.fullName}
        description={`${client.phone} · ${client.history.length} ${client.history.length === 1 ? 'turno' : 'turnos'} en el historial`}
        actions={<Badge tone="brand">Cliente</Badge>}
      />

      {notice && (
        <Alert tone="success" title="Listo" onDismiss={() => setNotice(null)}>
          {notice}
        </Alert>
      )}

      {actionError && (
        <Alert tone="error" title="No pudimos guardar los cambios" onDismiss={() => setActionError(null)}>
          {actionError}
        </Alert>
      )}

      <Card className="space-y-5">
        <div>
          <CardLabel>Datos y notas</CardLabel>
          <p className="mt-1 text-sm text-muted">Los datos se usan para identificar al cliente en la agenda.</p>
        </div>

        <form className="space-y-4" onSubmit={onSubmit} noValidate>
          <div className="grid gap-4 sm:grid-cols-2">
            <Field label="Nombre" htmlFor="client-full-name" required error={errors.fullName?.message}>
              <Input
                id="client-full-name"
                invalid={Boolean(errors.fullName)}
                {...register('fullName', {
                  required: 'Ingresá el nombre.',
                  maxLength: { value: 150, message: 'El nombre no puede superar los 150 caracteres.' },
                })}
              />
            </Field>

            <Field label="Teléfono" htmlFor="client-phone-edit" required error={errors.phone?.message}>
              <Input
                id="client-phone-edit"
                type="tel"
                invalid={Boolean(errors.phone)}
                {...register('phone', {
                  required: 'Ingresá el teléfono.',
                  validate: (value) => /\d/.test(value) || 'El teléfono no es válido.',
                })}
              />
            </Field>
          </div>

          <Field
            label="Notas internas"
            htmlFor="client-notes"
            hint="Preferencias, alergias o cualquier dato útil para atenderlo mejor."
            error={errors.notes?.message}
          >
            <Textarea
              id="client-notes"
              placeholder="Ej. prefiere turnos por la mañana, usa productos sin sulfatos..."
              invalid={Boolean(errors.notes)}
              {...register('notes', {
                maxLength: { value: 1000, message: 'Las notas no pueden superar los 1000 caracteres.' },
              })}
            />
          </Field>

          <div className="flex justify-end">
            <Button type="submit" loading={isSubmitting} disabled={!isDirty}>
              Guardar cambios
            </Button>
          </div>
        </form>
      </Card>

      <Card className="space-y-4">
        <div className="flex items-center justify-between gap-3">
          <div>
            <CardLabel>Historial de turnos</CardLabel>
            <p className="mt-1 text-sm text-muted">Todos los turnos del cliente, del más reciente al más antiguo.</p>
          </div>
          <Badge tone="neutral">{client.history.length}</Badge>
        </div>

        {client.history.length === 0 ? (
          <EmptyState
            icon="calendar"
            title="Sin turnos todavía"
            description="Cuando el cliente reserve o se le cargue un turno, va a aparecer acá."
          />
        ) : (
          <div className="space-y-2">
            {client.history.map((appointment) => {
              const status = statusMeta[appointment.status];
              return (
                <Link
                  key={appointment.id}
                  to="/appointments/$appointmentId"
                  params={{ appointmentId: appointment.id }}
                  className="flex items-center gap-3 rounded-2xl border border-line/80 bg-canvas/40 p-3 transition-colors hover:border-brand/40 hover:bg-brand-soft/20"
                >
                  <span className="flex w-14 shrink-0 flex-col items-center rounded-xl bg-surface py-1.5">
                    <span className="font-display text-lg leading-none text-ink">{formatTime(appointment.startAt)}</span>
                    <span className="mt-1 text-[9px] uppercase tracking-wide text-muted">{formatShortDate(toSalonDateInput(new Date(appointment.startAt)))}</span>
                  </span>
                  <span className="min-w-0 flex-1">
                    <span className="block truncate text-sm font-semibold text-ink">{appointment.serviceName}</span>
                    <span className="block truncate text-xs text-muted">
                      {appointment.professionalName} · {formatCurrency(appointment.price)}
                    </span>
                  </span>
                  <Badge tone={status.tone} size="sm" className="shrink-0">
                    {status.label}
                  </Badge>
                </Link>
              );
            })}
          </div>
        )}
      </Card>
    </div>
  );
}
