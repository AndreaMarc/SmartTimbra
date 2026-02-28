import React, { createContext, useContext, useState, useEffect } from 'react';
import { authService } from '../services/auth';
import SizeFormModal from '../components/modals/SizeFormModal';

const AuthContext = createContext(null);

// Export AuthContext for testing purposes
export { AuthContext };

export const AuthProvider = ({ children }) => {
  const [user, setUser] = useState(null);
  const [loading, setLoading] = useState(true);
  const [showSizeFormModal, setShowSizeFormModal] = useState(false);

  useEffect(() => {
    // Carica utente salvato
    const storedUser = authService.getStoredUser();
    if (storedUser) {
      setUser(storedUser);

      // Mostra modal taglie se non completato e l'utente è Employee
      if (storedUser.role === 'Employee' && !storedUser.hasCompletedSizeForm) {
        setShowSizeFormModal(true);
      }
    }
    setLoading(false);
  }, []);

  const login = async (username, password) => {
    try {
      const data = await authService.login(username, password);
      setUser(data.user);

      // Mostra modal taglie se non completato e l'utente è Employee
      if (data.user.role === 'Employee' && !data.user.hasCompletedSizeForm) {
        setShowSizeFormModal(true);
      }

      return { success: true };
    } catch (error) {
      return {
        success: false,
        error: error.response?.data?.message || 'Errore durante il login',
      };
    }
  };

  const logout = () => {
    authService.logout();
    setUser(null);
    setShowSizeFormModal(false);
  };

  const updateUser = (updatedUser) => {
    setUser(updatedUser);
    localStorage.setItem('user', JSON.stringify(updatedUser));
  };

  const handleSizeFormComplete = () => {
    // Aggiorna l'utente con il flag completato
    const updatedUser = {
      ...user,
      hasCompletedSizeForm: true,
      sizeFormCompletedAt: new Date().toISOString()
    };
    updateUser(updatedUser);
    setShowSizeFormModal(false);
  };

  const value = {
    user,
    loading,
    login,
    logout,
    updateUser,
    isAuthenticated: !!user,
    isAdmin: user?.role === 'Admin',
    isManager: user?.role === 'Manager',
    isEmployee: user?.role === 'Employee',
  };

  return (
    <AuthContext.Provider value={value}>
      {children}
      {/* Modal taglie DPI per Employee al primo login */}
      <SizeFormModal
        isOpen={showSizeFormModal}
        onClose={() => {}} // Non permettere chiusura senza completare
        onComplete={handleSizeFormComplete}
      />
    </AuthContext.Provider>
  );
};

export const useAuth = () => {
  const context = useContext(AuthContext);
  if (!context) {
    throw new Error('useAuth must be used within an AuthProvider');
  }
  return context;
};
