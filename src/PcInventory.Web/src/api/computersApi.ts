import axiosClient from './axiosClient';
import { 
  ComputerReadDto, 
  CreateComputerRequest, 
  UpdateComputerRequest,
  PagedResult,
  GridParams 
} from '../types/computer';

export const computersApi = {
  getGrid: async (params: GridParams): Promise<PagedResult<ComputerReadDto>> => {
    const queryParams = new URLSearchParams();
    queryParams.append('page', params.page.toString());
    queryParams.append('pageSize', params.pageSize.toString());
    if (params.sortField) queryParams.append('sortField', params.sortField);
    if (params.sortDirection) queryParams.append('sortDirection', params.sortDirection);
    if (params.filters) queryParams.append('filters', JSON.stringify(params.filters));
    
    const response = await axiosClient.get<PagedResult<ComputerReadDto>>(`/computers/grid?${queryParams}`);
    return response.data;
  },

  getById: async (id: string): Promise<ComputerReadDto> => {
    const response = await axiosClient.get<ComputerReadDto>(`/computers/${id}`);
    return response.data;
  },

  create: async (request: CreateComputerRequest): Promise<string> => {
    const response = await axiosClient.post<string>('/computers', request);
    return response.data;
  },

  update: async (id: string, request: UpdateComputerRequest): Promise<void> => {
    await axiosClient.put(`/computers/${id}`, request);
  },

  delete: async (id: string): Promise<void> => {
    await axiosClient.delete(`/computers/${id}`);
  },
};
