import { forwardRef, type SelectHTMLAttributes } from 'react';
import { Icon } from './Icon';
import { cn } from './cn';

interface SelectProps extends SelectHTMLAttributes<HTMLSelectElement> {
  invalid?: boolean;
}

export const Select = forwardRef<HTMLSelectElement, SelectProps>(function Select({ className, invalid, children, ...props }, ref) {
  return (
    <div className="relative">
      <select
        ref={ref}
        className={cn(
          'h-11 w-full appearance-none rounded-2xl border border-line bg-surface px-4 pr-10 text-sm text-ink',
          'transition-colors focus:border-brand focus:outline-none',
          invalid && 'border-danger focus:border-danger',
          className,
        )}
        aria-invalid={invalid || undefined}
        {...props}
      >
        {children}
      </select>
      <span className="pointer-events-none absolute right-3 top-1/2 -translate-y-1/2 text-muted">
        <Icon name="chevron-down" size={16} />
      </span>
    </div>
  );
});
