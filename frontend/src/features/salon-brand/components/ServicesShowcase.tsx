import { Link } from '@tanstack/react-router';
import { Icon } from '../../../components/ui';
import { SALON_BRAND, buildServiceWhatsAppHref } from '../brand-config';

export function ServicesShowcase() {
  return (
    <section aria-labelledby="services-heading" className="border-t border-line bg-surface/75">
      <div className="mx-auto w-full max-w-6xl px-5 py-14 sm:px-8 lg:py-20">
        <div className="flex flex-col gap-4 sm:flex-row sm:items-end sm:justify-between">
          <div>
            <p className="text-[11px] font-semibold uppercase tracking-[0.22em] text-accent">
              Carta de Experiencias
            </p>
            <h2 id="services-heading" className="mt-2 font-display text-3xl font-normal tracking-tight text-ink sm:text-4xl">
              Servicios de autor
            </h2>
          </div>
          <Link to="/reservar" className="inline-flex items-center gap-1.5 text-sm font-semibold text-ink transition-colors hover:text-accent">
            Ver disponibilidad online
            <Icon name="arrow-right" size={15} />
          </Link>
        </div>

        <div className="mt-8 grid gap-4 sm:grid-cols-2">
          {SALON_BRAND.services.map((service, index) => (
            <article key={service.id} className="editorial-reveal flex flex-col justify-between rounded-3xl border border-line bg-surface p-6 transition-colors hover:border-accent/60">
              <div>
                <div className="flex items-center justify-between gap-3">
                  <span className="text-[11px] font-semibold uppercase tracking-[0.18em] text-accent">
                    0{index + 1} · {service.category}
                  </span>
                  <span className="text-xs font-medium text-muted">{service.duration}</span>
                </div>
                <h3 className="mt-3 font-display text-2xl font-medium text-ink">
                  {service.title}
                </h3>
                <p className="mt-2 text-sm leading-relaxed text-muted">
                  {service.description}
                </p>
              </div>

              <div className="mt-6 flex flex-wrap items-center justify-between gap-3 border-t border-line/80 pt-4 text-xs">
                <span className="font-semibold text-ink">{service.priceNote}</span>
                <div className="flex items-center gap-3">
                  <a href={buildServiceWhatsAppHref(service.title)} target="_blank" rel="noopener noreferrer" aria-label={`Consultar por WhatsApp sobre ${service.title}`} className="inline-flex items-center gap-1.5 rounded-full border border-line bg-canvas px-3 py-1.5 font-semibold text-ink transition-colors hover:border-accent/60 hover:bg-brand-soft/60">
                    <Icon name="phone" size={13} className="text-accent" />
                    WhatsApp
                  </a>
                  <Link to="/reservar" className="inline-flex items-center gap-1 font-semibold text-accent hover:text-ink">
                    Reservar
                    <Icon name="chevron-right" size={14} />
                  </Link>
                </div>
              </div>
            </article>
          ))}
        </div>
      </div>
    </section>
  );
}
