import React, { useState } from 'react';
import { useNavigate } from 'react-router-dom';
import { Menubar } from 'primereact/menubar';
import { MenuItem } from 'primereact/menuitem';
import { Dialog } from 'primereact/dialog';
import { Button } from 'primereact/button';
import { Password } from 'primereact/password';
import { useAuth } from '../../contexts/AuthContext';
import { useToast } from '../../hooks/useToast';
import { authApi } from '../../api/authApi';
import { changePasswordSchema, getValidationErrors } from '../../lib/validation';
import { ROUTES, SUCCESS_MESSAGES } from '../../lib/constants';

export const Navbar: React.FC = () => {
  const navigate = useNavigate();
  const { user, logout, isAdmin } = useAuth();
  const { showSuccess, showError } = useToast();
  const [showChangePassword, setShowChangePassword] = useState(false);
  const [oldPassword, setOldPassword] = useState('');
  const [newPassword, setNewPassword] = useState('');
  const [confirmPassword, setConfirmPassword] = useState('');
  const [isSubmitting, setIsSubmitting] = useState(false);

  const handleLogout = () => {
    logout();
    navigate(ROUTES.LOGIN);
  };

  const handleChangePassword = async () => {
    const validation = changePasswordSchema.safeParse({
      currentPassword: oldPassword,
      newPassword: newPassword,
      confirmPassword: confirmPassword,
    });

    if (!validation.success) {
      const errors = getValidationErrors(validation.error);
      showError('Validation Error', errors[0]);
      return;
    }

    setIsSubmitting(true);
    try {
      await authApi.changePassword({
        currentPassword: oldPassword,
        newPassword: newPassword,
      });
      showSuccess('Success', SUCCESS_MESSAGES.PASSWORD_CHANGED);
      setShowChangePassword(false);
      resetPasswordForm();
    } catch (error: unknown) {
      const apiError = error as { response?: { data?: { error?: string } } };
      const message = apiError.response?.data?.error || 'Failed to change password';
      showError('Error', message);
    } finally {
      setIsSubmitting(false);
    }
  };

  const resetPasswordForm = () => {
    setOldPassword('');
    setNewPassword('');
    setConfirmPassword('');
  };

  // Catalog items for dropdown
  const catalogItems: MenuItem[] = [
    { label: 'RAMs', icon: 'pi pi-microchip', command: () => navigate(ROUTES.CATALOGS.RAMS) },
    { label: 'GPUs', icon: 'pi pi-desktop', command: () => navigate(ROUTES.CATALOGS.GPUS) },
    { label: 'Processors', icon: 'pi pi-server', command: () => navigate(ROUTES.CATALOGS.PROCESSORS) },
    { label: 'Storages', icon: 'pi pi-database', command: () => navigate(ROUTES.CATALOGS.STORAGES) },
    { label: 'PSUs', icon: 'pi pi-bolt', command: () => navigate(ROUTES.CATALOGS.PSUS) },
    { label: 'MainBoards', icon: 'pi pi-th-large', command: () => navigate(ROUTES.CATALOGS.MAINBOARDS) },
  ];

  // User dropdown items
  const userItems: MenuItem[] = [
    { label: 'Change Password', icon: 'pi pi-key', command: () => setShowChangePassword(true) },
    { separator: true },
    { label: 'Logout', icon: 'pi pi-sign-out', command: handleLogout },
  ];

  // Main menu items (aligned to the right via CSS)
  const items: MenuItem[] = [
    { label: 'Computers', icon: 'pi pi-desktop', command: () => navigate(ROUTES.COMPUTERS) },
    { label: 'Catalogs', icon: 'pi pi-list', items: catalogItems },
  ];

  // Logo on the left - white color
  const start = (
    <div
      className="flex align-items-center gap-2 cursor-pointer"
      onClick={() => navigate(ROUTES.COMPUTERS)}
      style={{ color: '#ffffff' }}
    >
      <i className="pi pi-box text-2xl" style={{ color: '#ffffff' }}></i>
      <span className="font-bold text-xl" style={{ color: '#ffffff' }}>PC Inventory</span>
    </div>
  );

  // User menu on the right (now part of main menu)
  const end = (
    <div className="flex align-items-center gap-3">
      {/* Main navigation */}
      <div className="flex align-items-center gap-1">
        {items.map((item, index) => (
          <div key={index}>
            {item.items ? (
              <Menubar
                model={[item]}
                className="border-none p-0 bg-transparent"
                style={{ background: 'transparent' }}
              />
            ) : (
              <Button
                label={item.label}
                icon={item.icon}
                className="p-button-text"
                style={{ color: '#ffffff' }}
                onClick={item.command as () => void}
              />
            )}
          </div>
        ))}
      </div>
      {/* Separator */}
      <div style={{ width: '1px', height: '24px', background: 'rgba(255,255,255,0.3)' }}></div>
      {/* User menu */}
      <Menubar
        model={[{ label: user?.email || 'User', icon: 'pi pi-user', items: userItems }]}
        className="border-none p-0 bg-transparent"
        style={{ background: 'transparent' }}
      />
    </div>
  );

  const passwordDialogFooter = (
    <>
      <Button
        label="Cancel"
        icon="pi pi-times"
        onClick={() => { setShowChangePassword(false); resetPasswordForm(); }}
        className="p-button-text"
        disabled={isSubmitting}
      />
      <Button
        label="Save"
        icon="pi pi-check"
        onClick={handleChangePassword}
        loading={isSubmitting}
      />
    </>
  );

  return (
    <>
      <div className="p-menubar" style={{ background: 'linear-gradient(135deg, #4180ab 0%, #356a8c 100%)' }}>
        {start}
        {end}
      </div>

      <Dialog
        header="Change Password"
        visible={showChangePassword}
        style={{ width: '420px' }}
        footer={passwordDialogFooter}
        onHide={() => { setShowChangePassword(false); resetPasswordForm(); }}
        className="password-dialog"
      >
        <div className="flex flex-column gap-4">
          <div className="field">
            <label htmlFor="oldPassword">Current Password</label>
            <Password
              id="oldPassword"
              value={oldPassword}
              onChange={(e) => setOldPassword(e.target.value)}
              feedback={false}
              toggleMask
              className="w-full"
              inputClassName="w-full"
              pt={{
                input: { style: { width: '100%' } }
              }}
            />
          </div>
          <div className="field">
            <label htmlFor="newPassword">New Password</label>
            <Password
              id="newPassword"
              value={newPassword}
              onChange={(e) => setNewPassword(e.target.value)}
              toggleMask
              className="w-full"
              inputClassName="w-full"
              pt={{
                input: { style: { width: '100%' } }
              }}
            />
          </div>
          <div className="field">
            <label htmlFor="confirmPassword">Confirm New Password</label>
            <Password
              id="confirmPassword"
              value={confirmPassword}
              onChange={(e) => setConfirmPassword(e.target.value)}
              feedback={false}
              toggleMask
              className="w-full"
              inputClassName="w-full"
              pt={{
                input: { style: { width: '100%' } }
              }}
            />
          </div>
        </div>
      </Dialog>
    </>
  );
};
