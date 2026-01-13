import React from 'react';
import { InputNumber } from 'primereact/inputnumber';
import { Dropdown } from 'primereact/dropdown';
import { CatalogPage } from '../../components/common/CatalogPage';
import { storagesApi } from '../../api/catalogsApi';
import { Storage, CreateStorageRequest, UpdateStorageRequest } from '../../types/catalogs';

const typeOptions = [
  { label: 'SSD', value: 'SSD' },
  { label: 'HDD', value: 'HDD' },
  { label: 'NVMe', value: 'NVMe' },
];

const unitOptions = [
  { label: 'GB', value: 'GB' },
  { label: 'TB', value: 'TB' },
];

export const StoragesPage: React.FC = () => {
  return (
    <CatalogPage<Storage, CreateStorageRequest, UpdateStorageRequest>
      title="Storages"
      api={storagesApi}
      columns={[
        { field: 'type', header: 'Type', sortable: true },
        { field: 'capacityValue', header: 'Capacity', sortable: true },
        { field: 'capacityUnit', header: 'Unit', sortable: true },
      ]}
      emptyItem={{ type: 'SSD', capacityValue: 0, capacityUnit: 'GB' }}
      createRequest={(data) => ({
        type: data.type ?? 'SSD',
        capacityValue: data.capacityValue ?? 0,
        capacityUnit: data.capacityUnit ?? 'GB',
      })}
      updateRequest={(data) => ({
        type: data.type ?? 'SSD',
        capacityValue: data.capacityValue ?? 0,
        capacityUnit: data.capacityUnit ?? 'GB',
      })}
      renderForm={(data, setData) => (
        <div className="flex flex-column gap-3">
          <div className="field">
            <label htmlFor="type">Type *</label>
            <Dropdown
              id="type"
              value={data.type}
              onChange={(e) => setData({ ...data, type: e.value })}
              options={typeOptions}
              className="w-full"
            />
          </div>
          <div className="field">
            <label htmlFor="capacityValue">Capacity *</label>
            <InputNumber
              id="capacityValue"
              value={data.capacityValue}
              onValueChange={(e) => setData({ ...data, capacityValue: e.value ?? 0 })}
              className="w-full"
            />
          </div>
          <div className="field">
            <label htmlFor="capacityUnit">Unit *</label>
            <Dropdown
              id="capacityUnit"
              value={data.capacityUnit}
              onChange={(e) => setData({ ...data, capacityUnit: e.value })}
              options={unitOptions}
              className="w-full"
            />
          </div>
        </div>
      )}
    />
  );
};
