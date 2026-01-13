import React, { useState, useEffect, useCallback, ReactNode } from 'react';
import { DataTable, DataTableStateEvent } from 'primereact/datatable';
import { Column, ColumnProps } from 'primereact/column';
import { Button } from 'primereact/button';
import { Dialog } from 'primereact/dialog';
import { useToast } from '../../hooks/useToast';
import { PagedResult } from '../../types/computer';

interface CatalogPageProps<T, TCreate, TUpdate> {
  title: string;
  columns: ColumnProps[];
  api: {
    getAll: (page: number, pageSize: number) => Promise<PagedResult<T>>;
    create: (request: TCreate) => Promise<string>;
    update: (id: string, request: TUpdate) => Promise<void>;
  };
  renderForm: (
    data: Partial<T>,
    setData: React.Dispatch<React.SetStateAction<Partial<T>>>,
    isEdit: boolean
  ) => ReactNode;
  createRequest: (data: Partial<T>) => TCreate;
  updateRequest: (data: Partial<T>) => TUpdate;
  getIdField?: (item: T) => string;
  emptyItem: Partial<T>;
}

export function CatalogPage<T extends { id: string }, TCreate, TUpdate>({
  title,
  columns,
  api,
  renderForm,
  createRequest,
  updateRequest,
  emptyItem,
}: CatalogPageProps<T, TCreate, TUpdate>) {
  const { showSuccess, showError } = useToast();
  const [items, setItems] = useState<T[]>([]);
  const [loading, setLoading] = useState(false);
  const [totalRecords, setTotalRecords] = useState(0);
  const [page, setPage] = useState(1);
  const [rows, setRows] = useState(10);
  const [first, setFirst] = useState(0);

  const [dialogVisible, setDialogVisible] = useState(false);
  const [editingItem, setEditingItem] = useState<T | null>(null);
  const [formData, setFormData] = useState<Partial<T>>(emptyItem);
  const [saving, setSaving] = useState(false);

  const loadItems = useCallback(async () => {
    setLoading(true);
    try {
      const result = await api.getAll(page, rows);
      setItems(result.items);
      setTotalRecords(result.totalCount);
    } catch {
      showError('Error', `Failed to load ${title.toLowerCase()}`);
    } finally {
      setLoading(false);
    }
  }, [api, page, rows, showError, title]);

  useEffect(() => {
    loadItems();
  }, [loadItems]);

  const onPage = (event: DataTableStateEvent) => {
    setFirst(event.first ?? 0);
    setRows(event.rows ?? 10);
    setPage((event.page ?? 0) + 1);
  };

  const openNew = () => {
    setEditingItem(null);
    setFormData(emptyItem);
    setDialogVisible(true);
  };

  const openEdit = (item: T) => {
    setEditingItem(item);
    setFormData({ ...item });
    setDialogVisible(true);
  };

  const hideDialog = () => {
    setDialogVisible(false);
    setEditingItem(null);
    setFormData(emptyItem);
  };

  const saveItem = async () => {
    setSaving(true);
    try {
      if (editingItem) {
        await api.update(editingItem.id, updateRequest(formData));
        showSuccess('Success', `${title.slice(0, -1)} updated successfully`);
      } else {
        await api.create(createRequest(formData));
        showSuccess('Success', `${title.slice(0, -1)} created successfully`);
      }
      hideDialog();
      loadItems();
    } catch {
      showError('Error', `Failed to save ${title.toLowerCase().slice(0, -1)}`);
    } finally {
      setSaving(false);
    }
  };

  const actionBodyTemplate = (rowData: T) => {
    return (
      <Button
        icon="pi pi-pencil"
        rounded
        outlined
        onClick={() => openEdit(rowData)}
      />
    );
  };

  const dialogFooter = (
    <div>
      <Button label="Cancel" icon="pi pi-times" outlined onClick={hideDialog} />
      <Button label="Save" icon="pi pi-check" loading={saving} onClick={saveItem} />
    </div>
  );

  return (
    <div>
      <div className="flex justify-content-between align-items-center mb-4">
        <h1 className="m-0">{title}</h1>
        <Button label={`New ${title.slice(0, -1)}`} icon="pi pi-plus" onClick={openNew} />
      </div>

      <DataTable
        value={items}
        lazy
        paginator
        first={first}
        rows={rows}
        totalRecords={totalRecords}
        onPage={onPage}
        loading={loading}
        rowsPerPageOptions={[10, 25, 50]}
        tableStyle={{ minWidth: '50rem' }}
        stripedRows
      >
        {columns.map((col, index) => (
          <Column key={index} {...col} />
        ))}
        <Column body={actionBodyTemplate} exportable={false} style={{ width: '80px' }} />
      </DataTable>

      <Dialog
        visible={dialogVisible}
        style={{ width: '450px' }}
        header={editingItem ? `Edit ${title.slice(0, -1)}` : `New ${title.slice(0, -1)}`}
        modal
        className="p-fluid"
        footer={dialogFooter}
        onHide={hideDialog}
      >
        {renderForm(formData, setFormData, !!editingItem)}
      </Dialog>
    </div>
  );
}
