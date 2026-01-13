export interface ComputerReadDto {
  id: string;
  createdByUserId: string;
  createdAt: string;
  createdBy: string;
  // Component IDs for editing
  ramId: string;
  storageId: string;
  processorId: string;
  gpuId: string;
  mainBoardId: string;
  psuId: string;
  weightValue: number;
  weightUnit: string;
  // Descriptions for display
  ramDescription: string;
  storageDescription: string;
  processorDescription: string;
  gpuDescription: string;
  mainBoardPorts: string;
  mainBoardDescription: string;
  psuDescription: string;
  weightDescription: string;
}

export interface CreateComputerRequest {
  ramId: string;
  storageId: string;
  mainBoardId: string;
  gpuId: string;
  psuId: string;
  processorId: string;
  weightValue: number;
  weightUnit: string;
}

export interface UpdateComputerRequest {
  ramId: string;
  storageId: string;
  mainBoardId: string;
  gpuId: string;
  psuId: string;
  processorId: string;
  weightValue: number;
  weightUnit: string;
}

export interface PagedResult<T> {
  items: T[];
  totalCount: number;
  page: number;
  pageSize: number;
  totalPages: number;
}

export interface GridFilter {
  field: string;
  value: string;
  matchMode: string;
}

export interface GridParams {
  page: number;
  pageSize: number;
  sortField?: string;
  sortDirection?: string;
  filters?: GridFilter[];
}
