import { useState, useEffect } from 'react';
import { projectService } from '../../services/projectService';
import styles from './ProjectDashboard.module.css';

const ProjectDashboard = () => {
  const [dashboard, setDashboard] = useState(null);
  const [projects, setProjects] = useState([]);
  const [loading, setLoading] = useState(true);

  useEffect(() => {
    loadData();
  }, []);

  const loadData = async () => {
    try {
      setLoading(true);
      const [dashData, projectsData] = await Promise.all([
        projectService.getDashboard(),
        projectService.getAllProjects()
      ]);
      setDashboard(dashData);
      setProjects(projectsData);
    } catch (err) {
      console.error('Error loading data:', err);
    } finally {
      setLoading(false);
    }
  };

  if (loading) return <div className={styles.loading}>Caricamento...</div>;
  if (!dashboard) return null;

  return (
    <div className={styles.dashboard}>
      <div className={styles.header}>
        <h1>💼 Gestione Progetti e Commesse</h1>
        <button className={styles.btnPrimary} onClick={() => window.location.href = '/projects/new'}>
          ➕ Nuovo Progetto
        </button>
      </div>

      {/* KPI Cards */}
      <div className={styles.kpiGrid}>
        <div className={styles.kpiCard}>
          <div className={styles.kpiIcon}>📊</div>
          <div className={styles.kpiContent}>
            <div className={styles.kpiValue}>{dashboard.activeProjectsCount}</div>
            <div className={styles.kpiLabel}>Progetti Attivi</div>
          </div>
        </div>

        <div className={styles.kpiCard}>
          <div className={styles.kpiIcon}>⏰</div>
          <div className={styles.kpiContent}>
            <div className={styles.kpiValue}>{dashboard.totalHoursLoggedThisMonth}</div>
            <div className={styles.kpiLabel}>Ore Registrate (Mese)</div>
          </div>
        </div>

        <div className={styles.kpiCard}>
          <div className={styles.kpiIcon}>💰</div>
          <div className={styles.kpiContent}>
            <div className={styles.kpiValue}>€{dashboard.totalBudget?.toLocaleString('it-IT')}</div>
            <div className={styles.kpiLabel}>Budget Totale</div>
          </div>
        </div>

        <div className={styles.kpiCard}>
          <div className={styles.kpiIcon}>⚠️</div>
          <div className={styles.kpiContent}>
            <div className={styles.kpiValue}>{dashboard.overBudgetCount}</div>
            <div className={styles.kpiLabel}>Progetti Fuori Budget</div>
          </div>
        </div>
      </div>

      {/* Projects List */}
      <div className={styles.section}>
        <h2>Tutti i Progetti</h2>
        <div className={styles.tableContainer}>
          <table className={styles.table}>
            <thead>
              <tr>
                <th>Codice</th>
                <th>Nome</th>
                <th>Cliente</th>
                <th>Stato</th>
                <th>Budget Ore</th>
                <th>Ore Effettive</th>
                <th>Budget €</th>
                <th>Costo Effettivo</th>
                <th>Progresso</th>
              </tr>
            </thead>
            <tbody>
              {projects.map(project => (
                <tr key={project.id} onClick={() => window.location.href = `/projects/${project.id}`}>
                  <td><strong>{project.code}</strong></td>
                  <td>{project.name}</td>
                  <td>{project.clientName || '-'}</td>
                  <td>
                    <span className={`${styles.status} ${styles['status' + project.status]}`}>
                      {project.status}
                    </span>
                  </td>
                  <td>{project.budgetHours || '-'}</td>
                  <td>{project.actualHours}</td>
                  <td>€{project.budgetAmount?.toLocaleString('it-IT') || '-'}</td>
                  <td>€{project.actualCost.toLocaleString('it-IT')}</td>
                  <td>
                    <div className={styles.progressBar}>
                      <div
                        className={styles.progressFill}
                        style={{
                          width: `${Math.min((project.actualHours / (project.budgetHours || 1)) * 100, 100)}%`,
                          backgroundColor: (project.actualHours / (project.budgetHours || 1)) > 1 ? '#ef4444' : '#10b981'
                        }}
                      />
                    </div>
                  </td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>
      </div>
    </div>
  );
};

export default ProjectDashboard;
