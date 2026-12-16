import { cn } from './cn';

interface LogoProps {
  className?: string;
  compact?: boolean;
}

export function Logo({ className, compact = false }: LogoProps) {
  return (
    <span className={cn('inline-flex items-center gap-2.5', className)}>
      <span className="relative flex size-9 shrink-0 items-center justify-center rounded-xl border border-accent/40 bg-brand text-ink shadow-sm shadow-ink/10">
        <svg width="20" height="20" viewBox="0 0 24 24" fill="none" aria-hidden="true" focusable="false">
          <path d="M9.5 5.5v9.2a3.3 3.3 0 0 1-3.3 3.3 2.5 2.5 0 0 1-2.2-1.2" stroke="#f2ece1" strokeWidth="1.45" strokeLinecap="round" />
          <path d="M12.2 18 15.6 6l3.4 12M13.3 14h4.6" stroke="#a6844e" strokeWidth="1.45" strokeLinecap="round" strokeLinejoin="round" />
        </svg>
      </span>
      {!compact && (
        <span className="flex flex-col leading-none">
          <span className="whitespace-nowrap font-display text-base font-medium tracking-[0.05em] text-ink sm:text-xl sm:tracking-[0.06em]">
            JORGE ÁVALOS
          </span>
          <span className="mt-0.5 whitespace-nowrap text-[8.5px] font-semibold uppercase tracking-[0.22em] text-accent sm:text-[9px] sm:tracking-[0.26em]">
            Hair &amp; Beauty
          </span>
        </span>
      )}
    </span>
  );
}
