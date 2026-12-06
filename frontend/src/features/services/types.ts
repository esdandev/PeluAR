export interface Service {
  id: string;
  branchId: string;
  name: string;
  durationMinutes: number;
  bufferMinutes: number;
  price: number;
  isActive: boolean;
}
