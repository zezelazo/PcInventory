import axiosClient from './axiosClient';
import { PagedResult } from '../types/computer';
import {
  Ram, CreateRamRequest, UpdateRamRequest,
  Gpu, CreateGpuRequest, UpdateGpuRequest,
  Processor, CreateProcessorRequest, UpdateProcessorRequest,
  Storage, CreateStorageRequest, UpdateStorageRequest,
  Psu, CreatePsuRequest, UpdatePsuRequest,
  MainBoard, CreateMainBoardRequest, UpdateMainBoardRequest,
} from '../types/catalogs';

// Generic CRUD factory
function createCatalogApi<T, TCreate, TUpdate>(endpoint: string) {
  return {
    getAll: async (page = 1, pageSize = 50): Promise<PagedResult<T>> => {
      const response = await axiosClient.get<PagedResult<T>>(`/${endpoint}?page=${page}&pageSize=${pageSize}`);
      return response.data;
    },

    getById: async (id: string): Promise<T> => {
      const response = await axiosClient.get<T>(`/${endpoint}/${id}`);
      return response.data;
    },

    create: async (request: TCreate): Promise<string> => {
      const response = await axiosClient.post<string>(`/${endpoint}`, request);
      return response.data;
    },

    update: async (id: string, request: TUpdate): Promise<void> => {
      await axiosClient.put(`/${endpoint}/${id}`, request);
    },

    delete: async (id: string): Promise<void> => {
      await axiosClient.delete(`/${endpoint}/${id}`);
    },
  };
}

export const ramsApi = createCatalogApi<Ram, CreateRamRequest, UpdateRamRequest>('rams');
export const gpusApi = createCatalogApi<Gpu, CreateGpuRequest, UpdateGpuRequest>('gpus');
export const processorsApi = createCatalogApi<Processor, CreateProcessorRequest, UpdateProcessorRequest>('processors');
export const storagesApi = createCatalogApi<Storage, CreateStorageRequest, UpdateStorageRequest>('storages');
export const psusApi = createCatalogApi<Psu, CreatePsuRequest, UpdatePsuRequest>('psus');
export const mainBoardsApi = createCatalogApi<MainBoard, CreateMainBoardRequest, UpdateMainBoardRequest>('mainboards');
