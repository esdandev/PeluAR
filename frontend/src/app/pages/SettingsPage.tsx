import { useState } from 'react';
import { Link } from '@tanstack/react-router';
import {
  Badge,
  Button,
  buttonClassName,
  Card,
  CardLabel,
  Icon,
  Input,
  PageHeader,
} from '../../components/ui';
import { useAuth } from '../../features/auth';

export function SettingsPage() {
  const { session } = useAuth();
  const [copied, setCopied] = useState(false);
  const publicUrl = `${window.location.origin}/reservar`;

  const copyLink = async () => {
    try {
      await navigator.clipboard.writeText(publicUrl);
      setCopied(true);
      window.setTimeout(() => setCopied(false), 2000);
    } catch {
      // Clipboard can be unavailable outside secure contexts.
    }
  };

  return (
    <div className="mx-auto w-full max-w-3xl space-y-5">
      <PageHeader
        eyebrow="Salón"
        title="Configuración"
        description="Enlaces públicos, recordatorios y datos del sistema."
      />

      <Card className="space-y-4">
        <div>
          <CardLabel>Reserva online</CardLabel>
          <p className="mt-1 text-sm text-muted">Compartí este enlace con tus clientes para que reserven solos.</p>
        </div>
        <div className="flex flex-col gap-2 sm:flex-row">
          <Input readOnly value={publicUrl} aria-label="Enlace de reserva online" className="font-mono text-xs" />
          <Button type="button" variant="secondary" onClick={() => void copyLink()}>
            <Icon name={copied ? 'check' : 'list'} size={15} />
            {copied ? 'Copiado' : 'Copiar enlace'}
          </Button>
        </div>
        <div className="flex flex-wrap gap-2">
          <Link to="/" className={buttonClassName('secondary', 'sm')}>
            Ver landing
            <Icon name="arrow-right" size={14} />
          </Link>
          <Link to="/mi-turno" className={buttonClassName('secondary', 'sm')}>
            Consultar turno
            <Icon name="chevron-right" size={14} />
          </Link>
        </div>
      </Card>

      <Card className="space-y-4">
        <div className="flex items-center justify-between gap-3">
          <CardLabel>Recordatorios por WhatsApp</CardLabel>
          <Badge tone="warning">Deshabilitado</Badge>
        </div>
        <p className="text-sm leading-relaxed text-muted">
          El envío automático de recordatorios está deshabilitado hasta definir el proveedor de WhatsApp.
        </p>
        <div className="space-y-2">
          <ReminderRow label="24 horas antes del turno" />
          <ReminderRow label="5 horas antes del turno" />
        </div>
        <p className="text-xs text-muted">Pendiente de backend: B-21 · Proveedor real de WhatsApp.</p>
      </Card>

      <Card className="space-y-4">
        <div>
          <CardLabel>Salón</CardLabel>
          <p className="mt-1 text-sm text-muted">Accesos rápidos a la configuración operativa.</p>
        </div>
        <div className="rounded-2xl border border-line/80 bg-canvas/40 p-3">
          <p className="text-[11px] font-semibold uppercase tracking-[0.16em] text-muted">Administrador</p>
          <p className="mt-1 text-sm text-ink">{session?.email ?? '—'}</p>
        </div>
        <div className="flex flex-wrap gap-2">
          <Link to="/catalog" className={buttonClassName('secondary', 'sm')}>
            Catálogo
            <Icon name="briefcase" size={14} />
          </Link>
          <Link to="/schedules" className={buttonClassName('secondary', 'sm')}>
            Horarios
            <Icon name="clock" size={14} />
          </Link>
        </div>
      </Card>

      <Card className="space-y-3">
        <CardLabel>Sistema</CardLabel>
        <InfoRow label="Versión" value="0.1.0" />
        <InfoRow label="API" value={import.meta.env.VITE_API_URL ?? 'http://localhost:5186'} />
        <InfoRow label="Zona horaria" value="America/Argentina/Buenos_Aires" />
      </Card>
    </div>
  );
}

function ReminderRow({ label }: { label: string }) {
  return (
    <div className="flex items-center justify-between rounded-2xl border border-line bg-canvas/40 px-3 py-2.5">
      <span className="text-sm text-ink">{label}</span>
      <span className="flex h-6 w-10 items-center rounded-full bg-line p-0.5" aria-hidden="true">
        <span className="size-5 rounded-full bg-surface shadow-sm" />
      </span>
    </div>
  );
}

function InfoRow({ label, value }: { label: string; value: string }) {
  return (
    <div className="flex items-start justify-between gap-4 border-b border-line/60 pb-2 last:border-0 last:pb-0">
      <span className="text-xs font-semibold uppercase tracking-[0.12em] text-muted">{label}</span>
      <span className="break-all text-right text-sm text-ink">{value}</span>
    </div>
  );
}
