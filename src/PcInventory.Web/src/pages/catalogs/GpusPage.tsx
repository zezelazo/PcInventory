import React from 'react';
import { InputText } from 'primereact/inputtext';
import { InputNumber } from 'primereact/inputnumber';
import { CatalogPage } from '../../components/common/CatalogPage';
import { gpusApi } from '../../api/catalogsApi';
import { Gpu, CreateGpuRequest, UpdateGpuRequest } from '../../types/catalogs';

export const GpusPage: React.FC = () => {
  return (
    <CatalogPage<Gpu, CreateGpuRequest, UpdateGpuRequest>
      title="GPUs"
      api={gpusApi}
      columns={[
        { field: 'brand', header: 'Brand', sortable: true },
        { field: 'model', header: 'Model', sortable: true },
        { field: 'memoryGb', header: 'Memory (GB)', sortable: true },
        { field: 'family', header: 'Family', sortable: true },
      ]}
      emptyItem={{ brand: '', model: '', memoryGb: 0, family: '' }}
      createRequest={(data) => ({
        brand: data.brand ?? '',
        model: data.model ?? '',
        memoryGb: data.memoryGb ?? 0,
        family: data.family ?? '',
      })}
      updateRequest={(data) => ({
        brand: data.brand ?? '',
        model: data.model ?? '',
        memoryGb: data.memoryGb ?? 0,
        family: data.family ?? '',
      })}
      renderForm={(data, setData) => (
        <div className="flex flex-column gap-3">
          <div className="field">
            <label htmlFor="brand">Brand *</label>
            <InputText
              id="brand"
              value={data.brand ?? ''}
              onChange={(e) => setData({ ...data, brand: e.target.value })}
              className="w-full"
            />
          </div>
          <div className="field">
            <label htmlFor="model">Model *</label>
            <InputText
              id="model"
              value={data.model ?? ''}
              onChange={(e) => setData({ ...data, model: e.target.value })}
              className="w-full"
            />
          </div>
          <div className="field">
            <label htmlFor="memoryGb">Memory (GB) *</label>
            <InputNumber
              id="memoryGb"
              value={data.memoryGb}
              onValueChange={(e) => setData({ ...data, memoryGb: e.value ?? 0 })}
              className="w-full"
            />
          </div>
          <div className="field">
            <label htmlFor="family">Family *</label>
            <InputText
              id="family"
              value={data.family ?? ''}
              onChange={(e) => setData({ ...data, family: e.target.value })}
              className="w-full"
            />
          </div>
        </div>
      )}
    />
  );
};
