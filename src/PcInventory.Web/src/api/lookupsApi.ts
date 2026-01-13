import axiosClient from './axiosClient';
import { Ram, Gpu, Processor, Storage, Psu, MainBoard } from '../types/catalogs';

export const lookupsApi = {
  getRams: async (take = 200): Promise<Ram[]> => {
    const response = await axiosClient.get<Ram[]>(`/lookups/rams?take=${take}`);
    return response.data;
  },

  getGpus: async (take = 200): Promise<Gpu[]> => {
    const response = await axiosClient.get<Gpu[]>(`/lookups/gpus?take=${take}`);
    return response.data;
  },

  getProcessors: async (take = 200): Promise<Processor[]> => {
    const response = await axiosClient.get<Processor[]>(`/lookups/processors?take=${take}`);
    return response.data;
  },

  getStorages: async (take = 200): Promise<Storage[]> => {
    const response = await axiosClient.get<Storage[]>(`/lookups/storages?take=${take}`);
    return response.data;
  },

  getPsus: async (take = 200): Promise<Psu[]> => {
    const response = await axiosClient.get<Psu[]>(`/lookups/psus?take=${take}`);
    return response.data;
  },

  getMainBoards: async (take = 200): Promise<MainBoard[]> => {
    const response = await axiosClient.get<MainBoard[]>(`/lookups/mainboards?take=${take}`);
    return response.data;
  },
};
