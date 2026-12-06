import type { HTMLAttributes, ReactNode } from 'react';
import { cn } from './cn';

interface CardProps extends HTMLAttributes<HTMLDivElement> {
  children: ReactNode;
}

export function Card({ className, children, ...props }: CardProps) {
  return (
    <div className={cn('rounded-3xl border border-line bg-surface p-5 shadow-[0_18px_50px_-38px_rgb(35_28_24_/_0.55)]', className)} {...props}>
      {children}
    </div>
  );
}

export function CardLabel({ children }: { children: ReactNode }) {
  return <p className="text-[11px] font-semibold uppercase tracking-[0.16em] text-muted">{children}</p>;
}
