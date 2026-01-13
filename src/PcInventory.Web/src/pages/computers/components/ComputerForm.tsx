import React, { memo } from 'react';
import { Dropdown } from 'primereact/dropdown';
import { InputNumber } from 'primereact/inputnumber';
import { AllLookups } from '../../../hooks/useLookups';
import { WEIGHT_UNITS } from '../../../lib/constants';
import { ComputerFormData } from '../../../lib/validation';

interface ComputerFormProps {
  formData: ComputerFormData;
  onChange: (field: keyof ComputerFormData, value: string | number) => void;
  lookups: AllLookups;
  disabled?: boolean;
}

export const ComputerForm: React.FC<ComputerFormProps> = memo(
  ({ formData, onChange, lookups, disabled = false }) => {
    const { rams, gpus, processors, storages, psus, mainBoards } = lookups;

    return (
      <div className="grid">
        <div className="col-6">
          <div className="field">
            <label htmlFor="processor">Processor *</label>
            <Dropdown
              id="processor"
              value={formData.processorId}
              onChange={(e) => onChange('processorId', e.value)}
              options={processors}
              optionLabel="model"
              optionValue="id"
              placeholder="Select Processor"
              filter
              className="w-full"
              disabled={disabled}
            />
          </div>
        </div>
        <div className="col-6">
          <div className="field">
            <label htmlFor="gpu">GPU *</label>
            <Dropdown
              id="gpu"
              value={formData.gpuId}
              onChange={(e) => onChange('gpuId', e.value)}
              options={gpus}
              optionLabel="model"
              optionValue="id"
              placeholder="Select GPU"
              filter
              className="w-full"
              disabled={disabled}
            />
          </div>
        </div>
        <div className="col-6">
          <div className="field">
            <label htmlFor="ram">RAM *</label>
            <Dropdown
              id="ram"
              value={formData.ramId}
              onChange={(e) => onChange('ramId', e.value)}
              options={rams.map((r) => ({ ...r, label: `${r.capacity} ${r.unit}` }))}
              optionLabel="label"
              optionValue="id"
              placeholder="Select RAM"
              filter
              className="w-full"
              disabled={disabled}
            />
          </div>
        </div>
        <div className="col-6">
          <div className="field">
            <label htmlFor="storage">Storage *</label>
            <Dropdown
              id="storage"
              value={formData.storageId}
              onChange={(e) => onChange('storageId', e.value)}
              options={storages.map((s) => ({
                ...s,
                label: `${s.type} ${s.capacityValue} ${s.capacityUnit}`,
              }))}
              optionLabel="label"
              optionValue="id"
              placeholder="Select Storage"
              filter
              className="w-full"
              disabled={disabled}
            />
          </div>
        </div>
        <div className="col-6">
          <div className="field">
            <label htmlFor="mainBoard">MainBoard *</label>
            <Dropdown
              id="mainBoard"
              value={formData.mainBoardId}
              onChange={(e) => onChange('mainBoardId', e.value)}
              options={mainBoards.map((m) => ({ ...m, label: `${m.brand} ${m.model}` }))}
              optionLabel="label"
              optionValue="id"
              placeholder="Select MainBoard"
              filter
              className="w-full"
              disabled={disabled}
            />
          </div>
        </div>
        <div className="col-6">
          <div className="field">
            <label htmlFor="psu">PSU *</label>
            <Dropdown
              id="psu"
              value={formData.psuId}
              onChange={(e) => onChange('psuId', e.value)}
              options={psus.map((p) => ({ ...p, label: `${p.wattage}W` }))}
              optionLabel="label"
              optionValue="id"
              placeholder="Select PSU"
              filter
              className="w-full"
              disabled={disabled}
            />
          </div>
        </div>
        <div className="col-6">
          <div className="field">
            <label htmlFor="weightValue">Weight</label>
            <InputNumber
              id="weightValue"
              value={formData.weightValue}
              onValueChange={(e) => onChange('weightValue', e.value ?? 0)}
              mode="decimal"
              minFractionDigits={1}
              maxFractionDigits={2}
              className="w-full"
              disabled={disabled}
            />
          </div>
        </div>
        <div className="col-6">
          <div className="field">
            <label htmlFor="weightUnit">Unit</label>
            <Dropdown
              id="weightUnit"
              value={formData.weightUnit}
              onChange={(e) => onChange('weightUnit', e.value)}
              options={WEIGHT_UNITS.map((u) => ({ label: u.label, value: u.value }))}
              className="w-full"
              disabled={disabled}
            />
          </div>
        </div>
      </div>
    );
  }
);

ComputerForm.displayName = 'ComputerForm';
