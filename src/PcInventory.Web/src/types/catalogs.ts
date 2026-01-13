// RAM
export interface Ram {
  id: string;
  capacity: number;
  unit: string;
}

export interface CreateRamRequest {
  capacity: number;
  unit: string;
}

export interface UpdateRamRequest {
  capacity: number;
  unit: string;
}

// GPU
export interface Gpu {
  id: string;
  brand: string;
  model: string;
  memoryGb: number;
  family: string;
}

export interface CreateGpuRequest {
  brand: string;
  model: string;
  memoryGb: number;
  family: string;
}

export interface UpdateGpuRequest {
  brand: string;
  model: string;
  memoryGb: number;
  family: string;
}

// Processor
export interface Processor {
  id: string;
  brand: string;
  model: string;
  family: string;
  speed: string;
}

export interface CreateProcessorRequest {
  brand: string;
  model: string;
  family: string;
  speed: string;
}

export interface UpdateProcessorRequest {
  brand: string;
  model: string;
  family: string;
  speed: string;
}

// Storage
export interface Storage {
  id: string;
  type: string;
  capacityValue: number;
  capacityUnit: string;
}

export interface CreateStorageRequest {
  type: string;
  capacityValue: number;
  capacityUnit: string;
}

export interface UpdateStorageRequest {
  type: string;
  capacityValue: number;
  capacityUnit: string;
}

// PSU
export interface Psu {
  id: string;
  wattage: number;
}

export interface CreatePsuRequest {
  wattage: number;
}

export interface UpdatePsuRequest {
  wattage: number;
}

// MainBoard
export interface MainBoard {
  id: string;
  brand: string;
  model: string;
  usb2Count: number;
  usb3Count: number;
  usbCCount: number;
  maxRamGb: number;
}

export interface CreateMainBoardRequest {
  brand: string;
  model: string;
  usb2Count: number;
  usb3Count: number;
  usbCCount: number;
  maxRamGb: number;
}

export interface UpdateMainBoardRequest {
  brand: string;
  model: string;
  usb2Count: number;
  usb3Count: number;
  usbCCount: number;
  maxRamGb: number;
}
