import { useMemo } from 'react';
import { useForm } from 'react-hook-form';
import { Link, useNavigate } from '@tanstack/react-router';
import { Button, Card, CardLabel, Field, Icon, Input, PageHeader } from '../../components/ui';
import { PublicShell } from '../../components/layout';
import { getLastBooking, rememberBookingPhone } from '../../features/public-booking';
import { formatLongDate, formatTime, toSalonDateInput } from '../../lib/dates';

interface LookupFormValues {
  appointmentId: string;
  phone: string;
}

export function LookupPage() {
  const navigate = useNavigate();
  const lastBooking = useMemo(() => getLastBooking(), []);
  const {
    register,
    handleSubmit,
    formState: { errors, isSubmitting },
  } = useForm<LookupFormValues>({ defaultValues: { appointmentId: '', phone: '' } });

  const onSubmit = handleSubmit(async (values) => {
    const id = values.appointmentId.trim();
    rememberBookingPhone(id, values.phone.trim());
    await navigate({ to: '/mi-turno/$appointmentId', params: { appointmentId: id } });
  });

  return (
    <PublicShell>
      <div className="mx-auto w-full max-w-2xl space-y-5 px-4 py-8 sm:px-6">
        <PageHeader
          eyebrow="Reservas"
          title="Mi turno"
          description="Consultá, cancelá o reprogramá tu turno con el código de la confirmación."
        />

        {lastBooking && (
          <Card className="space-y-3 border-brand/20 bg-brand-soft/25">
            <CardLabel>Último turno en este dispositivo</CardLabel>
            <Link
              to="/mi-turno/$appointmentId"
              params={{ appointmentId: lastBooking.id }}
              className="flex items-center gap-3 rounded-2xl border border-line bg-surface p-3 transition-colors hover:border-brand/40"
            >
              <span className="flex size-10 shrink-0 items-center justify-center rounded-xl bg-brand-soft/70 text-brand-dark">
                <Icon name="calendar" size={17} />
              </span>
              <span className="min-w-0 flex-1">
                <span className="block truncate text-sm font-semibold text-ink">{lastBooking.clientName}</span>
                <span className="block text-xs text-muted">
                  {formatLongDate(toSalonDateInput(new Date(lastBooking.startAt)))} · {formatTime(lastBooking.startAt)}
                </span>
              </span>
              <Icon name="chevron-right" size={17} className="shrink-0 text-muted" />
            </Link>
            <p className="text-xs text-muted">Si es tu turno, ingresá el teléfono en el siguiente paso.</p>
          </Card>
        )}

        <Card className="space-y-4">
          <div>
            <CardLabel>Buscar turno</CardLabel>
            <p className="mt-1 text-sm text-muted">El código está en la confirmación de la reserva.</p>
          </div>

          <form className="space-y-4" onSubmit={onSubmit} noValidate>
            <Field label="Código de turno" htmlFor="lookup-code" required error={errors.appointmentId?.message}>
              <Input
                id="lookup-code"
                placeholder="Pegá el código completo"
                autoComplete="off"
                invalid={Boolean(errors.appointmentId)}
                {...register('appointmentId', { required: 'Ingresá el código de tu turno.' })}
              />
            </Field>

            <Field label="Teléfono" htmlFor="lookup-phone" required error={errors.phone?.message}>
              <Input
                id="lookup-phone"
                type="tel"
                placeholder="El teléfono con el que reservaste"
                autoComplete="tel"
                invalid={Boolean(errors.phone)}
                {...register('phone', {
                  required: 'Ingresá el teléfono de la reserva.',
                  validate: (value) => /\d/.test(value) || 'El teléfono no es válido.',
                })}
              />
            </Field>

            <Button type="submit" fullWidth loading={isSubmitting}>
              Ver mi turno
              <Icon name="arrow-right" size={16} />
            </Button>
          </form>
        </Card>

        <div className="flex flex-wrap items-center justify-between gap-2 rounded-2xl border border-line bg-surface/60 px-4 py-3 text-sm text-muted">
          <span>¿Todavía no tenés turno?</span>
          <Link to="/reservar" className="font-semibold text-brand hover:text-brand-dark">
            Reservar uno
          </Link>
        </div>
      </div>
    </PublicShell>
  );
}
