export interface Service {
  id: string;
  branchId: string;
  name: string;
  durationMinutes: number;
  bufferMinutes: number;
  price: number;
  isActive: boolean;
}

export interface CreateServiceRequest {
  branchId: string;
  name: string;
  durationMinutes: number;
  bufferMinutes: number;
  price: number;
}

export interface UpdateServiceRequest {
  name: string;
  durationMinutes: number;
  bufferMinutes: number;
  price: number;
  isActive: boolean;
}
