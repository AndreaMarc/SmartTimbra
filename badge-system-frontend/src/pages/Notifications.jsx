import { useState } from 'react';
import { useApiData } from '../hooks/useApiData';
import ppeNotificationsApi from '../services/api/ppeNotifications';
import { LoadingSpinner } from '../components/ui/LoadingSpinner';
import { ErrorMessage } from '../components/ui/ErrorMessage';
import { useNotification } from '../hooks/useNotification';

/**
 * Notifications Page
 * Displays all user notifications with filter options
 */
const Notifications = () => {
  const [filter, setFilter] = useState('all'); // all, unread, read
  const { showSuccess, showError } = useNotification();

  const {
    data: notifications,
    loading,
    error,
    refetch
  } = useApiData(
    () => ppeNotificationsApi.getMyNotifications(
      filter === 'unread' ? true : filter === 'read' ? false : null,
      null
    ),
    [filter]
  );

  const handleMarkAsRead = async (id) => {
    try {
      await ppeNotificationsApi.markAsRead(id);
      showSuccess('Notifica segnata come letta');
      refetch();
    } catch (err) {
      showError('Errore nel segnare la notifica come letta');
    }
  };

  const handleMarkAllAsRead = async () => {
    try {
      await ppeNotificationsApi.markAllAsRead();
      showSuccess('Tutte le notifiche sono state segnate come lette');
      refetch();
    } catch (err) {
      showError('Errore nel segnare tutte le notifiche come lette');
    }
  };

  const handleDelete = async (id) => {
    if (!window.confirm('Sei sicuro di voler eliminare questa notifica?')) return;
    try {
      await ppeNotificationsApi.deleteNotification(id);
      showSuccess('Notifica eliminata');
      refetch();
    } catch (err) {
      showError('Errore nell\'eliminazione della notifica');
    }
  };

  const getTypeConfig = (type) => {
    const configs = {
      PPEExpiring: { color: '#F59E0B', bg: '#FEF3C7', icon: '⚠️', label: 'DPI in Scadenza', priority: 'high' },
      InventoryLow: { color: '#E63946', bg: '#FEE2E2', icon: '📦', label: 'Inventario Basso', priority: 'critical' },
      RequestApproved: { color: '#4CAF50', bg: '#D1FAE5', icon: '✓', label: 'Richiesta Approvata', priority: 'normal' },
      RequestRejected: { color: '#E63946', bg: '#FEE2E2', icon: '✗', label: 'Richiesta Rifiutata', priority: 'high' },
      RequestPending: { color: '#3B82F6', bg: '#DBEAFE', icon: '⏱', label: 'Richiesta in Attesa', priority: 'normal' },
      SizeFormReminder: { color: '#8B5CF6', bg: '#EDE9FE', icon: '📏', label: 'Promemoria Taglie', priority: 'low' }
    };
    return configs[type] || { color: '#6B7280', bg: '#F3F4F6', icon: '🔔', label: type, priority: 'normal' };
  };

  const unreadCount = notifications?.filter(n => !n.isRead).length || 0;

  if (loading) return <LoadingSpinner />;
  if (error) return <ErrorMessage message={error} />;

  return (
    <div style={{
      minHeight: '100vh',
      background: 'linear-gradient(135deg, #667EEA15 0%, #764BA215 100%)',
      fontFamily: "'DM Sans', -apple-system, BlinkMacSystemFont, sans-serif",
      padding: '32px 24px'
    }}>
      <style>{`
        @import url('https://fonts.googleapis.com/css2?family=DM+Sans:wght@400;500;600;700;800&family=Space+Mono:wght@400;700&display=swap');

        @keyframes slideInFromTop {
          from {
            opacity: 0;
            transform: translateY(-30px);
          }
          to {
            opacity: 1;
            transform: translateY(0);
          }
        }

        @keyframes fadeInUp {
          from {
            opacity: 0;
            transform: translateY(20px);
          }
          to {
            opacity: 1;
            transform: translateY(0);
          }
        }

        @keyframes notifCardIn {
          from {
            opacity: 0;
            transform: translateX(-20px) scale(0.95);
          }
          to {
            opacity: 1;
            transform: translateX(0) scale(1);
          }
        }

        @keyframes pulseGlow {
          0%, 100% {
            box-shadow: 0 0 20px rgba(102, 126, 234, 0.3);
          }
          50% {
            box-shadow: 0 0 30px rgba(102, 126, 234, 0.5);
          }
        }

        .notif-header {
          animation: slideInFromTop 0.6s cubic-bezier(0.16, 1, 0.3, 1);
        }

        .filter-bar {
          animation: fadeInUp 0.6s cubic-bezier(0.16, 1, 0.3, 1) 0.1s backwards;
        }

        .notif-card {
          animation: notifCardIn 0.5s cubic-bezier(0.16, 1, 0.3, 1) backwards;
          transition: all 0.3s cubic-bezier(0.4, 0, 0.2, 1);
        }

        .notif-card:nth-child(1) { animation-delay: 0.05s; }
        .notif-card:nth-child(2) { animation-delay: 0.1s; }
        .notif-card:nth-child(3) { animation-delay: 0.15s; }
        .notif-card:nth-child(4) { animation-delay: 0.2s; }
        .notif-card:nth-child(5) { animation-delay: 0.25s; }
        .notif-card:nth-child(n+6) { animation-delay: 0.3s; }

        .notif-card:hover {
          transform: translateY(-4px);
          box-shadow: 0 12px 40px rgba(0,0,0,0.12) !important;
        }

        .filter-btn {
          transition: all 0.3s cubic-bezier(0.4, 0, 0.2, 1);
          position: relative;
          overflow: hidden;
        }

        .filter-btn::before {
          content: '';
          position: absolute;
          top: 50%;
          left: 50%;
          width: 0;
          height: 0;
          background: rgba(255,255,255,0.2);
          border-radius: 50%;
          transform: translate(-50%, -50%);
          transition: width 0.5s, height 0.5s;
        }

        .filter-btn:hover::before {
          width: 300px;
          height: 300px;
        }

        .action-btn {
          transition: all 0.2s ease;
          position: relative;
        }

        .action-btn:hover {
          transform: scale(1.05);
        }

        .action-btn:active {
          transform: scale(0.95);
        }

        .unread-pulse {
          animation: pulseGlow 2s cubic-bezier(0.4, 0, 0.6, 1) infinite;
        }
      `}</style>

      <div style={{ maxWidth: '1200px', margin: '0 auto' }}>
        {/* Header */}
        <div className="notif-header" style={{ marginBottom: '32px' }}>
          <div style={{
            display: 'flex',
            alignItems: 'center',
            gap: '16px',
            marginBottom: '12px'
          }}>
            <div style={{
              width: '72px',
              height: '72px',
              background: 'linear-gradient(135deg, #667EEA 0%, #764BA2 100%)',
              borderRadius: '20px',
              display: 'flex',
              alignItems: 'center',
              justifyContent: 'center',
              fontSize: '40px',
              boxShadow: '0 12px 32px rgba(102, 126, 234, 0.35)',
              border: '4px solid white'
            }}>
              🔔
            </div>
            <div>
              <h1 style={{
                fontFamily: "'DM Sans', sans-serif",
                fontSize: '48px',
                fontWeight: '800',
                color: '#1F2937',
                letterSpacing: '-0.03em',
                margin: 0,
                lineHeight: 1.1
              }}>
                Centro Notifiche
              </h1>
              <p style={{
                color: '#6B7280',
                fontSize: '18px',
                margin: '6px 0 0 0',
                fontWeight: '500'
              }}>
                {unreadCount > 0
                  ? `${unreadCount} notifica${unreadCount > 1 ? 'e' : ''} non letta${unreadCount > 1 ? 'e' : ''}`
                  : '✨ Tutte le notifiche sono state lette'}
              </p>
            </div>
          </div>
        </div>

        {/* Filters and Actions Bar */}
        <div className="filter-bar" style={{
          background: 'white',
          borderRadius: '20px',
          padding: '24px',
          marginBottom: '24px',
          boxShadow: '0 4px 24px rgba(0,0,0,0.08)',
          border: '2px solid rgba(102, 126, 234, 0.1)'
        }}>
          <div style={{
            display: 'flex',
            flexWrap: 'wrap',
            alignItems: 'center',
            justifyContent: 'space-between',
            gap: '16px'
          }}>
            {/* Filter Buttons */}
            <div style={{ display: 'flex', gap: '12px', flexWrap: 'wrap' }}>
              <button
                onClick={() => setFilter('all')}
                className="filter-btn"
                style={{
                  padding: '14px 28px',
                  borderRadius: '14px',
                  fontWeight: '700',
                  fontSize: '15px',
                  border: 'none',
                  cursor: 'pointer',
                  fontFamily: "'DM Sans', sans-serif",
                  background: filter === 'all'
                    ? 'linear-gradient(135deg, #667EEA 0%, #764BA2 100%)'
                    : '#F3F4F6',
                  color: filter === 'all' ? 'white' : '#6B7280',
                  boxShadow: filter === 'all'
                    ? '0 4px 16px rgba(102, 126, 234, 0.3)'
                    : 'none'
                }}
              >
                📋 Tutte
              </button>
              <button
                onClick={() => setFilter('unread')}
                className="filter-btn"
                style={{
                  padding: '14px 28px',
                  borderRadius: '14px',
                  fontWeight: '700',
                  fontSize: '15px',
                  border: 'none',
                  cursor: 'pointer',
                  fontFamily: "'DM Sans', sans-serif",
                  background: filter === 'unread'
                    ? 'linear-gradient(135deg, #667EEA 0%, #764BA2 100%)'
                    : '#F3F4F6',
                  color: filter === 'unread' ? 'white' : '#6B7280',
                  boxShadow: filter === 'unread'
                    ? '0 4px 16px rgba(102, 126, 234, 0.3)'
                    : 'none'
                }}
              >
                🔵 Non lette {unreadCount > 0 && `(${unreadCount})`}
              </button>
              <button
                onClick={() => setFilter('read')}
                className="filter-btn"
                style={{
                  padding: '14px 28px',
                  borderRadius: '14px',
                  fontWeight: '700',
                  fontSize: '15px',
                  border: 'none',
                  cursor: 'pointer',
                  fontFamily: "'DM Sans', sans-serif",
                  background: filter === 'read'
                    ? 'linear-gradient(135deg, #667EEA 0%, #764BA2 100%)'
                    : '#F3F4F6',
                  color: filter === 'read' ? 'white' : '#6B7280',
                  boxShadow: filter === 'read'
                    ? '0 4px 16px rgba(102, 126, 234, 0.3)'
                    : 'none'
                }}
              >
                ✓ Lette
              </button>
            </div>

            {/* Mark All Read Button */}
            {unreadCount > 0 && (
              <button
                onClick={handleMarkAllAsRead}
                className="action-btn"
                style={{
                  padding: '14px 28px',
                  background: 'linear-gradient(135deg, #4CAF50 0%, #45A049 100%)',
                  color: 'white',
                  borderRadius: '14px',
                  border: 'none',
                  cursor: 'pointer',
                  fontWeight: '700',
                  fontSize: '15px',
                  fontFamily: "'DM Sans', sans-serif",
                  boxShadow: '0 4px 16px rgba(76, 175, 80, 0.3)'
                }}
              >
                ✓ Segna tutte come lette
              </button>
            )}
          </div>
        </div>

        {/* Notifications List */}
        <div style={{ display: 'flex', flexDirection: 'column', gap: '16px' }}>
          {!notifications || notifications.length === 0 ? (
            <div className="notif-card" style={{
              background: 'white',
              borderRadius: '24px',
              padding: '80px 40px',
              textAlign: 'center',
              boxShadow: '0 4px 24px rgba(0,0,0,0.08)',
              border: '2px solid #F3F4F6'
            }}>
              <div style={{
                fontSize: '80px',
                marginBottom: '20px',
                opacity: 0.7
              }}>
                ✨
              </div>
              <h3 style={{
                fontSize: '24px',
                fontWeight: '700',
                color: '#6B7280',
                margin: '0 0 8px 0',
                fontFamily: "'DM Sans', sans-serif"
              }}>
                Nessuna notifica da visualizzare
              </h3>
              <p style={{
                fontSize: '16px',
                color: '#9CA3AF',
                margin: 0,
                fontWeight: '500'
              }}>
                Sei tutto aggiornato! 🎉
              </p>
            </div>
          ) : (
            notifications.map((notif) => {
              const config = getTypeConfig(notif.type);
              const isUnread = !notif.isRead;

              return (
                <div
                  key={notif.id}
                  className={`notif-card ${isUnread ? 'unread-pulse' : ''}`}
                  style={{
                    background: isUnread
                      ? 'linear-gradient(135deg, #FFFFFF 0%, #EEF2FF 100%)'
                      : 'white',
                    borderRadius: '24px',
                    padding: '28px',
                    boxShadow: isUnread
                      ? '0 8px 32px rgba(102, 126, 234, 0.15)'
                      : '0 4px 24px rgba(0,0,0,0.08)',
                    border: isUnread
                      ? '3px solid rgba(102, 126, 234, 0.3)'
                      : '2px solid #F3F4F6',
                    position: 'relative',
                    overflow: 'hidden'
                  }}
                >
                  {/* Priority Indicator Stripe */}
                  {isUnread && (
                    <div style={{
                      position: 'absolute',
                      left: 0,
                      top: 0,
                      bottom: 0,
                      width: '6px',
                      background: `linear-gradient(to bottom, ${config.color}, ${config.color}88)`
                    }}></div>
                  )}

                  <div style={{
                    display: 'flex',
                    gap: '20px',
                    marginLeft: isUnread ? '10px' : '0'
                  }}>
                    {/* Icon */}
                    <div style={{
                      width: '64px',
                      height: '64px',
                      borderRadius: '18px',
                      background: config.bg,
                      display: 'flex',
                      alignItems: 'center',
                      justifyContent: 'center',
                      fontSize: '32px',
                      flexShrink: 0,
                      border: `3px solid ${config.color}40`,
                      boxShadow: `0 4px 16px ${config.color}30`
                    }}>
                      {config.icon}
                    </div>

                    {/* Content */}
                    <div style={{ flex: 1, minWidth: 0 }}>
                      {/* Header Row */}
                      <div style={{
                        display: 'flex',
                        alignItems: 'flex-start',
                        justifyContent: 'space-between',
                        gap: '16px',
                        marginBottom: '12px'
                      }}>
                        <h3 style={{
                          fontWeight: isUnread ? '800' : '700',
                          fontSize: '20px',
                          color: '#1F2937',
                          margin: 0,
                          flex: 1,
                          fontFamily: "'DM Sans', sans-serif",
                          lineHeight: 1.3
                        }}>
                          {notif.title}
                        </h3>
                        <span style={{
                          padding: '6px 14px',
                          background: config.bg,
                          color: config.color,
                          fontSize: '12px',
                          fontWeight: '800',
                          borderRadius: '10px',
                          whiteSpace: 'nowrap',
                          border: `2px solid ${config.color}50`,
                          fontFamily: "'Space Mono', monospace",
                          letterSpacing: '0.5px'
                        }}>
                          {config.label}
                        </span>
                      </div>

                      {/* Message */}
                      <p style={{
                        fontSize: '16px',
                        color: '#4B5563',
                        lineHeight: 1.6,
                        margin: '0 0 16px 0',
                        fontWeight: '500'
                      }}>
                        {notif.message}
                      </p>

                      {/* Footer: Time and Actions */}
                      <div style={{
                        display: 'flex',
                        alignItems: 'center',
                        justifyContent: 'space-between',
                        flexWrap: 'wrap',
                        gap: '16px',
                        paddingTop: '16px',
                        borderTop: '2px solid #F3F4F6'
                      }}>
                        <div style={{
                          display: 'flex',
                          alignItems: 'center',
                          gap: '8px',
                          fontSize: '14px',
                          color: '#9CA3AF',
                          fontWeight: '600',
                          fontFamily: "'Space Mono', monospace"
                        }}>
                          <span style={{ fontSize: '16px' }}>🕐</span>
                          {new Date(notif.createdAt).toLocaleString('it-IT', {
                            day: '2-digit',
                            month: 'long',
                            year: 'numeric',
                            hour: '2-digit',
                            minute: '2-digit'
                          })}
                        </div>

                        {/* Actions */}
                        <div style={{
                          display: 'flex',
                          alignItems: 'center',
                          gap: '12px'
                        }}>
                          {isUnread && (
                            <button
                              onClick={() => handleMarkAsRead(notif.id)}
                              className="action-btn"
                              style={{
                                padding: '10px 20px',
                                background: 'linear-gradient(135deg, #667EEA 0%, #764BA2 100%)',
                                color: 'white',
                                border: 'none',
                                borderRadius: '12px',
                                fontWeight: '700',
                                fontSize: '13px',
                                cursor: 'pointer',
                                fontFamily: "'DM Sans', sans-serif",
                                boxShadow: '0 4px 12px rgba(102, 126, 234, 0.3)'
                              }}
                            >
                              ✓ Segna come letta
                            </button>
                          )}
                          <button
                            onClick={() => handleDelete(notif.id)}
                            className="action-btn"
                            style={{
                              padding: '10px 20px',
                              background: 'linear-gradient(135deg, #E63946 0%, #DC2626 100%)',
                              color: 'white',
                              border: 'none',
                              borderRadius: '12px',
                              fontWeight: '700',
                              fontSize: '13px',
                              cursor: 'pointer',
                              fontFamily: "'DM Sans', sans-serif",
                              boxShadow: '0 4px 12px rgba(230, 57, 70, 0.3)'
                            }}
                          >
                            🗑 Elimina
                          </button>
                        </div>
                      </div>
                    </div>
                  </div>
                </div>
              );
            })
          )}
        </div>
      </div>
    </div>
  );
};

export default Notifications;
