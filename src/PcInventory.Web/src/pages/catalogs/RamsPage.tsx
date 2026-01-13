import React from 'react';
import { InputNumber } from 'primereact/inputnumber';
import { Dropdown } from 'primereact/dropdown';
import { CatalogPage } from '../../components/common/CatalogPage';
import { ramsApi } from '../../api/catalogsApi';
import { Ram, CreateRamRequest, UpdateRamRequest } from '../../types/catalogs';

const unitOptions = [
  { label: 'GB', value: 'GB' },
  { label: 'MB', value: 'MB' },
];

export const RamsPage: React.FC = () => {
  return (
    <CatalogPage<Ram, CreateRamRequest, UpdateRamRequest>
      title="RAMs"
      api={ramsApi}
      columns={[
        { field: 'capacity', header: 'Capacity', sortable: true },
        { field: 'unit', header: 'Unit', sortable: true },
      ]}
      emptyItem={{ capacity: 0, unit: 'GB' }}
      createRequest={(data) => ({
        capacity: data.capacity ?? 0,
        unit: data.unit ?? 'GB',
      })}
      updateRequest={(data) => ({
        capacity: data.capacity ?? 0,
        unit: data.unit ?? 'GB',
      })}
      renderForm={(data, setData) => (
        <div className="flex flex-column gap-3">
          <div className="field">
            <label htmlFor="capacity">Capacity *</label>
            <InputNumber
              id="capacity"
              value={data.capacity}
              onValueChange={(e) => setData({ ...data, capacity: e.value ?? 0 })}
              className="w-full"
            />
          </div>
          <div className="field">
            <label htmlFor="unit">Unit *</label>
            <Dropdown
              id="unit"
              value={data.unit}
              onChange={(e) => setData({ ...data, unit: e.value })}
              options={unitOptions}
              className="w-full"
            />
          </div>
        </div>
      )}
    />
  );
};
