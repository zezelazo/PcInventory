import { createContext, useContext, RefObject } from 'react';
import { Toast } from 'primereact/toast';

export const ToastContext = createContext<RefObject<Toast | null> | null>(null);

export const useToast = () => {
  const toastRef = useContext(ToastContext);

  const showSuccess = (summary: string, detail: string) => {
    toastRef?.current?.show({ severity: 'success', summary, detail, life: 3000 });
  };

  const showError = (summary: string, detail: string) => {
    toastRef?.current?.show({ severity: 'error', summary, detail, life: 5000 });
  };

  const showWarn = (summary: string, detail: string) => {
    toastRef?.current?.show({ severity: 'warn', summary, detail, life: 4000 });
  };

  const showInfo = (summary: string, detail: string) => {
    toastRef?.current?.show({ severity: 'info', summary, detail, life: 3000 });
  };

  return { showSuccess, showError, showWarn, showInfo };
};
