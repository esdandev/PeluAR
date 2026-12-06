export interface AvailabilityParams {
  branchId: string;
  serviceId: string;
  professionalId: string;
  date: string;
}

export interface Availability {
  branchId: string;
  serviceId: string;
  professionalId: string;
  date: string;
  durationMinutes: number;
  bufferMinutes: number;
  startTimes: string[];
}
