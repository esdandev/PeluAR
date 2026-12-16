import { SALON_BRAND } from '../brand-config';

const STEPS = [
  {
    number: '01',
    title: 'Elegí tu experiencia',
    description: 'Seleccioná el servicio y el profesional del equipo acorde a tu cabello.',
  },
  {
    number: '02',
    title: 'Consultá horarios reales',
    description: 'Visualizá únicamente los turnos disponibles sin esperas ni mensajes.',
  },
  {
    number: '03',
    title: 'Confirmá con tu teléfono',
    description: 'Recibí tu código para consultar, reprogramar o cancelar hasta 24 h antes.',
  },
] as const;

export function SalonExperience() {
  return (
    <section aria-labelledby="experience-heading" className="border-t border-line">
      <div className="mx-auto grid w-full max-w-6xl gap-10 px-5 py-14 sm:px-8 lg:grid-cols-[0.95fr_1.05fr] lg:items-center lg:py-20">
        <div className="editorial-reveal">
          <p className="text-[11px] font-semibold uppercase tracking-[0.22em] text-accent">
            Método &amp; Cuidado
          </p>
          <h2 id="experience-heading" className="mt-2 font-display text-3xl font-normal leading-tight text-ink sm:text-4xl">
            Diagnóstico capilar antes de cada transformación.
          </h2>
          <p className="mt-4 text-sm leading-relaxed text-muted sm:text-base">
            Como salón oficial de L&apos;Oréal Professionnel, trabajamos exclusivamente con fórmulas profesionales adaptadas a la fibra, el tono y la historia de tu cabello.
          </p>

          <div className="mt-6 flex flex-wrap gap-2">
            {SALON_BRAND.lorealLines.map((line) => (
              <span key={line} className="rounded-full border border-line bg-surface px-3.5 py-1.5 text-xs font-medium text-ink">
                {line}
              </span>
            ))}
          </div>
        </div>

        <ol className="editorial-reveal space-y-3">
          {STEPS.map((step) => (
            <li key={step.number} className="flex gap-4 rounded-3xl border border-line bg-surface p-5">
              <span className="font-display text-2xl italic text-accent">{step.number}</span>
              <div>
                <h3 className="text-sm font-semibold text-ink">{step.title}</h3>
                <p className="mt-1 text-sm leading-relaxed text-muted">{step.description}</p>
              </div>
            </li>
          ))}
        </ol>
      </div>
    </section>
  );
}
