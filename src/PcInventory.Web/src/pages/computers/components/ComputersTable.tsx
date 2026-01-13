import React, { memo, useRef } from 'react';
import { DataTable, DataTableStateEvent } from 'primereact/datatable';
import { Column } from 'primereact/column';
import { Button } from 'primereact/button';
import { ConfirmPopup, confirmPopup } from 'primereact/confirmpopup';
import { ComputerReadDto } from '../../../types/computer';
import { PAGINATION } from '../../../lib/constants';

interface LazyState {
  first: number;
  rows: number;
  page: number;
  sortField: string;
  sortOrder: 1 | -1 | 0;
}

interface ComputersTableProps {
  computers: ComputerReadDto[];
  loading: boolean;
  totalRecords: number;
  lazyState: LazyState;
  onPage: (event: DataTableStateEvent) => void;
  onSort: (event: DataTableStateEvent) => void;
  onEdit: (computer: ComputerReadDto) => void;
  onDelete: (computer: ComputerReadDto) => void;
}

export const ComputersTable: React.FC<ComputersTableProps> = memo(
  ({ computers, loading, totalRecords, lazyState, onPage, onSort, onEdit, onDelete }) => {
    const confirmDelete = (event: React.MouseEvent, rowData: ComputerReadDto) => {
      confirmPopup({
        target: event.currentTarget as HTMLElement,
        message: 'Are you sure you want to delete this computer?',
        icon: 'pi pi-exclamation-triangle',
        acceptClassName: 'p-button-danger',
        accept: () => onDelete(rowData),
        reject: () => {},
      });
    };

    const actionBodyTemplate = (rowData: ComputerReadDto) => {
      return (
        <div className="action-buttons">
          <Button
            icon="pi pi-pencil"
            rounded
            outlined
            severity="info"
            onClick={() => onEdit(rowData)}
            tooltip="Edit"
            tooltipOptions={{ position: 'top' }}
            className="p-button-icon-only"
          />
          <Button
            icon="pi pi-trash"
            rounded
            outlined
            severity="danger"
            onClick={(e) => confirmDelete(e, rowData)}
            tooltip="Delete"
            tooltipOptions={{ position: 'top' }}
            className="p-button-icon-only"
          />
        </div>
      );
    };

    return (
      <>
        <ConfirmPopup />
        <DataTable
          value={computers}
          lazy
          paginator
          first={lazyState.first}
          rows={lazyState.rows}
          totalRecords={totalRecords}
          onPage={onPage}
          onSort={onSort}
          sortField={lazyState.sortField}
          sortOrder={lazyState.sortOrder}
          loading={loading}
          rowsPerPageOptions={PAGINATION.PAGE_SIZE_OPTIONS}
          tableStyle={{ minWidth: '75rem' }}
          paginatorTemplate="FirstPageLink PrevPageLink PageLinks NextPageLink LastPageLink RowsPerPageDropdown"
        >
          <Column field="processorDescription" header="Processor" sortable />
          <Column field="gpuDescription" header="GPU" sortable />
          <Column field="ramDescription" header="RAM" sortable />
          <Column field="storageDescription" header="Storage" sortable />
          <Column field="mainBoardDescription" header="MainBoard" sortable />
          <Column field="psuDescription" header="PSU" sortable />
          <Column field="weightDescription" header="Weight" sortable />
          <Column field="createdBy" header="Created By" sortable />
          <Column body={actionBodyTemplate} exportable={false} style={{ width: '100px' }} header="Actions" />
        </DataTable>
      </>
    );
  }
);

ComputersTable.displayName = 'ComputersTable';
