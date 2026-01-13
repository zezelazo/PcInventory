import { useQuery, useMutation, useQueryClient } from '@tanstack/react-query';
import { computersApi } from '../api/computersApi';
import { QUERY_KEYS } from '../lib/constants';
import { GridParams, CreateComputerRequest, UpdateComputerRequest, ComputerReadDto } from '../types/computer';

// Hook for fetching computers grid
export function useComputersGrid(params: GridParams) {
  return useQuery({
    queryKey: [QUERY_KEYS.COMPUTERS, 'grid', params],
    queryFn: () => computersApi.getGrid(params),
    placeholderData: (previousData) => previousData, // Keep previous data while fetching
  });
}

// Hook for fetching a single computer
export function useComputer(id: string | null) {
  return useQuery({
    queryKey: [QUERY_KEYS.COMPUTERS, id],
    queryFn: () => computersApi.getById(id!),
    enabled: !!id, // Only fetch if id is provided
  });
}

// Hook for creating a computer
export function useCreateComputer() {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: (request: CreateComputerRequest) => computersApi.create(request),
    onSuccess: () => {
      // Invalidate computers grid to refetch
      queryClient.invalidateQueries({ queryKey: [QUERY_KEYS.COMPUTERS] });
    },
  });
}

// Hook for updating a computer
export function useUpdateComputer() {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: ({ id, request }: { id: string; request: UpdateComputerRequest }) =>
      computersApi.update(id, request),
    onSuccess: () => {
      // Invalidate computers grid to refetch
      queryClient.invalidateQueries({ queryKey: [QUERY_KEYS.COMPUTERS] });
    },
  });
}

// Hook for deleting a computer
export function useDeleteComputer() {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: (id: string) => computersApi.delete(id),
    onSuccess: () => {
      // Invalidate computers grid to refetch
      queryClient.invalidateQueries({ queryKey: [QUERY_KEYS.COMPUTERS] });
    },
  });
}

// Combined hook for computer form operations
export function useComputerOperations() {
  const createMutation = useCreateComputer();
  const updateMutation = useUpdateComputer();

  const saveComputer = async (
    request: CreateComputerRequest | UpdateComputerRequest,
    editingComputer: ComputerReadDto | null
  ) => {
    if (editingComputer) {
      await updateMutation.mutateAsync({ id: editingComputer.id, request });
    } else {
      await createMutation.mutateAsync(request as CreateComputerRequest);
    }
  };

  return {
    saveComputer,
    isLoading: createMutation.isPending || updateMutation.isPending,
    error: createMutation.error || updateMutation.error,
    reset: () => {
      createMutation.reset();
      updateMutation.reset();
    },
  };
}
