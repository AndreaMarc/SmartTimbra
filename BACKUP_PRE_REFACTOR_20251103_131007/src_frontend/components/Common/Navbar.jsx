import React from 'react';
import { Link, useNavigate } from 'react-router-dom';
import { useAuth } from '../../context/AuthContext';
import './Navbar.css';

const Navbar = () => {
  const { user, logout, isAdmin, isManager } = useAuth();
  const navigate = useNavigate();

  const handleLogout = () => {
    logout();
    navigate('/login');
  };

  return (
    <nav className="navbar">
      <div className="navbar-container">
        <Link to="/" className="navbar-brand">
          SmartTimbra
        </Link>

        <div className="navbar-menu">
          <Link to="/" className="nav-link">
            Home
          </Link>

          {isAdmin && (
            <>
              <Link to="/admin/users" className="nav-link">
                Utenti
              </Link>
              <Link to="/admin/departments" className="nav-link">
                Reparti
              </Link>
              <Link to="/admin/timeentries" className="nav-link">
                Timbrature
              </Link>
            </>
          )}

          {isManager && !isAdmin && (
            <>
              <Link to="/manager" className="nav-link">
                Team
              </Link>
            </>
          )}

          {!isAdmin && !isManager && (
            <>
              <Link to="/employee/history" className="nav-link">
                Storico
              </Link>
            </>
          )}

          {(isAdmin || isManager) && (
            <Link to="/hr" className="nav-link nav-link-hr">
              📊 HR
            </Link>
          )}

          <Link to="/scanner" className="nav-link nav-link-highlight">
            📷 Lettore
          </Link>
        </div>

        <div className="navbar-user">
          <span className="user-info">
            {user?.fullName} ({user?.role})
          </span>
          <button onClick={handleLogout} className="btn btn-logout">
            Logout
          </button>
        </div>
      </div>
    </nav>
  );
};

export default Navbar;
