import React, { memo } from 'react';
import { DataTable, DataTableStateEvent } from 'primereact/datatable';
import { Column } from 'primereact/column';
import { Button } from 'primereact/button';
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
}

export const ComputersTable: React.FC<ComputersTableProps> = memo(
  ({ computers, loading, totalRecords, lazyState, onPage, onSort, onEdit }) => {
    const actionBodyTemplate = (rowData: ComputerReadDto) => {
      return (
        <Button
          icon="pi pi-pencil"
          rounded
          outlined
          className="mr-2"
          onClick={() => onEdit(rowData)}
        />
      );
    };

    return (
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
        stripedRows
      >
        <Column field="processorDescription" header="Processor" sortable />
        <Column field="gpuDescription" header="GPU" sortable />
        <Column field="ramDescription" header="RAM" sortable />
        <Column field="storageDescription" header="Storage" sortable />
        <Column field="mainBoardDescription" header="MainBoard" sortable />
        <Column field="psuDescription" header="PSU" sortable />
        <Column field="weightDescription" header="Weight" sortable />
        <Column field="createdBy" header="Created By" sortable />
        <Column body={actionBodyTemplate} exportable={false} style={{ width: '80px' }} />
      </DataTable>
    );
  }
);

ComputersTable.displayName = 'ComputersTable';
