import { createContext, useContext, useCallback, RefObject } from 'react';
import { Toast } from 'primereact/toast';

export const ToastContext = createContext<RefObject<Toast | null> | null>(null);

export const useToast = () => {
  const toastRef = useContext(ToastContext);

  const showSuccess = useCallback((summary: string, detail: string) => {
    toastRef?.current?.show({ severity: 'success', summary, detail, life: 3000 });
  }, [toastRef]);

  const showError = useCallback((summary: string, detail: string) => {
    toastRef?.current?.show({ severity: 'error', summary, detail, life: 5000 });
  }, [toastRef]);

  const showWarn = useCallback((summary: string, detail: string) => {
    toastRef?.current?.show({ severity: 'warn', summary, detail, life: 4000 });
  }, [toastRef]);

  const showInfo = useCallback((summary: string, detail: string) => {
    toastRef?.current?.show({ severity: 'info', summary, detail, life: 3000 });
  }, [toastRef]);

  return { showSuccess, showError, showWarn, showInfo };
};
