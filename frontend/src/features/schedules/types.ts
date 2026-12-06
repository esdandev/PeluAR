export interface Schedule {
  id: string;
  branchId: string;
  professionalId: string | null;
  dayOfWeek: string;
  startTime: string;
  endTime: string;
}

export interface ScheduleListParams {
  branchId?: string;
  professionalId?: string;
}

export interface CreateScheduleRequest {
  branchId: string;
  professionalId: string | null;
  dayOfWeek: string;
  startTime: string;
  endTime: string;
}
