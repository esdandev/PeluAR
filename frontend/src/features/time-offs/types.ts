export interface TimeOff {
  id: string;
  branchId: string;
  professionalId: string | null;
  startAt: string;
  endAt: string;
  reason: string | null;
}

export interface TimeOffListParams {
  branchId?: string;
  professionalId?: string;
  from?: string;
  to?: string;
}

export interface CreateTimeOffRequest {
  branchId: string;
  professionalId: string | null;
  startAt: string;
  endAt: string;
  reason: string | null;
}
