import type { HTMLAttributes } from 'react';
import { cn } from './cn';

type BadgeTone = 'neutral' | 'brand' | 'success' | 'warning' | 'danger';
export type { BadgeTone };
type BadgeSize = 'sm' | 'md';

interface BadgeProps extends HTMLAttributes<HTMLSpanElement> {
  tone?: BadgeTone;
  size?: BadgeSize;
}

const toneClasses: Record<BadgeTone, string> = {
  neutral: 'border-line bg-canvas text-muted',
  brand: 'border-brand/15 bg-brand-soft/60 text-brand-dark',
  success: 'border-success/15 bg-success-soft text-success',
  warning: 'border-warning/15 bg-warning-soft text-warning',
  danger: 'border-danger/15 bg-danger-soft text-danger',
};

const sizeClasses: Record<BadgeSize, string> = {
  sm: 'px-2 py-0.5 text-[10px]',
  md: 'px-2.5 py-1 text-[11px]',
};

export function Badge({ tone = 'neutral', size = 'md', className, children, ...props }: BadgeProps) {
  return (
    <span
      className={cn('inline-flex items-center gap-1 rounded-full border font-semibold uppercase tracking-[0.08em]', toneClasses[tone], sizeClasses[size], className)}
      {...props}
    >
      {children}
    </span>
  );
}
