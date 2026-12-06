import type { Appointment } from '../appointments';
import type { Availability } from '../availability';
import type { Branch } from '../branches';
import type { Professional } from '../professionals';
import type { Service } from '../services';

export interface PublicCatalog {
  branches: Branch[];
  services: Service[];
  professionals: Professional[];
}

export interface CreatePublicBookingRequest {
  branchId: string;
  serviceId: string;
  professionalId: string;
  startAt: string;
  clientName: string;
  clientPhone: string;
}

export type PublicAppointment = Appointment;
export type PublicAvailability = Availability;
