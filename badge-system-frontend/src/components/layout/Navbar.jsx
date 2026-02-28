import React, { useState } from 'react';
import { Link, useNavigate } from 'react-router-dom';
import { useAuth } from '../../context/AuthContext';
import NotificationBell from '../ui/NotificationBell';
import './Navbar.css';

const Navbar = () => {
  const { user, logout, isAdmin, isManager } = useAuth();
  const navigate = useNavigate();
  const [isMenuOpen, setIsMenuOpen] = useState(false);
  const [openCategory, setOpenCategory] = useState(null);

  const handleLogout = () => {
    logout();
    navigate('/login');
  };

  const toggleMenu = () => {
    setIsMenuOpen(!isMenuOpen);
  };

  const toggleCategory = (category) => {
    setOpenCategory(openCategory === category ? null : category);
  };

  const closeMenu = () => {
    setIsMenuOpen(false);
    setOpenCategory(null);
  };

  return (
    <nav className="navbar">
      <div className="navbar-container">
        <Link to="/" className="navbar-brand" onClick={closeMenu}>
          SmartTimbra
        </Link>

        <button className="burger-menu" onClick={toggleMenu} aria-label="Toggle menu">
          <span className={`burger-line ${isMenuOpen ? 'open' : ''}`}></span>
          <span className={`burger-line ${isMenuOpen ? 'open' : ''}`}></span>
          <span className={`burger-line ${isMenuOpen ? 'open' : ''}`}></span>
        </button>

        <div className={`navbar-menu ${isMenuOpen ? 'open' : ''}`}>
          <div className="menu-content">
            <Link to="/" className="nav-link" onClick={closeMenu}>
              🏠 Home
            </Link>

            {isAdmin && (
              <div className="menu-category">
                <button
                  className="category-header"
                  onClick={() => toggleCategory('admin')}
                >
                  <span>⚙️ Amministrazione</span>
                  <span className={`arrow ${openCategory === 'admin' ? 'open' : ''}`}>▼</span>
                </button>
                {openCategory === 'admin' && (
                  <div className="category-links">
                    <Link to="/admin/users" className="nav-link" onClick={closeMenu}>
                      👥 Utenti
                    </Link>
                    <Link to="/admin/departments" className="nav-link" onClick={closeMenu}>
                      🏢 Reparti
                    </Link>
                    <Link to="/admin/timeentries" className="nav-link" onClick={closeMenu}>
                      ⏰ Timbrature
                    </Link>
                  </div>
                )}
              </div>
            )}

            {isManager && !isAdmin && (
              <Link to="/manager" className="nav-link" onClick={closeMenu}>
                👥 Team
              </Link>
            )}

            {!isAdmin && !isManager && (
              <>
                <Link to="/employee/history" className="nav-link" onClick={closeMenu}>
                  📜 Storico
                </Link>
                <Link to="/safety/ppe/sizes" className="nav-link" onClick={closeMenu}>
                  📏 Taglie DPI
                </Link>
              </>
            )}

            {(isAdmin || isManager) && (
              <>
                <div className="menu-category">
                  <button
                    className="category-header nav-link-hr"
                    onClick={() => toggleCategory('hr')}
                  >
                    <span>📊 Risorse Umane</span>
                    <span className={`arrow ${openCategory === 'hr' ? 'open' : ''}`}>▼</span>
                  </button>
                  {openCategory === 'hr' && (
                    <div className="category-links">
                      <Link to="/hr" className="nav-link" onClick={closeMenu}>
                        📊 Dashboard HR
                      </Link>
                      <Link to="/attendance/live" className="nav-link nav-link-live" onClick={closeMenu}>
                        🔴 Presenze Live
                      </Link>
                      <Link to="/leave" className="nav-link" onClick={closeMenu}>
                        🏖️ Ferie e Permessi
                      </Link>
                      <Link to="/projects" className="nav-link" onClick={closeMenu}>
                        📋 Progetti
                      </Link>
                    </div>
                  )}
                </div>

                <div className="menu-category">
                  <button
                    className="category-header nav-link-safety"
                    onClick={() => toggleCategory('safety')}
                  >
                    <span>🦺 Sicurezza</span>
                    <span className={`arrow ${openCategory === 'safety' ? 'open' : ''}`}>▼</span>
                  </button>
                  {openCategory === 'safety' && (
                    <div className="category-links">
                      <Link to="/safety/ppe/requests" className="nav-link" onClick={closeMenu}>
                        🦺 Richieste DPI
                      </Link>
                      <Link to="/safety/ppe/inventory" className="nav-link" onClick={closeMenu}>
                        📦 Inventario DPI
                      </Link>
                      <Link to="/safety/ppe/charts" className="nav-link" onClick={closeMenu}>
                        📊 Statistiche DPI
                      </Link>
                      <Link to="/safety/certifications/dashboard" className="nav-link" onClick={closeMenu}>
                        📜 Certificazioni
                      </Link>
                    </div>
                  )}
                </div>
              </>
            )}

            <div className="menu-category">
              <button
                className="category-header"
                onClick={() => toggleCategory('general')}
              >
                <span>📚 Generale</span>
                <span className={`arrow ${openCategory === 'general' ? 'open' : ''}`}>▼</span>
              </button>
              {openCategory === 'general' && (
                <div className="category-links">
                  <Link to="/training" className="nav-link" onClick={closeMenu}>
                    🎓 Formazione
                  </Link>
                  <Link to="/documents" className="nav-link" onClick={closeMenu}>
                    📁 Documenti
                  </Link>
                  <Link to="/scanner" className="nav-link nav-link-highlight" onClick={closeMenu}>
                    📷 Lettore Badge
                  </Link>
                </div>
              )}
            </div>
          </div>
        </div>

        <div className="navbar-user">
          <NotificationBell />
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
