import type { BadgeTone } from '../../components/ui';
import type { AppointmentStatus } from './types';

interface StatusMeta {
  label: string;
  tone: BadgeTone;
}

export const statusMeta: Record<AppointmentStatus, StatusMeta> = {
  scheduled: { label: 'Programado', tone: 'neutral' },
  confirmed: { label: 'Confirmado', tone: 'brand' },
  attended: { label: 'Atendido', tone: 'success' },
  cancelled: { label: 'Cancelado', tone: 'danger' },
  no_show: { label: 'No-show', tone: 'warning' },
};
