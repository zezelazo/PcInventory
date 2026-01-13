import React from 'react';
import { InputText } from 'primereact/inputtext';
import { InputNumber } from 'primereact/inputnumber';
import { CatalogPage } from '../../components/common/CatalogPage';
import { mainBoardsApi } from '../../api/catalogsApi';
import { MainBoard, CreateMainBoardRequest, UpdateMainBoardRequest } from '../../types/catalogs';

export const MainBoardsPage: React.FC = () => {
  return (
    <CatalogPage<MainBoard, CreateMainBoardRequest, UpdateMainBoardRequest>
      title="MainBoards"
      api={mainBoardsApi}
      columns={[
        { field: 'brand', header: 'Brand', sortable: true },
        { field: 'model', header: 'Model', sortable: true },
        { field: 'usb2Count', header: 'USB 2.0', sortable: true },
        { field: 'usb3Count', header: 'USB 3.0', sortable: true },
        { field: 'usbCCount', header: 'USB-C', sortable: true },
        { field: 'maxRamGb', header: 'Max RAM (GB)', sortable: true },
      ]}
      emptyItem={{ brand: '', model: '', usb2Count: 0, usb3Count: 0, usbCCount: 0, maxRamGb: 0 }}
      createRequest={(data) => ({
        brand: data.brand ?? '',
        model: data.model ?? '',
        usb2Count: data.usb2Count ?? 0,
        usb3Count: data.usb3Count ?? 0,
        usbCCount: data.usbCCount ?? 0,
        maxRamGb: data.maxRamGb ?? 0,
      })}
      updateRequest={(data) => ({
        brand: data.brand ?? '',
        model: data.model ?? '',
        usb2Count: data.usb2Count ?? 0,
        usb3Count: data.usb3Count ?? 0,
        usbCCount: data.usbCCount ?? 0,
        maxRamGb: data.maxRamGb ?? 0,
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
          <div className="grid">
            <div className="col-4">
              <div className="field">
                <label htmlFor="usb2Count">USB 2.0</label>
                <InputNumber
                  id="usb2Count"
                  value={data.usb2Count}
                  onValueChange={(e) => setData({ ...data, usb2Count: e.value ?? 0 })}
                  className="w-full"
                />
              </div>
            </div>
            <div className="col-4">
              <div className="field">
                <label htmlFor="usb3Count">USB 3.0</label>
                <InputNumber
                  id="usb3Count"
                  value={data.usb3Count}
                  onValueChange={(e) => setData({ ...data, usb3Count: e.value ?? 0 })}
                  className="w-full"
                />
              </div>
            </div>
            <div className="col-4">
              <div className="field">
                <label htmlFor="usbCCount">USB-C</label>
                <InputNumber
                  id="usbCCount"
                  value={data.usbCCount}
                  onValueChange={(e) => setData({ ...data, usbCCount: e.value ?? 0 })}
                  className="w-full"
                />
              </div>
            </div>
          </div>
          <div className="field">
            <label htmlFor="maxRamGb">Max RAM (GB) *</label>
            <InputNumber
              id="maxRamGb"
              value={data.maxRamGb}
              onValueChange={(e) => setData({ ...data, maxRamGb: e.value ?? 0 })}
              suffix=" GB"
              className="w-full"
            />
          </div>
        </div>
      )}
    />
  );
};
