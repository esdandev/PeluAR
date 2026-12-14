import { useEffect, useMemo, useState } from 'react';
import { Link } from '@tanstack/react-router';
import {
  Alert,
  Badge,
  Button,
  buttonClassName,
  Card,
  CardLabel,
  EmptyState,
  Field,
  Icon,
  Input,
  PageHeader,
  Select,
  Skeleton,
  SkeletonList,
} from '../../components/ui';
import { statusMeta, useAgenda, useAgendaSummary, useBranches, type Appointment, type MetricComparison } from '../../features/appointments';
import { getStoredSession } from '../../features/auth';
import { addDays, formatCurrency, formatLongDate, formatTime, toSalonDateInput } from '../../lib/dates';

const summaryConfig = [
  { key: 'revenue', label: 'Servicios atendidos', icon: 'check', tone: 'success' },
  { key: 'total', label: 'Turnos', icon: 'calendar', tone: 'brand' },
  { key: 'confirmed', label: 'Confirmados', icon: 'check', tone: 'success' },
  { key: 'attended', label: 'Clientes atendidos', icon: 'scissors', tone: 'warning' },
  { key: 'cancelled', label: 'Cancelados', icon: 'close', tone: 'danger' },
] as const;

type SummaryKey = (typeof summaryConfig)[number]['key'];
type SummaryTone = (typeof summaryConfig)[number]['tone'];

export function DashboardPage() {
  const today = useMemo(() => toSalonDateInput(), []);
  const [date, setDate] = useState(today);
  const [branchId, setBranchId] = useState('');
  const storageKey = `peluar:last-branch:${getStoredSession()?.tenantId ?? 'local'}`;
  const branches = useBranches();
  const agenda = useAgenda(branchId, date);
  const summary = useAgendaSummary(branchId, date);

  useEffect(() => {
    if (branches.data.length === 0 || branches.loading) return;
    if (branches.data.some((item) => item.id === branchId)) return;
    let saved: string | null = null;
    try { saved = localStorage.getItem(storageKey); } catch { /* Storage may be unavailable. */ }
    setBranchId(branches.data.find((item) => item.id === saved)?.id ?? branches.data[0].id);
  }, [branches.data, branches.loading, branchId, storageKey]);

  const branch = branches.data.find((item) => item.id === branchId);
  const tomorrow = addDays(today, 1);
  const attended = agenda.data.filter((item) => item.status === 'attended');
  const counts: Record<SummaryKey, number | string> = {
    total: agenda.data.length,
    confirmed: agenda.data.filter((item) => item.status === 'confirmed').length,
    attended: new Set(attended.map((item) => item.clientId)).size,
    cancelled: agenda.data.filter((item) => item.status === 'cancelled').length,
    revenue: formatCurrency(attended.reduce((total, item) => total + item.price, 0)),
  };

  const comparisons: Record<SummaryKey, MetricComparison | undefined> = {
    revenue: summary.data?.revenue,
    total: summary.data?.total,
    confirmed: summary.data?.confirmed,
    attended: summary.data?.attendedClients,
    cancelled: summary.data?.cancelled,
  };

  const handleReload = () => {
    agenda.reload();
    summary.reload();
  };

  return (
    <div className="mx-auto w-full max-w-6xl space-y-6">
      <PageHeader
        eyebrow="Panel del salón"
        title="Agenda"
        description={branch ? `${branch.name} · ${formatLongDate(date)}` : 'Elegí una sucursal y fecha para ver los turnos.'}
        actions={
          <>
            <Button variant="secondary" size="sm" onClick={handleReload} disabled={agenda.loading || !branchId}>
              <Icon name="sparkles" size={15} />
              Actualizar
            </Button>
            <Link to="/appointments/new" className={buttonClassName('primary', 'sm')}>
              <Icon name="plus" size={15} />
              Nuevo turno
            </Link>
          </>
        }
      />

      <Card className="p-4 sm:p-5">
        <div className="grid gap-4 sm:grid-cols-[1fr_auto] sm:items-end">
          <div className="grid gap-4 sm:grid-cols-2">
            <div className="space-y-1.5">
              <p className="text-sm font-medium text-ink">Sucursal</p>
              {branches.loading ? (
                <Skeleton className="h-11 w-full" />
              ) : branches.data.length > 1 ? (
                <Select value={branchId} onChange={(event) => { const value = event.target.value; setBranchId(value); try { localStorage.setItem(storageKey, value); } catch { /* Storage may be unavailable. */ } }} aria-label="Sucursal">
                  {branches.data.map((item) => (
                    <option key={item.id} value={item.id}>
                      {item.name}
                    </option>
                  ))}
                </Select>
              ) : (
                <div className="flex h-11 items-center rounded-2xl border border-line bg-canvas/70 px-4 text-sm text-ink">
                  {branches.data[0]?.name ?? 'Sin sucursales'}
                </div>
              )}
            </div>

            <Field label="Fecha" htmlFor="agenda-date">
              <Input id="agenda-date" type="date" value={date} onChange={(event) => event.target.value && setDate(event.target.value)} />
            </Field>
          </div>

          <div className="flex items-center gap-2 sm:justify-end">
            <Button variant={date === today ? 'primary' : 'secondary'} size="sm" onClick={() => setDate(today)}>
              Hoy
            </Button>
            <Button variant={date === tomorrow ? 'primary' : 'secondary'} size="sm" onClick={() => setDate(tomorrow)}>
              Mañana
            </Button>
          </div>
        </div>

        {branches.error && (
          <div className="mt-4">
            <Alert tone="error" title="No pudimos cargar las sucursales" onDismiss={branches.reload}>
              {branches.error}
            </Alert>
          </div>
        )}
      </Card>

      <section className="grid grid-cols-2 gap-3 sm:grid-cols-3 lg:grid-cols-5" aria-label="Resumen del día seleccionado">
        {summaryConfig.map((item) => (
          <SummaryCard
            key={item.key}
            label={item.label}
            icon={item.icon}
            tone={item.tone}
            value={!branchId || agenda.loading || agenda.error ? null : counts[item.key]}
            comparison={!branchId || agenda.loading || agenda.error ? undefined : comparisons[item.key]}
          />
        ))}
      </section>

      <section className="space-y-3" aria-label="Turnos del día">
        <div className="flex items-center justify-between">
          <h2 className="font-display text-xl text-ink">Turnos</h2>
          <span className="text-xs text-muted">{formatLongDate(date)}</span>
        </div>

        {agenda.error ? (
          <Alert tone="error" title="No pudimos cargar la agenda">
            <div className="flex flex-wrap items-center gap-3">
              <span>{agenda.error}</span>
              <Button variant="secondary" size="sm" onClick={agenda.reload}>
                Reintentar
              </Button>
            </div>
          </Alert>
        ) : !branchId || agenda.loading ? (
          <SkeletonList rows={4} />
        ) : agenda.data.length === 0 ? (
          <EmptyState
            icon="calendar"
            title="No hay turnos para este día"
            description="Probá con otra fecha o mirá la agenda de mañana."
            action={
              <Button variant="secondary" size="sm" onClick={() => setDate(addDays(date, 1))}>
                Ver el día siguiente
              </Button>
            }
          />
        ) : (
          <div className="space-y-3">
            {agenda.data.map((appointment) => (
              <Link
                key={appointment.id}
                to="/appointments/$appointmentId"
                params={{ appointmentId: appointment.id }}
                className="block"
              >
                <AppointmentCard appointment={appointment} />
              </Link>
            ))}
          </div>
        )}
      </section>
    </div>
  );
}

