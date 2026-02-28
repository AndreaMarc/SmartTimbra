import React, { useMemo } from 'react';
import './MapView.css';

function MapView({ data }) {
  // Group employees by site
  const siteGroups = useMemo(() => {
    if (!data) return [];

    const allEmployees = [
      ...(data.presentEmployees || []),
      ...(data.absentEmployees || [])
    ];

    const sites = {};
    allEmployees.forEach(emp => {
      const siteId = emp.primarySiteId || 0;
      const siteName = emp.primarySiteName || 'Non Assegnato';

      if (!sites[siteId]) {
        sites[siteId] = {
          id: siteId,
          name: siteName,
          total: 0,
          present: 0,
          absent: 0,
          employees: []
        };
      }

      sites[siteId].total++;
      sites[siteId].employees.push(emp);

      if (emp.isPresent) {
        sites[siteId].present++;
      } else {
        sites[siteId].absent++;
      }
    });

    return Object.values(sites);
  }, [data]);

  if (!data) {
    return (
      <div className="map-view">
        <div className="map-loading">Caricamento...</div>
      </div>
    );
  }

  if (siteGroups.length === 0) {
    return (
      <div className="map-view">
        <div className="map-empty">
          <p>Nessun dato disponibile</p>
        </div>
      </div>
    );
  }

  return (
    <div className="map-view">
      <div className="map-info">
        <div className="map-icon">🗺️</div>
        <div className="map-description">
          <h3>Vista Sedi</h3>
          <p>Presenze organizzate per sede/cantiere</p>
          <small className="map-upgrade-note">
            💡 Aggiorna a Google Maps API per mappa interattiva
          </small>
        </div>
      </div>

      <div className="sites-grid">
        {siteGroups.map(site => {
          const presencePercent = ((site.present / site.total) * 100).toFixed(0);
          const isGood = presencePercent >= 80;

          return (
            <div
              key={site.id}
              className={`site-card ${isGood ? 'good' : 'low'}`}
            >
              <div className="site-card-header">
                <div className="site-icon">📍</div>
                <div className="site-info">
                  <h4>{site.name}</h4>
                  <div className="site-stats-inline">
                    <span className="stat-present">{site.present} presenti</span>
                    <span className="stat-separator">•</span>
                    <span className="stat-absent">{site.absent} assenti</span>
                  </div>
                </div>
              </div>

              <div className="site-card-body">
                <div className="presence-bar">
                  <div
                    className="presence-fill"
                    style={{
                      width: `${presencePercent}%`,
                      backgroundColor: isGood ? '#10b981' : '#f59e0b'
                    }}
                  />
                </div>

                <div className="site-percentage">
                  <span className="percentage-value">{presencePercent}%</span>
                  <span className="percentage-label">Presenza</span>
                </div>

                <div className="site-employee-list">
                  <div className="employee-list-header">
                    <span>👥 Dipendenti ({site.total})</span>
                  </div>
                  <div className="employee-list-scrollable">
                    {site.employees.map(emp => (
                      <div
                        key={emp.userId}
                        className={`employee-list-item ${emp.isPresent ? 'present' : 'absent'}`}
                      >
                        <span className="employee-status-dot"></span>
                        <span className="employee-name">{emp.fullName}</span>
                        {emp.entryTime && (
                          <span className="employee-time">
                            {new Date(emp.entryTime).toLocaleTimeString('it-IT', {
                              hour: '2-digit',
                              minute: '2-digit'
                            })}
                          </span>
                        )}
                      </div>
                    ))}
                  </div>
                </div>
              </div>
            </div>
          );
        })}
      </div>
    </div>
  );
}

export default MapView;
