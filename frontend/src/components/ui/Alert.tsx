import type { ReactNode } from 'react';
import { Icon, type IconName } from './Icon';
import { cn } from './cn';

type AlertTone = 'info' | 'success' | 'warning' | 'error';

interface AlertProps {
  tone?: AlertTone;
  title?: string;
  children: ReactNode;
  onDismiss?: () => void;
}

const toneClasses: Record<AlertTone, string> = {
  info: 'border-line bg-canvas text-ink',
  success: 'border-success/20 bg-success-soft text-success',
  warning: 'border-warning/20 bg-warning-soft text-warning',
  error: 'border-danger/20 bg-danger-soft text-danger',
};

const toneIcons: Record<AlertTone, IconName> = {
  info: 'sparkles',
  success: 'check',
  warning: 'alert',
  error: 'alert',
};

export function Alert({ tone = 'info', title, children, onDismiss }: AlertProps) {
  return (
    <div className={cn('flex items-start gap-3 rounded-2xl border px-4 py-3 text-sm', toneClasses[tone])} role={tone === 'error' ? 'alert' : 'status'}>
      <Icon name={toneIcons[tone]} size={18} className="mt-0.5 shrink-0" />
      <div className="flex-1 space-y-0.5">
        {title && <p className="font-semibold">{title}</p>}
        <div className="leading-relaxed">{children}</div>
      </div>
      {onDismiss && (
        <button type="button" onClick={onDismiss} className="rounded-full p-1 opacity-70 transition-opacity hover:opacity-100" aria-label="Cerrar aviso">
          <Icon name="close" size={16} />
        </button>
      )}
    </div>
  );
}
