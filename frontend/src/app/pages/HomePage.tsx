import { Link } from '@tanstack/react-router';
import { Badge, Card, CardLabel, Icon, buttonClassName } from '../../components/ui';
import { PublicShell } from '../../components/layout';

const preview = [
  { time: '09:00', name: 'Sofía M.', service: 'Corte', professional: 'Ana', tone: 'brand' as const, label: 'Confirmado' },
  { time: '10:30', name: 'Martín R.', service: 'Corte + barba', professional: 'Beto', tone: 'success' as const, label: 'Atendido' },
  { time: '12:00', name: 'Lucía P.', service: 'Corte + Barba', professional: 'Beto', tone: 'neutral' as const, label: 'Programado' },
];

export function HomePage() {
  return (
    <PublicShell>
      <div className="overflow-hidden">
        <section className="mx-auto grid w-full max-w-6xl items-center gap-12 px-5 pb-16 pt-8 sm:px-8 lg:grid-cols-[1.05fr_0.95fr] lg:gap-16 lg:pb-24 lg:pt-16">
          <div>
            <Badge tone="brand">Peluquería · turnos online</Badge>
            <h1 className="mt-5 max-w-xl font-display text-5xl leading-[0.98] tracking-tight text-ink text-balance sm:text-6xl">
              Tu próximo turno, sin llamadas.
            </h1>
            <p className="mt-5 max-w-lg text-base leading-relaxed text-muted">
              Elegí el servicio, el profesional y el horario que te quede cómodo. La agenda del salón se actualiza sola.
            </p>

            <div className="mt-8 flex flex-wrap items-center gap-3">
              <Link to="/reservar" className={buttonClassName('primary', 'md')}>
                Reservar turno
                <Icon name="arrow-right" size={16} />
              </Link>
              <Link to="/login" className={buttonClassName('secondary', 'md')}>
                Soy del salón
                <Icon name="chevron-right" size={16} />
              </Link>
            </div>
            <p className="mt-4 text-xs text-muted">Reservá online y guardá el código de tu turno.</p>

            <div className="mt-10 grid max-w-md grid-cols-3 gap-4 border-t border-line/80 pt-5">
              <Feature icon="calendar" label="Agenda clara" />
              <Feature icon="users" label="Clientes" />
              <Feature icon="scissors" label="Tu equipo" />
            </div>
          </div>

          <div className="relative mx-auto w-full max-w-md lg:max-w-none">
            <div className="absolute -inset-6 rounded-[3rem] bg-brand-soft/45 blur-2xl" />
            <Card className="relative p-5 sm:p-6">
              <div className="flex items-start justify-between gap-4">
                <div>
                  <CardLabel>Hoy</CardLabel>
                  <p className="font-display text-2xl text-ink">Agenda del salón</p>
                </div>
                <Badge tone="success">3 turnos</Badge>
              </div>

              <div className="mt-5 space-y-2.5">
                {preview.map((item) => (
                  <div key={item.time} className="flex items-center gap-3 rounded-2xl border border-line bg-canvas/45 p-3">
                    <span className="w-12 shrink-0 font-display text-lg text-ink">{item.time}</span>
                    <div className="min-w-0 flex-1">
                      <p className="truncate text-sm font-semibold text-ink">{item.name}</p>
                      <p className="truncate text-xs text-muted">
                        {item.service} · {item.professional}
                      </p>
                    </div>
                    <Badge tone={item.tone} size="sm">
                      {item.label}
                    </Badge>
                  </div>
                ))}
              </div>

              <div className="mt-5 flex items-center justify-between rounded-2xl bg-brand-soft/45 px-3 py-2.5 text-xs text-brand-dark">
                <span className="font-semibold">Todo el día, en una vista</span>
                <Icon name="sparkles" size={15} />
              </div>
            </Card>
          </div>
        </section>

        <section className="mx-auto w-full max-w-6xl px-5 pb-20 sm:px-8">
          <div className="grid gap-4 sm:grid-cols-3">
            <Step number="1" title="Elegí tu servicio" text="Mirá duración y precio antes de reservar." />
            <Step number="2" title="Buscá tu horario" text="Solo se muestran los turnos realmente disponibles." />
            <Step number="3" title="Confirmá y listo" text="Guardá el código para consultar o reprogramar." />
          </div>
        </section>
      </div>
    </PublicShell>
  );
}

function Feature({ icon, label }: { icon: 'calendar' | 'users' | 'scissors'; label: string }) {
  return (
    <div className="flex flex-col gap-2 text-xs text-muted">
      <span className="flex size-8 items-center justify-center rounded-xl bg-surface text-brand shadow-sm shadow-ink/5">
        <Icon name={icon} size={15} />
      </span>
      {label}
    </div>
  );
}

function Step({ number, title, text }: { number: string; title: string; text: string }) {
  return (
    <div className="rounded-3xl border border-line bg-surface/70 p-4">
      <span className="flex size-8 items-center justify-center rounded-full bg-brand-soft/70 text-sm font-semibold text-brand-dark">
        {number}
      </span>
      <p className="mt-3 font-semibold text-ink">{title}</p>
      <p className="mt-1 text-sm leading-relaxed text-muted">{text}</p>
    </div>
  );
}
