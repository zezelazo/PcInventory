import React, { memo } from 'react';
import { Dialog } from 'primereact/dialog';
import { Button } from 'primereact/button';
import { ComputerForm } from './ComputerForm';
import { AllLookups } from '../../../hooks/useLookups';
import { ComputerFormData } from '../../../lib/validation';
import { ComputerReadDto } from '../../../types/computer';

interface ComputerDialogProps {
  visible: boolean;
  editingComputer: ComputerReadDto | null;
  formData: ComputerFormData;
  onFormChange: (field: keyof ComputerFormData, value: string | number) => void;
  onSave: () => void;
  onHide: () => void;
  lookups: AllLookups;
  isSaving: boolean;
  isLookupsLoading: boolean;
}

export const ComputerDialog: React.FC<ComputerDialogProps> = memo(
  ({
    visible,
    editingComputer,
    formData,
    onFormChange,
    onSave,
    onHide,
    lookups,
    isSaving,
    isLookupsLoading,
  }) => {
    const dialogFooter = (
      <div>
        <Button
          label="Cancel"
          icon="pi pi-times"
          outlined
          onClick={onHide}
          disabled={isSaving}
        />
        <Button
          label="Save"
          icon="pi pi-check"
          loading={isSaving}
          onClick={onSave}
          disabled={isLookupsLoading}
        />
      </div>
    );

    return (
      <Dialog
        visible={visible}
        style={{ width: '600px' }}
        header={editingComputer ? 'Edit Computer' : 'New Computer'}
        modal
        className="p-fluid"
        footer={dialogFooter}
        onHide={onHide}
      >
        {isLookupsLoading ? (
          <div className="flex justify-content-center align-items-center py-5">
            <i className="pi pi-spin pi-spinner text-4xl"></i>
          </div>
        ) : (
          <ComputerForm
            formData={formData}
            onChange={onFormChange}
            lookups={lookups}
            disabled={isSaving}
          />
        )}
      </Dialog>
    );
  }
);

ComputerDialog.displayName = 'ComputerDialog';
