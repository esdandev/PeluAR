import type { Appointment } from '../appointments';

export interface ClientSummary {
  id: string;
  fullName: string;
  phone: string;
}

export interface ClientDetail extends ClientSummary {
  notes: string | null;
  history: Appointment[];
}

export interface UpdateClientRequest {
  fullName: string;
  phone: string;
  notes: string | null;
}
