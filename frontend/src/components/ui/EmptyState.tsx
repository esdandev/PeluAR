import type { ReactNode } from 'react';
import { Icon, type IconName } from './Icon';

interface EmptyStateProps {
  icon?: IconName;
  title: string;
  description?: string;
  action?: ReactNode;
}

export function EmptyState({ icon = 'sparkles', title, description, action }: EmptyStateProps) {
  return (
    <div className="flex flex-col items-center justify-center gap-3 rounded-3xl border border-dashed border-line bg-surface/60 px-6 py-12 text-center">
      <span className="flex size-12 items-center justify-center rounded-2xl bg-brand-soft/60 text-brand-dark">
        <Icon name={icon} size={22} />
      </span>
      <div className="space-y-1">
        <p className="font-display text-xl text-ink">{title}</p>
        {description && <p className="max-w-sm text-sm leading-relaxed text-muted">{description}</p>}
      </div>
      {action}
    </div>
  );
}
