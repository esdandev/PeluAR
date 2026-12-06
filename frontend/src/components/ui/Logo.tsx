import { cn } from './cn';

interface LogoProps {
  className?: string;
  compact?: boolean;
}

export function Logo({ className, compact = false }: LogoProps) {
  return (
    <span className={cn('inline-flex items-center gap-2.5', className)}>
      <span className="relative flex size-9 items-center justify-center rounded-2xl bg-brand text-lg font-semibold text-white shadow-sm shadow-brand/25">
        <span className="font-display italic leading-none">P</span>
        <span className="absolute -right-0.5 -top-0.5 size-2.5 rounded-full border-2 border-brand bg-brand-soft" />
      </span>
      {!compact && (
        <span className="font-display text-xl tracking-tight text-ink">
          Pelu<span className="text-brand">AR</span>
        </span>
      )}
    </span>
  );
}
