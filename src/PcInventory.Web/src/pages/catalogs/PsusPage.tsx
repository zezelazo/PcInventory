import React from 'react';
import { InputNumber } from 'primereact/inputnumber';
import { CatalogPage } from '../../components/common/CatalogPage';
import { psusApi } from '../../api/catalogsApi';
import { Psu, CreatePsuRequest, UpdatePsuRequest } from '../../types/catalogs';

export const PsusPage: React.FC = () => {
  return (
    <CatalogPage<Psu, CreatePsuRequest, UpdatePsuRequest>
      title="PSUs"
      api={psusApi}
      columns={[
        { field: 'wattage', header: 'Wattage (W)', sortable: true },
      ]}
      emptyItem={{ wattage: 0 }}
      createRequest={(data) => ({
        wattage: data.wattage ?? 0,
      })}
      updateRequest={(data) => ({
        wattage: data.wattage ?? 0,
      })}
      renderForm={(data, setData) => (
        <div className="flex flex-column gap-3">
          <div className="field">
            <label htmlFor="wattage">Wattage (W) *</label>
            <InputNumber
              id="wattage"
              value={data.wattage}
              onValueChange={(e) => setData({ ...data, wattage: e.value ?? 0 })}
              suffix=" W"
              className="w-full"
            />
          </div>
        </div>
      )}
    />
  );
};
