import { forwardRef, type TextareaHTMLAttributes } from 'react';
import { cn } from './cn';

interface TextareaProps extends TextareaHTMLAttributes<HTMLTextAreaElement> {
  invalid?: boolean;
}

export const Textarea = forwardRef<HTMLTextAreaElement, TextareaProps>(function Textarea({ className, invalid, ...props }, ref) {
  return (
    <textarea
      ref={ref}
      className={cn(
        'min-h-28 w-full resize-y rounded-2xl border border-line bg-surface px-4 py-3 text-sm text-ink placeholder:text-muted/70',
        'transition-colors focus:border-brand focus:outline-none',
        invalid && 'border-danger focus:border-danger',
        className,
      )}
      aria-invalid={invalid || undefined}
      {...props}
    />
  );
});
