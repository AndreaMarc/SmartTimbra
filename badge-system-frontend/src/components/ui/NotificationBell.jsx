import { useState, useEffect } from 'react';
import { useNavigate } from 'react-router-dom';
import ppeNotificationsApi from '../../services/api/ppeNotifications';

const NotificationBell = () => {
  const [summary, setSummary] = useState(null);
  const [showDropdown, setShowDropdown] = useState(false);
  const [notifications, setNotifications] = useState([]);
  const navigate = useNavigate();

  useEffect(() => {
    loadSummary();
    // Reload every 30 seconds
    const interval = setInterval(loadSummary, 30000);
    return () => clearInterval(interval);
  }, []);

  const loadSummary = async () => {
    try {
      const data = await ppeNotificationsApi.getSummary();
      setSummary(data);
    } catch (err) {
      console.error('Error loading notifications summary:', err);
    }
  };

  const loadNotifications = async () => {
    try {
      // Load only the first 3 notifications for preview
      const data = await ppeNotificationsApi.getMyNotifications(false, 3);
      setNotifications(data);
    } catch (err) {
      console.error('Error loading notifications:', err);
    }
  };

  const handleBellClick = () => {
    if (!showDropdown) {
      loadNotifications();
    }
    setShowDropdown(!showDropdown);
  };

  const handleMarkAllRead = async () => {
    try {
      await ppeNotificationsApi.markAllAsRead();
      loadSummary();
      loadNotifications();
    } catch (err) {
      console.error('Error marking all as read:', err);
    }
  };

  const getTypeConfig = (type) => {
    const configs = {
      PPEExpiring: { color: '#F59E0B', bg: '#FEF3C7', icon: '⚠️', label: 'DPI in Scadenza' },
      InventoryLow: { color: '#E63946', bg: '#FEE2E2', icon: '📦', label: 'Inventario Basso' },
      RequestApproved: { color: '#4CAF50', bg: '#D1FAE5', icon: '✓', label: 'Approvata' },
      RequestRejected: { color: '#E63946', bg: '#FEE2E2', icon: '✗', label: 'Rifiutata' },
      RequestPending: { color: '#3B82F6', bg: '#DBEAFE', icon: '⏱', label: 'In Attesa' },
      SizeFormReminder: { color: '#8B5CF6', bg: '#EDE9FE', icon: '📏', label: 'Promemoria' }
    };
    return configs[type] || { color: '#6B7280', bg: '#F3F4F6', icon: '🔔', label: type };
  };

  return (
    <div style={{ position: 'relative' }}>
      <style>{`
        @import url('https://fonts.googleapis.com/css2?family=DM+Sans:wght@400;500;600;700&display=swap');

        @keyframes bellShake {
          0%, 100% { transform: rotate(0deg); }
          10%, 30% { transform: rotate(-10deg); }
          20%, 40% { transform: rotate(10deg); }
        }

        @keyframes badgePulse {
          0%, 100% { transform: scale(1); opacity: 1; }
          50% { transform: scale(1.15); opacity: 0.9; }
        }

        @keyframes dropdownSlideIn {
          from {
            opacity: 0;
            transform: translateY(-10px) scale(0.95);
          }
          to {
            opacity: 1;
            transform: translateY(0) scale(1);
          }
        }

        @keyframes notifSlideIn {
          from {
            opacity: 0;
            transform: translateX(-10px);
          }
          to {
            opacity: 1;
            transform: translateX(0);
          }
        }

        .bell-button {
          transition: all 0.3s cubic-bezier(0.4, 0, 0.2, 1);
        }

        .bell-button:hover {
          transform: translateY(-2px);
        }

        .bell-button:hover .bell-icon {
          animation: bellShake 0.6s cubic-bezier(0.36, 0.07, 0.19, 0.97);
        }

        .bell-badge {
          animation: badgePulse 2s cubic-bezier(0.4, 0, 0.6, 1) infinite;
        }

        .notification-dropdown {
          animation: dropdownSlideIn 0.3s cubic-bezier(0.16, 1, 0.3, 1);
        }

        .notif-item {
          animation: notifSlideIn 0.4s cubic-bezier(0.16, 1, 0.3, 1) backwards;
          transition: all 0.2s ease;
        }

        .notif-item:nth-child(1) { animation-delay: 0.05s; }
        .notif-item:nth-child(2) { animation-delay: 0.1s; }
        .notif-item:nth-child(3) { animation-delay: 0.15s; }

        .notif-item:hover {
          transform: translateX(4px);
          background: linear-gradient(to right, #F9FAFB 0%, #FFFFFF 100%);
        }

        .view-all-btn {
          position: relative;
          overflow: hidden;
        }

        .view-all-btn::before {
          content: '';
          position: absolute;
          top: 0;
          left: -100%;
          width: 100%;
          height: 100%;
          background: linear-gradient(90deg, transparent, rgba(59, 130, 246, 0.2), transparent);
          transition: left 0.5s;
        }

        .view-all-btn:hover::before {
          left: 100%;
        }
      `}</style>

      {/* Bell Button */}
      <button
        onClick={handleBellClick}
        className="bell-button"
        style={{
          position: 'relative',
          padding: '10px',
          background: 'linear-gradient(135deg, #667EEA 0%, #764BA2 100%)',
          borderRadius: '12px',
          border: 'none',
          cursor: 'pointer',
          boxShadow: summary?.unreadCount > 0
            ? '0 4px 16px rgba(102, 126, 234, 0.4)'
            : '0 2px 8px rgba(0,0,0,0.1)',
        }}
      >
        <svg
          className="bell-icon"
          style={{ width: '24px', height: '24px', color: 'white' }}
          fill="none"
          stroke="currentColor"
          viewBox="0 0 24 24"
        >
          <path
            strokeLinecap="round"
            strokeLinejoin="round"
            strokeWidth={2}
            d="M15 17h5l-1.405-1.405A2.032 2.032 0 0118 14.158V11a6.002 6.002 0 00-4-5.659V5a2 2 0 10-4 0v.341C7.67 6.165 6 8.388 6 11v3.159c0 .538-.214 1.055-.595 1.436L4 17h5m6 0v1a3 3 0 11-6 0v-1m6 0H9"
          />
        </svg>
        {summary?.unreadCount > 0 && (
          <span
            className="bell-badge"
            style={{
              position: 'absolute',
              top: '-4px',
              right: '-4px',
              background: 'linear-gradient(135deg, #FF6B6B 0%, #E63946 100%)',
              color: 'white',
              fontSize: '11px',
              fontWeight: '700',
              borderRadius: '10px',
              minWidth: '20px',
              height: '20px',
              display: 'flex',
              alignItems: 'center',
              justifyContent: 'center',
              padding: '0 5px',
              border: '2px solid white',
              fontFamily: "'DM Sans', sans-serif"
            }}
          >
            {summary.unreadCount > 9 ? '9+' : summary.unreadCount}
          </span>
        )}
      </button>

      {/* Dropdown */}
      {showDropdown && (
        <div
          className="notification-dropdown"
          style={{
            position: 'absolute',
            right: '0',
            marginTop: '12px',
            width: '420px',
            maxWidth: '95vw',
            background: 'rgba(255, 255, 255, 0.98)',
            backdropFilter: 'blur(20px)',
            borderRadius: '20px',
            boxShadow: '0 20px 60px rgba(0,0,0,0.15), 0 0 0 1px rgba(0,0,0,0.05)',
            zIndex: 9999,
            fontFamily: "'DM Sans', sans-serif",
            border: '2px solid rgba(102, 126, 234, 0.1)'
          }}
        >
          {/* Header */}
          <div style={{
            padding: '20px 24px',
            borderBottom: '2px solid #F3F4F6',
            display: 'flex',
            justifyContent: 'space-between',
            alignItems: 'center',
            background: 'linear-gradient(135deg, #667EEA10 0%, #764BA210 100%)'
          }}>
            <div style={{ display: 'flex', alignItems: 'center', gap: '10px' }}>
              <span style={{ fontSize: '24px' }}>🔔</span>
              <h3 style={{
                fontWeight: '700',
                fontSize: '18px',
                color: '#1F2937',
                margin: 0
              }}>
                Notifiche
              </h3>
            </div>
            {summary?.unreadCount > 0 && (
              <button
                onClick={handleMarkAllRead}
                style={{
                  fontSize: '13px',
                  fontWeight: '600',
                  color: '#667EEA',
                  background: 'transparent',
                  border: 'none',
                  cursor: 'pointer',
                  padding: '6px 12px',
                  borderRadius: '8px',
                  transition: 'all 0.2s'
                }}
                onMouseEnter={(e) => {
                  e.target.style.background = '#667EEA15';
                  e.target.style.color = '#5568D3';
                }}
                onMouseLeave={(e) => {
                  e.target.style.background = 'transparent';
                  e.target.style.color = '#667EEA';
                }}
              >
                Segna tutte lette
              </button>
            )}
          </div>

          {/* Notifications List */}
          <div style={{
            maxHeight: '400px',
            overflowY: 'auto',
            overflowX: 'hidden'
          }}>
            {notifications.length === 0 ? (
              <div style={{
                padding: '48px 24px',
                textAlign: 'center'
              }}>
                <div style={{
                  fontSize: '48px',
                  marginBottom: '12px',
                  opacity: 0.6
                }}>
                  ✨
                </div>
                <p style={{
                  color: '#6B7280',
                  fontSize: '15px',
                  fontWeight: '500',
                  margin: 0
                }}>
                  Nessuna notifica
                </p>
              </div>
            ) : (
              notifications.map((notif, index) => {
                const config = getTypeConfig(notif.type);
                return (
                  <div
                    key={notif.id}
                    className="notif-item"
                    onClick={() => {
                      setShowDropdown(false);
                      navigate('/notifications');
                    }}
                    style={{
                      padding: '16px 24px',
                      cursor: 'pointer',
                      borderBottom: index < notifications.length - 1 ? '1px solid #F3F4F6' : 'none',
                      background: !notif.isRead ? 'linear-gradient(to right, #EEF2FF 0%, #FFFFFF 100%)' : 'white',
                      position: 'relative'
                    }}
                  >
                    {/* Unread indicator */}
                    {!notif.isRead && (
                      <div style={{
                        position: 'absolute',
                        left: '8px',
                        top: '50%',
                        transform: 'translateY(-50%)',
                        width: '4px',
                        height: '60%',
                        background: 'linear-gradient(to bottom, #667EEA, #764BA2)',
                        borderRadius: '2px'
                      }}></div>
                    )}

                    <div style={{
                      display: 'flex',
                      gap: '12px',
                      marginLeft: !notif.isRead ? '8px' : '0'
                    }}>
                      {/* Icon */}
                      <div style={{
                        width: '40px',
                        height: '40px',
                        borderRadius: '12px',
                        background: config.bg,
                        display: 'flex',
                        alignItems: 'center',
                        justifyContent: 'center',
                        fontSize: '20px',
                        flexShrink: 0,
                        border: `2px solid ${config.color}20`
                      }}>
                        {config.icon}
                      </div>

                      {/* Content */}
                      <div style={{ flex: 1, minWidth: 0 }}>
                        <div style={{
                          display: 'flex',
                          alignItems: 'flex-start',
                          justifyContent: 'space-between',
                          gap: '8px',
                          marginBottom: '4px'
                        }}>
                          <div style={{
                            fontWeight: !notif.isRead ? '700' : '600',
                            fontSize: '14px',
                            color: '#1F2937',
                            lineHeight: '1.4',
                            flex: 1,
                            overflow: 'hidden',
                            textOverflow: 'ellipsis',
                            display: '-webkit-box',
                            WebkitLineClamp: 2,
                            WebkitBoxOrient: 'vertical'
                          }}>
                            {notif.title}
                          </div>
                          <span style={{
                            padding: '2px 8px',
                            background: config.bg,
                            color: config.color,
                            fontSize: '10px',
                            fontWeight: '700',
                            borderRadius: '6px',
                            whiteSpace: 'nowrap',
                            border: `1px solid ${config.color}30`
                          }}>
                            {config.label}
                          </span>
                        </div>

                        <div style={{
                          fontSize: '13px',
                          color: '#6B7280',
                          lineHeight: '1.4',
                          marginBottom: '6px',
                          overflow: 'hidden',
                          textOverflow: 'ellipsis',
                          display: '-webkit-box',
                          WebkitLineClamp: 2,
                          WebkitBoxOrient: 'vertical'
                        }}>
                          {notif.message}
                        </div>

                        <div style={{
                          fontSize: '11px',
                          color: '#9CA3AF',
                          fontWeight: '500'
                        }}>
                          {new Date(notif.createdAt).toLocaleString('it-IT', {
                            day: '2-digit',
                            month: 'short',
                            hour: '2-digit',
                            minute: '2-digit'
                          })}
                        </div>
                      </div>
                    </div>
                  </div>
                );
              })
            )}
          </div>

          {/* View All Footer */}
          <div style={{
            padding: '16px 24px',
            borderTop: '2px solid #F3F4F6',
            background: 'linear-gradient(135deg, #F9FAFB 0%, #FFFFFF 100%)'
          }}>
            <button
              className="view-all-btn"
              onClick={() => {
                setShowDropdown(false);
                navigate('/notifications');
              }}
              style={{
                width: '100%',
                padding: '12px',
                background: 'linear-gradient(135deg, #667EEA 0%, #764BA2 100%)',
                color: 'white',
                border: 'none',
                borderRadius: '12px',
                fontWeight: '700',
                fontSize: '14px',
                cursor: 'pointer',
                fontFamily: "'DM Sans', sans-serif",
                boxShadow: '0 4px 12px rgba(102, 126, 234, 0.3)',
                transition: 'transform 0.2s'
              }}
              onMouseEnter={(e) => {
                e.target.style.transform = 'translateY(-2px)';
                e.target.style.boxShadow = '0 6px 16px rgba(102, 126, 234, 0.4)';
              }}
              onMouseLeave={(e) => {
                e.target.style.transform = 'translateY(0)';
                e.target.style.boxShadow = '0 4px 12px rgba(102, 126, 234, 0.3)';
              }}
            >
              Vedi tutte le notifiche →
            </button>
          </div>
        </div>
      )}
    </div>
  );
};

export default NotificationBell;
