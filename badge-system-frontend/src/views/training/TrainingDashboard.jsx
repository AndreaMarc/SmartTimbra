import { useState, useEffect } from 'react';
import { trainingService } from '../../services/trainingService';

const TrainingDashboard = () => {
  const [courses, setCourses] = useState([]);
  const [trainings, setTrainings] = useState([]);
  const [myEnrollments, setMyEnrollments] = useState([]);
  const [mySkills, setMySkills] = useState([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState(null);
  const [activeTab, setActiveTab] = useState('courses');

  useEffect(() => {
    loadData();
  }, []);

  const loadData = async () => {
    try {
      setLoading(true);
      const [coursesData, trainingsData, enrollmentsData, skillsData] = await Promise.all([
        trainingService.getAllCourses(),
        trainingService.getAllTrainings(),
        trainingService.getMyEnrollments(),
        trainingService.getMySkills()
      ]);
      setCourses(coursesData.filter(c => c.isActive));
      setTrainings(trainingsData);
      setMyEnrollments(enrollmentsData);
      setMySkills(skillsData);
    } catch (err) {
      setError('Errore nel caricamento dei dati');
      console.error(err);
    } finally {
      setLoading(false);
    }
  };

  const handleEnroll = async (trainingId) => {
    try {
      await trainingService.enrollInTraining(trainingId);
      alert('Iscrizione completata con successo!');
      loadData();
    } catch (err) {
      alert('Errore nell\'iscrizione: ' + (err.response?.data || err.message));
    }
  };

  const handleRecordCompletion = async (participantId, isPassed, score) => {
    try {
      await trainingService.recordCompletion(participantId, {
        isPassed,
        score,
        completionDate: new Date().toISOString(),
        issueCertificate: isPassed
      });
      alert('Completamento registrato!');
      loadData();
    } catch (err) {
      alert('Errore nella registrazione: ' + (err.response?.data || err.message));
    }
  };

  if (loading) {
    return (
      <div style={{
        minHeight: '100vh',
        background: 'linear-gradient(135deg, #f5f7fa 0%, #e9ecef 100%)',
        display: 'flex',
        alignItems: 'center',
        justifyContent: 'center',
        fontFamily: "'Inter', sans-serif"
      }}>
        <div style={{ fontSize: '18px', color: '#6B7280', fontWeight: '500' }}>Caricamento...</div>
      </div>
    );
  }

  if (error) {
    return (
      <div style={{
        minHeight: '100vh',
        background: 'linear-gradient(135deg, #f5f7fa 0%, #e9ecef 100%)',
        display: 'flex',
        alignItems: 'center',
        justifyContent: 'center',
        fontFamily: "'Inter', sans-serif"
      }}>
        <div style={{
          padding: '20px 32px',
          background: '#FEE2E2',
          borderRadius: '12px',
          color: '#E63946',
          fontWeight: '600',
          fontSize: '14px',
          border: '2px solid #E63946'
        }}>
          {error}
        </div>
      </div>
    );
  }

  return (
    <div style={{
      minHeight: '100vh',
      background: 'linear-gradient(135deg, #f5f7fa 0%, #e9ecef 100%)',
      fontFamily: "'Inter', -apple-system, BlinkMacSystemFont, sans-serif"
    }}>
      <style>{`
        @import url('https://fonts.googleapis.com/css2?family=IBM+Plex+Sans:wght@400;600;700&family=Inter:wght@400;500;600;700&display=swap');

        @keyframes slideInFromTop {
          from {
            opacity: 0;
            transform: translateY(-20px);
          }
          to {
            opacity: 1;
            transform: translateY(0);
          }
        }

        @keyframes fadeInScale {
          from {
            opacity: 0;
            transform: scale(0.95);
          }
          to {
            opacity: 1;
            transform: scale(1);
          }
        }

        .training-header {
          animation: slideInFromTop 0.6s cubic-bezier(0.16, 1, 0.3, 1);
        }

        .stat-card {
          animation: fadeInScale 0.6s cubic-bezier(0.16, 1, 0.3, 1) backwards;
          transition: all 0.2s ease;
        }

        .stat-card:nth-child(1) { animation-delay: 0.05s; }
        .stat-card:nth-child(2) { animation-delay: 0.1s; }
        .stat-card:nth-child(3) { animation-delay: 0.15s; }
        .stat-card:nth-child(4) { animation-delay: 0.2s; }

        .stat-card:hover {
          transform: translateY(-4px);
          box-shadow: 0 8px 24px rgba(102, 126, 234, 0.15) !important;
        }

        .tab-btn {
          transition: all 0.2s ease;
        }

        .tab-btn:hover {
          background: #F3F4F6;
        }

        .course-card {
          animation: fadeInScale 0.5s cubic-bezier(0.16, 1, 0.3, 1) backwards;
          transition: all 0.2s ease;
        }

        .course-card:hover {
          transform: translateY(-4px);
          box-shadow: 0 8px 24px rgba(0,0,0,0.1) !important;
        }

        .skill-card {
          animation: fadeInScale 0.5s cubic-bezier(0.16, 1, 0.3, 1) backwards;
        }
      `}</style>

      <div style={{ padding: '24px' }}>
        {/* Header */}
        <div className="training-header" style={{ marginBottom: '24px' }}>
          <div style={{ display: 'flex', alignItems: 'center', gap: '16px' }}>
            <div style={{
              width: '48px',
              height: '48px',
              background: 'linear-gradient(135deg, #8B5CF6 0%, #6D28D9 100%)',
              borderRadius: '12px',
              display: 'flex',
              alignItems: 'center',
              justifyContent: 'center',
              fontSize: '24px',
              boxShadow: '0 4px 16px rgba(139, 92, 246, 0.25)',
              border: '2px solid white'
            }}>
              🎓
            </div>
            <div>
              <h1 style={{
                fontFamily: "'IBM Plex Sans', sans-serif",
                fontSize: '28px',
                fontWeight: '700',
                color: '#2D3142',
                letterSpacing: '-0.01em',
                margin: 0,
                lineHeight: 1.1
              }}>
                Formazione e Competenze
              </h1>
              <p style={{
                color: '#6B7280',
                fontSize: '13px',
                margin: '4px 0 0 0',
                fontWeight: '500'
              }}>
                Corsi, Certificazioni e Sviluppo Professionale
              </p>
            </div>
          </div>
        </div>

        {/* KPI Cards */}
        <div style={{
          display: 'grid',
          gridTemplateColumns: 'repeat(auto-fit, minmax(200px, 1fr))',
          gap: '16px',
          marginBottom: '24px'
        }}>
          <div className="stat-card" style={{
            background: 'white',
            borderRadius: '16px',
            padding: '16px',
            border: '2px solid #E5E7EB',
            boxShadow: '0 2px 8px rgba(0,0,0,0.04)',
            cursor: 'default'
          }}>
            <div style={{ display: 'flex', alignItems: 'center', gap: '12px' }}>
              <div style={{
                width: '44px',
                height: '44px',
                background: 'linear-gradient(135deg, #3B82F6 0%, #1D4ED8 100%)',
                borderRadius: '12px',
                display: 'flex',
                alignItems: 'center',
                justifyContent: 'center',
                fontSize: '22px',
                boxShadow: '0 2px 8px rgba(59, 130, 246, 0.25)',
                flexShrink: 0
              }}>
                📚
              </div>
              <div>
                <div style={{
                  fontSize: '26px',
                  fontWeight: '700',
                  fontFamily: "'IBM Plex Sans', sans-serif",
                  color: '#2D3142',
                  lineHeight: 1
                }}>
                  {courses.length}
                </div>
                <div style={{
                  fontSize: '12px',
                  color: '#6B7280',
                  marginTop: '3px',
                  fontWeight: '600'
                }}>
                  Corsi Disponibili
                </div>
              </div>
            </div>
          </div>

          <div className="stat-card" style={{
            background: 'white',
            borderRadius: '16px',
            padding: '16px',
            border: '2px solid #E5E7EB',
            boxShadow: '0 2px 8px rgba(0,0,0,0.04)',
            cursor: 'default'
          }}>
            <div style={{ display: 'flex', alignItems: 'center', gap: '12px' }}>
              <div style={{
                width: '44px',
                height: '44px',
                background: 'linear-gradient(135deg, #F59E0B 0%, #D97706 100%)',
                borderRadius: '12px',
                display: 'flex',
                alignItems: 'center',
                justifyContent: 'center',
                fontSize: '22px',
                boxShadow: '0 2px 8px rgba(245, 158, 11, 0.25)',
                flexShrink: 0
              }}>
                📅
              </div>
              <div>
                <div style={{
                  fontSize: '26px',
                  fontWeight: '700',
                  fontFamily: "'IBM Plex Sans', sans-serif",
                  color: '#2D3142',
                  lineHeight: 1
                }}>
                  {trainings.filter(t => new Date(t.startDate) > new Date()).length}
                </div>
                <div style={{
                  fontSize: '12px',
                  color: '#6B7280',
                  marginTop: '3px',
                  fontWeight: '600'
                }}>
                  Sessioni Programmate
                </div>
              </div>
            </div>
          </div>

          <div className="stat-card" style={{
            background: 'white',
            borderRadius: '16px',
            padding: '16px',
            border: '2px solid #E5E7EB',
            boxShadow: '0 2px 8px rgba(0,0,0,0.04)',
            cursor: 'default'
          }}>
            <div style={{ display: 'flex', alignItems: 'center', gap: '12px' }}>
              <div style={{
                width: '44px',
                height: '44px',
                background: 'linear-gradient(135deg, #4CAF50 0%, #2E7D32 100%)',
                borderRadius: '12px',
                display: 'flex',
                alignItems: 'center',
                justifyContent: 'center',
                fontSize: '22px',
                boxShadow: '0 2px 8px rgba(76, 175, 80, 0.25)',
                flexShrink: 0
              }}>
                ✅
              </div>
              <div>
                <div style={{
                  fontSize: '26px',
                  fontWeight: '700',
                  fontFamily: "'IBM Plex Sans', sans-serif",
                  color: '#2D3142',
                  lineHeight: 1
                }}>
                  {myEnrollments.filter(e => e.status === 'Completed').length}
                </div>
                <div style={{
                  fontSize: '12px',
                  color: '#6B7280',
                  marginTop: '3px',
                  fontWeight: '600'
                }}>
                  Corsi Completati
                </div>
              </div>
            </div>
          </div>

          <div className="stat-card" style={{
            background: 'white',
            borderRadius: '16px',
            padding: '16px',
            border: '2px solid #E5E7EB',
            boxShadow: '0 2px 8px rgba(0,0,0,0.04)',
            cursor: 'default'
          }}>
            <div style={{ display: 'flex', alignItems: 'center', gap: '12px' }}>
              <div style={{
                width: '44px',
                height: '44px',
                background: 'linear-gradient(135deg, #8B5CF6 0%, #6D28D9 100%)',
                borderRadius: '12px',
                display: 'flex',
                alignItems: 'center',
                justifyContent: 'center',
                fontSize: '22px',
                boxShadow: '0 2px 8px rgba(139, 92, 246, 0.25)',
                flexShrink: 0
              }}>
                ⭐
              </div>
              <div>
                <div style={{
                  fontSize: '26px',
                  fontWeight: '700',
                  fontFamily: "'IBM Plex Sans', sans-serif",
                  color: '#2D3142',
                  lineHeight: 1
                }}>
                  {mySkills.length}
                </div>
                <div style={{
                  fontSize: '12px',
                  color: '#6B7280',
                  marginTop: '3px',
                  fontWeight: '600'
                }}>
                  Competenze Acquisite
                </div>
              </div>
            </div>
          </div>
        </div>

        {/* Tabs */}
        <div style={{
          display: 'flex',
          gap: '8px',
          marginBottom: '16px',
          background: 'white',
          padding: '8px',
          borderRadius: '12px',
          border: '2px solid #E5E7EB',
          flexWrap: 'wrap'
        }}>
          <button
            className="tab-btn"
            onClick={() => setActiveTab('courses')}
            style={{
              padding: '8px 16px',
              background: activeTab === 'courses' ? 'linear-gradient(135deg, #667EEA 0%, #764BA2 100%)' : 'transparent',
              color: activeTab === 'courses' ? 'white' : '#6B7280',
              border: 'none',
              borderRadius: '8px',
              fontSize: '13px',
              fontWeight: '600',
              cursor: 'pointer',
              fontFamily: "'Inter', sans-serif"
            }}
          >
            📚 Corsi
          </button>
          <button
            className="tab-btn"
            onClick={() => setActiveTab('trainings')}
            style={{
              padding: '8px 16px',
              background: activeTab === 'trainings' ? 'linear-gradient(135deg, #667EEA 0%, #764BA2 100%)' : 'transparent',
              color: activeTab === 'trainings' ? 'white' : '#6B7280',
              border: 'none',
              borderRadius: '8px',
              fontSize: '13px',
              fontWeight: '600',
              cursor: 'pointer',
              fontFamily: "'Inter', sans-serif"
            }}
          >
            📅 Sessioni
          </button>
          <button
            className="tab-btn"
            onClick={() => setActiveTab('myEnrollments')}
            style={{
              padding: '8px 16px',
              background: activeTab === 'myEnrollments' ? 'linear-gradient(135deg, #667EEA 0%, #764BA2 100%)' : 'transparent',
              color: activeTab === 'myEnrollments' ? 'white' : '#6B7280',
              border: 'none',
              borderRadius: '8px',
              fontSize: '13px',
              fontWeight: '600',
              cursor: 'pointer',
              fontFamily: "'Inter', sans-serif"
            }}
          >
            🎯 Le Mie Iscrizioni
          </button>
          <button
            className="tab-btn"
            onClick={() => setActiveTab('skills')}
            style={{
              padding: '8px 16px',
              background: activeTab === 'skills' ? 'linear-gradient(135deg, #667EEA 0%, #764BA2 100%)' : 'transparent',
              color: activeTab === 'skills' ? 'white' : '#6B7280',
              border: 'none',
              borderRadius: '8px',
              fontSize: '13px',
              fontWeight: '600',
              cursor: 'pointer',
              fontFamily: "'Inter', sans-serif"
            }}
          >
            ⭐ Competenze
          </button>
        </div>

        {/* Courses Tab */}
        {activeTab === 'courses' && (
          <div style={{
            background: 'white',
            borderRadius: '16px',
            padding: '20px',
            border: '2px solid #E5E7EB',
            boxShadow: '0 2px 8px rgba(0,0,0,0.04)'
          }}>
            <h2 style={{
              fontSize: '18px',
              fontWeight: '700',
              color: '#2D3142',
              margin: '0 0 16px 0',
              fontFamily: "'IBM Plex Sans', sans-serif",
              display: 'flex',
              alignItems: 'center',
              gap: '8px'
            }}>
              <span style={{ fontSize: '20px' }}>📖</span>
              Catalogo Corsi
            </h2>
            <div style={{
              display: 'grid',
              gridTemplateColumns: 'repeat(auto-fill, minmax(280px, 1fr))',
              gap: '16px'
            }}>
              {courses.map((course, idx) => (
                <div
                  key={course.id}
                  className="course-card"
                  style={{
                    background: 'linear-gradient(135deg, #F9FAFB 0%, #FFFFFF 100%)',
                    borderRadius: '12px',
                    padding: '16px',
                    border: '2px solid #E5E7EB',
                    boxShadow: '0 2px 8px rgba(0,0,0,0.04)',
                    animationDelay: `${idx * 0.05}s`
                  }}
                >
                  <div style={{
                    display: 'flex',
                    justifyContent: 'space-between',
                    alignItems: 'flex-start',
                    marginBottom: '12px'
                  }}>
                    <h3 style={{
                      fontSize: '15px',
                      fontWeight: '700',
                      color: '#2D3142',
                      margin: 0,
                      fontFamily: "'IBM Plex Sans', sans-serif",
                      flex: 1
                    }}>
                      {course.name}
                    </h3>
                    <span style={{
                      padding: '4px 8px',
                      background: '#EEF2FF',
                      color: '#5568D3',
                      fontSize: '10px',
                      fontWeight: '700',
                      borderRadius: '6px',
                      border: '1px solid #667EEA',
                      marginLeft: '8px',
                      whiteSpace: 'nowrap'
                    }}>
                      {course.category}
                    </span>
                  </div>
                  <p style={{
                    fontSize: '12px',
                    color: '#6B7280',
                    lineHeight: '1.5',
                    margin: '0 0 12px 0'
                  }}>
                    {course.description}
                  </p>
                  <div style={{
                    display: 'flex',
                    alignItems: 'center',
                    gap: '12px',
                    fontSize: '11px',
                    color: '#9CA3AF',
                    fontWeight: '600'
                  }}>
                    <span>⏱️ {course.durationHours}h</span>
                    {course.providesCertification && (
                      <span style={{
                        padding: '3px 8px',
                        background: '#FEF3C7',
                        color: '#D97706',
                        borderRadius: '6px',
                        border: '1px solid #F59E0B'
                      }}>
                        🏆 Certificato
                      </span>
                    )}
                  </div>
                </div>
              ))}
            </div>
          </div>
        )}

        {/* Trainings Tab */}
        {activeTab === 'trainings' && (
          <div style={{
            background: 'white',
            borderRadius: '16px',
            padding: '20px',
            border: '2px solid #E5E7EB',
            boxShadow: '0 2px 8px rgba(0,0,0,0.04)'
          }}>
            <h2 style={{
              fontSize: '18px',
              fontWeight: '700',
              color: '#2D3142',
              margin: '0 0 16px 0',
              fontFamily: "'IBM Plex Sans', sans-serif",
              display: 'flex',
              alignItems: 'center',
              gap: '8px'
            }}>
              <span style={{ fontSize: '20px' }}>📅</span>
              Sessioni Formative
            </h2>
            <div style={{ overflowX: 'auto' }}>
              <table style={{
                width: '100%',
                borderCollapse: 'separate',
                borderSpacing: 0
              }}>
                <thead>
                  <tr style={{ background: '#F9FAFB' }}>
                    {['Corso', 'Docente', 'Inizio', 'Fine', 'Luogo', 'Posti', 'Azioni'].map((header, idx) => (
                      <th key={idx} style={{
                        padding: '10px 12px',
                        textAlign: 'left',
                        fontSize: '12px',
                        fontWeight: '700',
                        color: '#6B7280',
                        borderBottom: '2px solid #E5E7EB',
                        fontFamily: "'Inter', sans-serif"
                      }}>
                        {header}
                      </th>
                    ))}
                  </tr>
                </thead>
                <tbody>
                  {trainings.map(training => {
                    const enrolled = myEnrollments.some(e => e.trainingId === training.id);
                    const isFull = training.currentParticipants >= training.maxParticipants;

                    return (
                      <tr
                        key={training.id}
                        style={{
                          borderBottom: '1px solid #F3F4F6',
                          transition: 'background 0.2s'
                        }}
                        onMouseEnter={(e) => e.currentTarget.style.background = '#F9FAFB'}
                        onMouseLeave={(e) => e.currentTarget.style.background = 'transparent'}
                      >
                        <td style={{
                          padding: '12px',
                          fontSize: '13px',
                          fontWeight: '600',
                          color: '#2D3142'
                        }}>
                          {training.courseName}
                        </td>
                        <td style={{
                          padding: '12px',
                          fontSize: '13px',
                          color: '#6B7280'
                        }}>
                          {training.instructorName || '-'}
                        </td>
                        <td style={{
                          padding: '12px',
                          fontSize: '13px',
                          color: '#6B7280'
                        }}>
                          {new Date(training.startDate).toLocaleDateString('it-IT')}
                        </td>
                        <td style={{
                          padding: '12px',
                          fontSize: '13px',
                          color: '#6B7280'
                        }}>
                          {new Date(training.endDate).toLocaleDateString('it-IT')}
                        </td>
                        <td style={{
                          padding: '12px',
                          fontSize: '13px',
                          color: '#6B7280'
                        }}>
                          {training.location || 'Online'}
                        </td>
                        <td style={{ padding: '12px' }}>
                          <span style={{
                            padding: '4px 10px',
                            background: isFull ? '#FEE2E2' : '#D1FAE5',
                            color: isFull ? '#991B1B' : '#065F46',
                            fontSize: '11px',
                            fontWeight: '700',
                            borderRadius: '6px',
                            border: `2px solid ${isFull ? '#E63946' : '#4CAF50'}`
                          }}>
                            {training.currentParticipants}/{training.maxParticipants}
                          </span>
                        </td>
                        <td style={{ padding: '12px' }}>
                          {!enrolled && !isFull && (
                            <button
                              onClick={() => handleEnroll(training.id)}
                              style={{
                                padding: '6px 12px',
                                background: 'linear-gradient(135deg, #4CAF50 0%, #2E7D32 100%)',
                                color: 'white',
                                border: 'none',
                                borderRadius: '6px',
                                fontSize: '11px',
                                fontWeight: '600',
                                cursor: 'pointer',
                                transition: 'all 0.2s'
                              }}
                              onMouseEnter={(e) => e.target.style.transform = 'translateY(-2px)'}
                              onMouseLeave={(e) => e.target.style.transform = 'translateY(0)'}
                            >
                              ✓ Iscriviti
                            </button>
                          )}
                          {enrolled && (
                            <span style={{
                              padding: '4px 10px',
                              background: '#DBEAFE',
                              color: '#1D4ED8',
                              fontSize: '11px',
                              fontWeight: '700',
                              borderRadius: '6px',
                              border: '2px solid #3B82F6'
                            }}>
                              Iscritto
                            </span>
                          )}
                          {isFull && !enrolled && (
                            <span style={{
                              padding: '4px 10px',
                              background: '#F3F4F6',
                              color: '#6B7280',
                              fontSize: '11px',
                              fontWeight: '700',
                              borderRadius: '6px',
                              border: '2px solid #9CA3AF'
                            }}>
                              Completo
                            </span>
                          )}
                        </td>
                      </tr>
                    );
                  })}
                </tbody>
              </table>
            </div>
          </div>
        )}

        {/* My Enrollments Tab */}
        {activeTab === 'myEnrollments' && (
          <div style={{
            background: 'white',
            borderRadius: '16px',
            padding: '20px',
            border: '2px solid #E5E7EB',
            boxShadow: '0 2px 8px rgba(0,0,0,0.04)'
          }}>
            <h2 style={{
              fontSize: '18px',
              fontWeight: '700',
              color: '#2D3142',
              margin: '0 0 16px 0',
              fontFamily: "'IBM Plex Sans', sans-serif",
              display: 'flex',
              alignItems: 'center',
              gap: '8px'
            }}>
              <span style={{ fontSize: '20px' }}>🎯</span>
              Le Mie Iscrizioni
            </h2>
            <div style={{ overflowX: 'auto' }}>
              <table style={{
                width: '100%',
                borderCollapse: 'separate',
                borderSpacing: 0
              }}>
                <thead>
                  <tr style={{ background: '#F9FAFB' }}>
                    {['Corso', 'Inizio', 'Stato', 'Completamento', 'Punteggio', 'Certificato', 'Azioni'].map((header, idx) => (
                      <th key={idx} style={{
                        padding: '10px 12px',
                        textAlign: 'left',
                        fontSize: '12px',
                        fontWeight: '700',
                        color: '#6B7280',
                        borderBottom: '2px solid #E5E7EB',
                        fontFamily: "'Inter', sans-serif"
                      }}>
                        {header}
                      </th>
                    ))}
                  </tr>
                </thead>
                <tbody>
                  {myEnrollments.map(enrollment => (
                    <tr
                      key={enrollment.id}
                      style={{
                        borderBottom: '1px solid #F3F4F6',
                        transition: 'background 0.2s'
                      }}
                      onMouseEnter={(e) => e.currentTarget.style.background = '#F9FAFB'}
                      onMouseLeave={(e) => e.currentTarget.style.background = 'transparent'}
                    >
                      <td style={{
                        padding: '12px',
                        fontSize: '13px',
                        fontWeight: '600',
                        color: '#2D3142'
                      }}>
                        {enrollment.courseName}
                      </td>
                      <td style={{
                        padding: '12px',
                        fontSize: '13px',
                        color: '#6B7280'
                      }}>
                        {new Date(enrollment.trainingStartDate).toLocaleDateString('it-IT')}
                      </td>
                      <td style={{ padding: '12px' }}>
                        <span style={{
                          padding: '4px 10px',
                          background: enrollment.status === 'Completed' ? '#D1FAE5' :
                                     enrollment.status === 'Enrolled' ? '#DBEAFE' : '#F3F4F6',
                          color: enrollment.status === 'Completed' ? '#065F46' :
                                enrollment.status === 'Enrolled' ? '#1D4ED8' : '#6B7280',
                          fontSize: '11px',
                          fontWeight: '700',
                          borderRadius: '6px',
                          border: `2px solid ${
                            enrollment.status === 'Completed' ? '#4CAF50' :
                            enrollment.status === 'Enrolled' ? '#3B82F6' : '#9CA3AF'
                          }`
                        }}>
                          {enrollment.status}
                        </span>
                      </td>
                      <td style={{
                        padding: '12px',
                        fontSize: '13px',
                        color: '#6B7280'
                      }}>
                        {enrollment.completionDate
                          ? new Date(enrollment.completionDate).toLocaleDateString('it-IT')
                          : '-'}
                      </td>
                      <td style={{
                        padding: '12px',
                        fontSize: '13px',
                        fontWeight: '600',
                        color: '#2D3142'
                      }}>
                        {enrollment.finalScore || '-'}
                      </td>
                      <td style={{
                        padding: '12px',
                        fontSize: '11px'
                      }}>
                        {enrollment.certificateIssued ? (
                          <span style={{
                            padding: '4px 10px',
                            background: '#FEF3C7',
                            color: '#D97706',
                            fontWeight: '700',
                            borderRadius: '6px',
                            border: '2px solid #F59E0B'
                          }}>
                            🏆 {enrollment.certificateNumber}
                          </span>
                        ) : '-'}
                      </td>
                      <td style={{ padding: '12px' }}>
                        {enrollment.status === 'Enrolled' && (
                          <button
                            onClick={() => {
                              const score = prompt('Punteggio (0-100):');
                              const passed = score && parseFloat(score) >= 60;
                              handleRecordCompletion(enrollment.id, passed, parseFloat(score));
                            }}
                            style={{
                              padding: '6px 12px',
                              background: 'linear-gradient(135deg, #8B5CF6 0%, #6D28D9 100%)',
                              color: 'white',
                              border: 'none',
                              borderRadius: '6px',
                              fontSize: '11px',
                              fontWeight: '600',
                              cursor: 'pointer',
                              transition: 'all 0.2s'
                            }}
                            onMouseEnter={(e) => e.target.style.transform = 'translateY(-2px)'}
                            onMouseLeave={(e) => e.target.style.transform = 'translateY(0)'}
                          >
                            ✓ Completa
                          </button>
                        )}
                      </td>
                    </tr>
                  ))}
                </tbody>
              </table>
            </div>
          </div>
        )}

        {/* Skills Tab */}
        {activeTab === 'skills' && (
          <div style={{
            background: 'white',
            borderRadius: '16px',
            padding: '20px',
            border: '2px solid #E5E7EB',
            boxShadow: '0 2px 8px rgba(0,0,0,0.04)'
          }}>
            <h2 style={{
              fontSize: '18px',
              fontWeight: '700',
              color: '#2D3142',
              margin: '0 0 16px 0',
              fontFamily: "'IBM Plex Sans', sans-serif",
              display: 'flex',
              alignItems: 'center',
              gap: '8px'
            }}>
              <span style={{ fontSize: '20px' }}>⭐</span>
              Le Mie Competenze
            </h2>
            <div style={{
              display: 'grid',
              gridTemplateColumns: 'repeat(auto-fill, minmax(250px, 1fr))',
              gap: '16px'
            }}>
              {mySkills.map((skill, idx) => {
                const proficiencyPercent =
                  skill.proficiencyLevel === 'Beginner' ? 25 :
                  skill.proficiencyLevel === 'Intermediate' ? 50 :
                  skill.proficiencyLevel === 'Advanced' ? 75 :
                  skill.proficiencyLevel === 'Expert' ? 100 : 0;

                return (
                  <div
                    key={skill.id}
                    className="skill-card"
                    style={{
                      background: 'linear-gradient(135deg, #F9FAFB 0%, #FFFFFF 100%)',
                      borderRadius: '12px',
                      padding: '16px',
                      border: '2px solid #E5E7EB',
                      boxShadow: '0 2px 8px rgba(0,0,0,0.04)',
                      animationDelay: `${idx * 0.05}s`
                    }}
                  >
                    <div style={{
                      display: 'flex',
                      justifyContent: 'space-between',
                      alignItems: 'flex-start',
                      marginBottom: '12px'
                    }}>
                      <h3 style={{
                        fontSize: '15px',
                        fontWeight: '700',
                        color: '#2D3142',
                        margin: 0,
                        fontFamily: "'IBM Plex Sans', sans-serif",
                        flex: 1
                      }}>
                        {skill.skillName}
                      </h3>
                      <span style={{
                        padding: '4px 8px',
                        background: proficiencyPercent === 100 ? '#FEF3C7' :
                                   proficiencyPercent >= 75 ? '#D1FAE5' :
                                   proficiencyPercent >= 50 ? '#DBEAFE' : '#FEE2E2',
                        color: proficiencyPercent === 100 ? '#D97706' :
                              proficiencyPercent >= 75 ? '#065F46' :
                              proficiencyPercent >= 50 ? '#1D4ED8' : '#991B1B',
                        fontSize: '10px',
                        fontWeight: '700',
                        borderRadius: '6px',
                        marginLeft: '8px',
                        whiteSpace: 'nowrap',
                        border: `1px solid ${
                          proficiencyPercent === 100 ? '#F59E0B' :
                          proficiencyPercent >= 75 ? '#4CAF50' :
                          proficiencyPercent >= 50 ? '#3B82F6' : '#E63946'
                        }`
                      }}>
                        {skill.proficiencyLevel}
                      </span>
                    </div>

                    <div style={{
                      background: '#F3F4F6',
                      borderRadius: '8px',
                      height: '8px',
                      overflow: 'hidden',
                      marginBottom: '12px'
                    }}>
                      <div style={{
                        width: `${proficiencyPercent}%`,
                        height: '100%',
                        background: `linear-gradient(90deg, ${
                          proficiencyPercent === 100 ? '#F59E0B, #D97706' :
                          proficiencyPercent >= 75 ? '#4CAF50, #2E7D32' :
                          proficiencyPercent >= 50 ? '#3B82F6, #1D4ED8' : '#E63946, #C5303C'
                        })`,
                        borderRadius: '8px',
                        transition: 'width 0.5s ease'
                      }} />
                    </div>

                    <div style={{
                      fontSize: '11px',
                      color: '#6B7280',
                      display: 'flex',
                      flexDirection: 'column',
                      gap: '4px'
                    }}>
                      <div>
                        📅 Acquisita: {new Date(skill.acquiredDate).toLocaleDateString('it-IT')}
                      </div>
                      {skill.expiryDate && (
                        <div>
                          ⏰ Scadenza: {new Date(skill.expiryDate).toLocaleDateString('it-IT')}
                        </div>
                      )}
                    </div>
                  </div>
                );
              })}
            </div>
          </div>
        )}
      </div>
    </div>
  );
};

export default TrainingDashboard;
