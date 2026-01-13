import React, { useState, useCallback, useMemo } from 'react';
import { DataTableStateEvent } from 'primereact/datatable';
import { Button } from 'primereact/button';
import { ComputersTable } from './components/ComputersTable';
import { ComputerDialog } from './components/ComputerDialog';
import { useComputersGrid, useComputerOperations, useDeleteComputer } from '../../hooks/useComputers';
import { useAllLookups } from '../../hooks/useLookups';
import { useToast } from '../../hooks/useToast';
import { computerSchema, ComputerFormData, getValidationErrors } from '../../lib/validation';
import { PAGINATION, SUCCESS_MESSAGES, ERROR_MESSAGES } from '../../lib/constants';
import { ComputerReadDto } from '../../types/computer';

const initialFormData: ComputerFormData = {
  ramId: '',
  gpuId: '',
  processorId: '',
  storageId: '',
  psuId: '',
  mainBoardId: '',
  weightValue: 0,
  weightUnit: 'kg',
};

export const ComputersPage: React.FC = () => {
  const { showSuccess, showError } = useToast();

  // Table state
  const [lazyState, setLazyState] = useState<{
    first: number;
    rows: number;
    page: number;
    sortField: string;
    sortOrder: 1 | -1 | 0;
  }>({
    first: 0,
    rows: PAGINATION.DEFAULT_PAGE_SIZE,
    page: 1,
    sortField: 'createdAt',
    sortOrder: -1,
  });

  // Dialog state
  const [dialogVisible, setDialogVisible] = useState(false);
  const [editingComputer, setEditingComputer] = useState<ComputerReadDto | null>(null);
  const [formData, setFormData] = useState<ComputerFormData>(initialFormData);

  // Data hooks
  const { data: computersData, isLoading: isLoadingComputers } = useComputersGrid({
    page: lazyState.page,
    pageSize: lazyState.rows,
    sortField: lazyState.sortField,
    sortDirection: lazyState.sortOrder === 1 ? 'asc' : 'desc',
  });

  const { data: lookups, isLoading: isLookupsLoading, isError: isLookupsError } = useAllLookups();
  const { saveComputer, isLoading: isSaving } = useComputerOperations();
  const deleteMutation = useDeleteComputer();

  // Memoized values
  const computers = useMemo(() => computersData?.items ?? [], [computersData]);
  const totalRecords = useMemo(() => computersData?.totalCount ?? 0, [computersData]);

  // Handlers
  const handlePage = useCallback((event: DataTableStateEvent) => {
    setLazyState((prev) => ({
      ...prev,
      first: event.first ?? 0,
      rows: event.rows ?? PAGINATION.DEFAULT_PAGE_SIZE,
      page: (event.page ?? 0) + 1,
    }));
  }, []);

  const handleSort = useCallback((event: DataTableStateEvent) => {
    setLazyState((prev) => ({
      ...prev,
      sortField: event.sortField as string,
      sortOrder: event.sortOrder as 1 | -1 | 0,
    }));
  }, []);

  const resetForm = useCallback(() => {
    setFormData(initialFormData);
  }, []);

  const openNew = useCallback(() => {
    setEditingComputer(null);
    resetForm();
    setDialogVisible(true);
  }, [resetForm]);

  const openEdit = useCallback((computer: ComputerReadDto) => {
    setEditingComputer(computer);
    // Populate form with existing computer data
    setFormData({
      ramId: computer.ramId,
      gpuId: computer.gpuId,
      processorId: computer.processorId,
      storageId: computer.storageId,
      psuId: computer.psuId,
      mainBoardId: computer.mainBoardId,
      weightValue: computer.weightValue,
      weightUnit: computer.weightUnit,
    });
    setDialogVisible(true);
  }, []);

  const hideDialog = useCallback(() => {
    setDialogVisible(false);
    setEditingComputer(null);
    resetForm();
  }, [resetForm]);

  const handleFormChange = useCallback((field: keyof ComputerFormData, value: string | number) => {
    setFormData((prev) => ({ ...prev, [field]: value }));
  }, []);

  const handleSave = useCallback(async () => {
    // Validate form
    const validation = computerSchema.safeParse(formData);
    if (!validation.success) {
      const errors = getValidationErrors(validation.error);
      showError('Validation Error', errors[0]);
      return;
    }

    try {
      await saveComputer(formData, editingComputer);
      showSuccess(
        'Success',
        editingComputer ? SUCCESS_MESSAGES.COMPUTER_UPDATED : SUCCESS_MESSAGES.COMPUTER_CREATED
      );
      hideDialog();
    } catch (error: unknown) {
      const apiError = error as { response?: { data?: { error?: string } } };
      const message = apiError.response?.data?.error || ERROR_MESSAGES.SAVE_FAILED;
      showError('Error', message);
    }
  }, [formData, editingComputer, saveComputer, hideDialog, showSuccess, showError]);

  const handleDelete = useCallback(async (computer: ComputerReadDto) => {
    try {
      await deleteMutation.mutateAsync(computer.id);
      showSuccess('Success', 'Computer deleted successfully');
    } catch (error: unknown) {
      const apiError = error as { response?: { data?: { error?: string } } };
      const message = apiError.response?.data?.error || 'Failed to delete computer';
      showError('Error', message);
    }
  }, [deleteMutation, showSuccess, showError]);

  // Show error if lookups failed to load
  if (isLookupsError) {
    showError('Error', ERROR_MESSAGES.LOAD_FAILED);
  }

  return (
    <div className="fade-in">
      <div className="flex justify-content-between align-items-center mb-4">
        <h1 className="m-0">Computers</h1>
        <Button label="New Computer" icon="pi pi-plus" onClick={openNew} />
      </div>

      <ComputersTable
        computers={computers}
        loading={isLoadingComputers}
        totalRecords={totalRecords}
        lazyState={lazyState}
        onPage={handlePage}
        onSort={handleSort}
        onEdit={openEdit}
        onDelete={handleDelete}
      />

      <ComputerDialog
        visible={dialogVisible}
        editingComputer={editingComputer}
        formData={formData}
        onFormChange={handleFormChange}
        onSave={handleSave}
        onHide={hideDialog}
        lookups={lookups}
        isSaving={isSaving}
        isLookupsLoading={isLookupsLoading}
      />
    </div>
  );
};
