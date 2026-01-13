import React from 'react';
import { InputText } from 'primereact/inputtext';
import { CatalogPage } from '../../components/common/CatalogPage';
import { processorsApi } from '../../api/catalogsApi';
import { Processor, CreateProcessorRequest, UpdateProcessorRequest } from '../../types/catalogs';

export const ProcessorsPage: React.FC = () => {
  return (
    <CatalogPage<Processor, CreateProcessorRequest, UpdateProcessorRequest>
      title="Processors"
      api={processorsApi}
      columns={[
        { field: 'brand', header: 'Brand', sortable: true },
        { field: 'model', header: 'Model', sortable: true },
        { field: 'family', header: 'Family', sortable: true },
        { field: 'speed', header: 'Speed', sortable: true },
      ]}
      emptyItem={{ brand: '', model: '', family: '', speed: '' }}
      createRequest={(data) => ({
        brand: data.brand ?? '',
        model: data.model ?? '',
        family: data.family ?? '',
        speed: data.speed ?? '',
      })}
      updateRequest={(data) => ({
        brand: data.brand ?? '',
        model: data.model ?? '',
        family: data.family ?? '',
        speed: data.speed ?? '',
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
            <label htmlFor="family">Family *</label>
            <InputText
              id="family"
              value={data.family ?? ''}
              onChange={(e) => setData({ ...data, family: e.target.value })}
              className="w-full"
            />
          </div>
          <div className="field">
            <label htmlFor="speed">Speed *</label>
            <InputText
              id="speed"
              value={data.speed ?? ''}
              onChange={(e) => setData({ ...data, speed: e.target.value })}
              placeholder="e.g., 3.5GHz"
              className="w-full"
            />
          </div>
        </div>
      )}
    />
  );
};
