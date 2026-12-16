import { Link } from '@tanstack/react-router';
import { Icon, buttonClassName } from '../../../components/ui';
import { SALON_BRAND } from '../brand-config';

export function HeroSection() {
  return (
    <section className="mx-auto w-full max-w-6xl px-5 pb-14 pt-8 sm:px-8 lg:pb-20 lg:pt-14">
      <div className="grid items-end gap-10 lg:grid-cols-[1.15fr_0.85fr] lg:gap-14">
        <div>
          <p className="inline-flex items-center gap-2 border-b border-accent/40 pb-1.5 text-[11px] font-semibold uppercase tracking-[0.22em] text-accent">
            <Icon name="sparkles" size={13} />
            {SALON_BRAND.partner} · {SALON_BRAND.city}
          </p>

          <h1 className="mt-6 font-display text-[2.85rem] font-normal leading-[0.98] tracking-tight text-ink text-balance sm:text-6xl lg:text-[4.25rem]">
            Alta peluquería,{' '}
            <span className="italic text-accent">diagnóstico</span> y oficio.
          </h1>

          <p className="mt-5 max-w-lg text-base leading-relaxed text-muted">
            {SALON_BRAND.trajectory} en Tucumán. Cada visita comienza con un diagnóstico capilar personalizado y reserva online directa en nuestra casa central.
          </p>

          <div className="mt-8 flex flex-col gap-3 sm:flex-row sm:items-center">
            <Link to="/reservar" className={buttonClassName('primary', 'md', 'min-h-12 w-full sm:w-auto px-7')}>
              Reservar turno
              <Icon name="arrow-right" size={16} />
            </Link>
            <a href={SALON_BRAND.mapsHref} target="_blank" rel="noopener noreferrer" className={buttonClassName('secondary', 'md', 'min-h-12 w-full sm:w-auto px-6')}>
              <Icon name="map-pin" size={16} className="text-accent" />
              {SALON_BRAND.address}
            </a>
          </div>
        </div>

        <aside className="rounded-3xl border border-line bg-brand p-6 text-white shadow-[0_24px_60px_-32px_rgb(18_17_16_/_0.55)] sm:p-8">
          <div className="flex items-center justify-between border-b border-white/15 pb-4">
            <span className="text-[11px] font-semibold uppercase tracking-[0.22em] text-brand-soft/80">
              Casa Central
            </span>
            <span className="rounded-full border border-accent/50 px-3 py-1 text-[11px] font-medium text-brand-soft">
              Agenda abierta
            </span>
          </div>

          <p className="mt-5 font-display text-3xl leading-tight text-white">
            Reservá tu espacio en tres pasos, sin llamadas.
          </p>
          <p className="mt-2.5 text-sm leading-relaxed text-white/75">
            Elegí el ritual o servicio, consultá la disponibilidad real del salón y guardá el código de tu turno.
          </p>

          <dl className="mt-6 grid grid-cols-3 gap-3 border-t border-white/15 pt-5 text-left">
            <div>
              <dt className="text-[10px] font-semibold uppercase tracking-[0.16em] text-white/60">Oficio</dt>
              <dd className="mt-1 font-display text-xl text-white">40 años</dd>
            </div>
            <div>
              <dt className="text-[10px] font-semibold uppercase tracking-[0.16em] text-white/60">Alianza</dt>
              <dd className="mt-1 font-display text-xl text-white">L&apos;Oréal</dd>
            </div>
            <div>
              <dt className="text-[10px] font-semibold uppercase tracking-[0.16em] text-white/60">Horario</dt>
              <dd className="mt-1 font-display text-xl text-white">09–21 hs</dd>
            </div>
          </dl>
        </aside>
      </div>
    </section>
  );
}
