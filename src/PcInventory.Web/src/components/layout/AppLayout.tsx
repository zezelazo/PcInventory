import React, { useRef } from 'react';
import { Outlet } from 'react-router-dom';
import { Toast } from 'primereact/toast';
import { Navbar } from './Navbar';
import { ToastContext } from '../../hooks/useToast';

export const AppLayout: React.FC = () => {
  const toast = useRef<Toast>(null);

  return (
    <ToastContext.Provider value={toast}>
      <div className="min-h-screen flex flex-column">
        <Toast ref={toast} />
        <Navbar />
        <main className="flex-grow-1 p-4">
          <Outlet />
        </main>
      </div>
    </ToastContext.Provider>
  );
};
