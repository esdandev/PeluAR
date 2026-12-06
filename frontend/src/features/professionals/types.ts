export interface Professional {
  id: string;
  branchId: string;
  fullName: string;
  isActive: boolean;
  serviceIds: string[];
}

export interface CreateProfessionalRequest {
  branchId: string;
  fullName: string;
  serviceIds: string[];
}

export interface UpdateProfessionalRequest {
  fullName: string;
  isActive: boolean;
  serviceIds: string[];
}
