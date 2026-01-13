import { useQuery } from '@tanstack/react-query';
import { lookupsApi } from '../api/lookupsApi';
import { QUERY_KEYS } from '../lib/constants';
import { Ram, Gpu, Processor, Storage, Psu, MainBoard } from '../types/catalogs';

// Individual lookup hooks for when you only need one type
export function useRams() {
  return useQuery({
    queryKey: [QUERY_KEYS.RAMS],
    queryFn: () => lookupsApi.getRams(),
    staleTime: 10 * 60 * 1000, // 10 minutes
  });
}

export function useGpus() {
  return useQuery({
    queryKey: [QUERY_KEYS.GPUS],
    queryFn: () => lookupsApi.getGpus(),
    staleTime: 10 * 60 * 1000,
  });
}

export function useProcessors() {
  return useQuery({
    queryKey: [QUERY_KEYS.PROCESSORS],
    queryFn: () => lookupsApi.getProcessors(),
    staleTime: 10 * 60 * 1000,
  });
}

export function useStorages() {
  return useQuery({
    queryKey: [QUERY_KEYS.STORAGES],
    queryFn: () => lookupsApi.getStorages(),
    staleTime: 10 * 60 * 1000,
  });
}

export function usePsus() {
  return useQuery({
    queryKey: [QUERY_KEYS.PSUS],
    queryFn: () => lookupsApi.getPsus(),
    staleTime: 10 * 60 * 1000,
  });
}

export function useMainBoards() {
  return useQuery({
    queryKey: [QUERY_KEYS.MAINBOARDS],
    queryFn: () => lookupsApi.getMainBoards(),
    staleTime: 10 * 60 * 1000,
  });
}

// Combined lookup type
export interface AllLookups {
  rams: Ram[];
  gpus: Gpu[];
  processors: Processor[];
  storages: Storage[];
  psus: Psu[];
  mainBoards: MainBoard[];
}

// Hook to get all lookups at once (for forms that need all)
export function useAllLookups() {
  const ramsQuery = useRams();
  const gpusQuery = useGpus();
  const processorsQuery = useProcessors();
  const storagesQuery = useStorages();
  const psusQuery = usePsus();
  const mainBoardsQuery = useMainBoards();

  const isLoading =
    ramsQuery.isLoading ||
    gpusQuery.isLoading ||
    processorsQuery.isLoading ||
    storagesQuery.isLoading ||
    psusQuery.isLoading ||
    mainBoardsQuery.isLoading;

  const isError =
    ramsQuery.isError ||
    gpusQuery.isError ||
    processorsQuery.isError ||
    storagesQuery.isError ||
    psusQuery.isError ||
    mainBoardsQuery.isError;

  const error =
    ramsQuery.error ||
    gpusQuery.error ||
    processorsQuery.error ||
    storagesQuery.error ||
    psusQuery.error ||
    mainBoardsQuery.error;

  const data: AllLookups = {
    rams: ramsQuery.data ?? [],
    gpus: gpusQuery.data ?? [],
    processors: processorsQuery.data ?? [],
    storages: storagesQuery.data ?? [],
    psus: psusQuery.data ?? [],
    mainBoards: mainBoardsQuery.data ?? [],
  };

  return {
    data,
    isLoading,
    isError,
    error,
    refetch: () => {
      ramsQuery.refetch();
      gpusQuery.refetch();
      processorsQuery.refetch();
      storagesQuery.refetch();
      psusQuery.refetch();
      mainBoardsQuery.refetch();
    },
  };
}
