export type AppointmentStatus = 'scheduled' | 'confirmed' | 'attended' | 'cancelled' | 'no_show';

export interface Appointment {
  id: string;
  branchId: string;
  clientId: string;
  clientName: string;
  clientPhone: string;
  serviceId: string;
  serviceName: string;
  professionalId: string;
  professionalName: string;
  startAt: string;
  endAt: string;
  durationMinutes: number;
  bufferMinutes: number;
  price: number;
  status: AppointmentStatus;
}

export interface AppointmentListParams {
  branchId: string;
  date: string;
  professionalId?: string;
  status?: AppointmentStatus;
}

export interface RescheduleAppointmentRequest {
  startAt: string;
  professionalId?: string;
}

export interface CreateAppointmentRequest {
  branchId: string;
  serviceId: string;
  professionalId: string;
  startAt: string;
  clientId?: string;
  clientName?: string;
  clientPhone?: string;
}

export interface MetricComparison {
  current: number;
  previous: number;
  percentChange: number | null;
}

export interface AppointmentSummary {
  revenue: MetricComparison;
  total: MetricComparison;
  confirmed: MetricComparison;
  attendedClients: MetricComparison;
  cancelled: MetricComparison;
}
