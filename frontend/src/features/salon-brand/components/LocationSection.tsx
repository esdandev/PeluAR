import { Link } from '@tanstack/react-router';
import { Icon, buttonClassName } from '../../../components/ui';
import { SALON_BRAND } from '../brand-config';

export function LocationSection() {
  return (
    <section aria-labelledby="location-heading" className="border-t border-line bg-brand text-white">
      <div className="mx-auto flex w-full max-w-6xl flex-col gap-8 px-5 py-14 sm:px-8 lg:flex-row lg:items-center lg:justify-between lg:py-16">
        <div className="max-w-xl">
          <p className="text-[11px] font-semibold uppercase tracking-[0.22em] text-accent">
            Visitanos en Tucumán
          </p>
          <h2 id="location-heading" className="mt-2 font-display text-3xl font-normal text-white sm:text-4xl">
            {SALON_BRAND.address} · {SALON_BRAND.city}
          </h2>
          <p className="mt-2 text-sm text-white/75">
            {SALON_BRAND.addressDetail}
          </p>
          <p className="mt-3 text-sm font-medium text-brand-soft">
            {SALON_BRAND.hours} · {SALON_BRAND.closedDay}
          </p>
        </div>

        <div className="flex flex-col gap-3 sm:flex-row sm:flex-wrap">
          <Link to="/reservar" className={buttonClassName('secondary', 'md', 'min-h-12 border-white bg-white text-ink hover:bg-brand-soft')}>
            Reservar turno online
            <Icon name="arrow-right" size={16} />
          </Link>
          <a href={SALON_BRAND.whatsappHref} target="_blank" rel="noopener noreferrer" className={buttonClassName('ghost', 'md', 'min-h-12 border border-white/25 text-white hover:bg-white/10 hover:text-white')}>
            <Icon name="phone" size={16} />
            Consultar por WhatsApp
          </a>
          <a href={SALON_BRAND.mapsHref} target="_blank" rel="noopener noreferrer" className={buttonClassName('ghost', 'md', 'min-h-12 border border-white/25 text-white hover:bg-white/10 hover:text-white')}>
            <Icon name="map-pin" size={16} />
            Abrir mapa
          </a>
        </div>
      </div>
    </section>
  );
}