function formatComparison(comparison: MetricComparison | undefined): { text: string; toneClass: string } | null {
  if (!comparison) return null;
  if (comparison.percentChange === null) {
    return comparison.current > 0 ? { text: 'Sin base ant.', toneClass: 'text-muted' } : null;
  }
  const rounded = Math.round(comparison.percentChange);
  if (rounded > 0) return { text: `+${rounded}% vs mes ant.`, toneClass: 'text-success' };
  if (rounded < 0) return { text: `${rounded}% vs mes ant.`, toneClass: 'text-danger' };
  return { text: '0% vs mes ant.', toneClass: 'text-muted' };
}

function SummaryCard({
  label,
  icon,
  tone,
  value,
  comparison,
}: {
  label: string;
  icon: 'calendar' | 'check' | 'scissors' | 'close';
  tone: SummaryTone;
  value: number | string | null;
  comparison?: MetricComparison;
}) {
  const toneClasses: Record<SummaryTone, string> = {
    brand: 'bg-brand-soft/70 text-brand-dark',
    success: 'bg-success-soft text-success',
    warning: 'bg-warning-soft text-warning',
    danger: 'bg-danger-soft text-danger',
  };
  const delta = formatComparison(comparison);

  return (
    <Card className="flex items-center gap-3 p-3.5 shadow-none">
      <span className={`flex size-10 shrink-0 items-center justify-center rounded-2xl ${toneClasses[tone]}`}>
        <Icon name={icon} size={18} />
      </span>
      <div className="min-w-0">
        <CardLabel>{label}</CardLabel>
        {value === null ? <Skeleton className="mt-1.5 h-6 w-8" /> : <p className="break-words font-display text-xl leading-none text-ink">{value}</p>}
        {delta && <p className={`mt-1 text-[11px] font-medium leading-tight ${delta.toneClass}`}>{delta.text}</p>}
      </div>
    </Card>
  );
}

function AppointmentCard({ appointment }: { appointment: Appointment }) {
  const status = statusMeta[appointment.status];

  return (
    <article className="flex gap-3 rounded-3xl border border-line bg-surface p-3.5 shadow-[0_14px_40px_-34px_rgb(35_28_24_/_0.5)] transition-shadow hover:shadow-[0_18px_50px_-30px_rgb(35_28_24_/_0.45)] sm:gap-4 sm:p-4">
      <div className="flex w-16 shrink-0 flex-col items-center justify-center rounded-2xl bg-canvas/80 py-2">
        <span className="font-display text-xl leading-none text-ink">{formatTime(appointment.startAt)}</span>
        <span className="mt-1 text-[10px] uppercase tracking-[0.08em] text-muted">{appointment.durationMinutes} min</span>
      </div>

      <div className="min-w-0 flex-1">
        <div className="flex flex-col gap-2 sm:flex-row sm:items-start sm:justify-between">
          <div className="min-w-0">
            <p className="truncate font-semibold text-ink">{appointment.clientName}</p>
            <p className="truncate text-sm text-muted">
              {appointment.serviceName} · {appointment.professionalName}
            </p>
          </div>
          <Badge tone={status.tone} className="w-fit shrink-0">
            {status.label}
          </Badge>
        </div>

        <div className="mt-3 flex flex-wrap items-center gap-x-4 gap-y-1 text-xs text-muted">
          <span className="inline-flex items-center gap-1">
            <Icon name="phone" size={13} />
            {appointment.clientPhone}
          </span>
          <span className="inline-flex items-center gap-1">
            <Icon name="clock" size={13} />
            {formatTime(appointment.startAt)}–{formatTime(appointment.endAt)}
          </span>
          <span className="font-medium text-ink">{formatCurrency(appointment.price)}</span>
        </div>
      </div>
    </article>
  );
}
