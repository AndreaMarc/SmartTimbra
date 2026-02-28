import { useState, useEffect } from 'react';
import { useNavigate } from 'react-router-dom';
import { reportService } from '../../services/reportService';
import styles from './ReportDashboard.module.css';

const ReportDashboard = () => {
  const navigate = useNavigate();
  const [dashboard, setDashboard] = useState(null);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState(null);
  const [reportType, setReportType] = useState('');
  const [reportParams, setReportParams] = useState({
    startDate: '',
    endDate: '',
    departmentId: null,
    userId: null
  });
  const [generatingReport, setGeneratingReport] = useState(false);

  useEffect(() => {
    loadDashboard();
  }, []);

  const loadDashboard = async () => {
    try {
      setLoading(true);
      const data = await reportService.getDashboard();
      setDashboard(data);
    } catch (err) {
      setError('Errore nel caricamento della dashboard');
      console.error(err);
    } finally {
      setLoading(false);
    }
  };

  const handleGenerateReport = async () => {
    if (!reportType || !reportParams.startDate || !reportParams.endDate) {
      alert('Seleziona tipo di report e periodo');
      return;
    }

    try {
      setGeneratingReport(true);
      let reportData;

      switch (reportType) {
        case 'attendance':
          reportData = await reportService.getAttendanceReport(reportParams);
          break;
        case 'leave':
          reportData = await reportService.getLeaveReport(reportParams);
          break;
        case 'project':
          reportData = await reportService.getProjectReport(reportParams);
          break;
        case 'workload':
          reportData = await reportService.getWorkloadReport(reportParams);
          break;
        default:
          throw new Error('Tipo di report non valido');
      }

      console.log('Report generato:', reportData);
      alert('Report generato con successo! Controlla la console per i dati.');
    } catch (err) {
      alert('Errore nella generazione del report: ' + (err.response?.data || err.message));
    } finally {
      setGeneratingReport(false);
    }
  };

  const handleExportReport = async (format) => {
    if (!reportType || !reportParams.startDate || !reportParams.endDate) {
      alert('Genera prima un report');
      return;
    }

    try {
      const exportRequest = {
        reportType,
        format,
        parameters: reportParams,
        includeCharts: true
      };

      const result = await reportService.exportReport(exportRequest);

      // Download file
      const link = document.createElement('a');
      link.href = result.downloadUrl;
      link.download = result.fileName;
      link.click();

      alert('Export completato con successo!');
    } catch (err) {
      alert('Errore nell\'export: ' + (err.response?.data || err.message));
    }
  };

  if (loading) return <div className={styles.loading}>Caricamento...</div>;
  if (error) return <div className={styles.error}>{error}</div>;
  if (!dashboard) return null;

  return (
    <div className={styles.dashboard}>
      <div className={styles.header}>
        <h1>📊 Reportistica e Business Intelligence</h1>
      </div>

      {/* Executive Dashboard KPIs */}
      <div className={styles.section}>
        <h2>Dashboard Esecutiva</h2>
        <div className={styles.kpiGrid}>
          <div className={styles.kpiCard}>
            <div className={styles.kpiIcon}>👥</div>
            <div className={styles.kpiContent}>
              <div className={styles.kpiValue}>{dashboard.attendanceKPIs?.presentToday || 0}</div>
              <div className={styles.kpiLabel}>Presenti Oggi</div>
              <div className={styles.kpiSubtext}>
                su {dashboard.attendanceKPIs?.totalEmployees || 0} dipendenti
              </div>
            </div>
          </div>

          <div className={styles.kpiCard}>
            <div className={styles.kpiIcon}>⏰</div>
            <div className={styles.kpiContent}>
              <div className={styles.kpiValue}>{dashboard.attendanceKPIs?.averageWorkHoursThisMonth?.toFixed(1) || 0}</div>
              <div className={styles.kpiLabel}>Ore Medie/Giorno (Mese)</div>
            </div>
          </div>

          <div
            className={styles.kpiCard}
            onClick={() => navigate('/leave/requests?status=Pending')}
            style={{ cursor: 'pointer' }}
            title="Clicca per visualizzare le richieste ferie in attesa"
          >
            <div className={styles.kpiIcon}>🏖️</div>
            <div className={styles.kpiContent}>
              <div className={styles.kpiValue}>{dashboard.leaveKPIs?.pendingRequestsCount || 0}</div>
              <div className={styles.kpiLabel}>Richieste Ferie in Attesa</div>
            </div>
          </div>

          <div
            className={styles.kpiCard}
            onClick={() => navigate('/projects')}
            style={{ cursor: 'pointer' }}
            title="Clicca per visualizzare i progetti attivi"
          >
            <div className={styles.kpiIcon}>💼</div>
            <div className={styles.kpiContent}>
              <div className={styles.kpiValue}>{dashboard.projectKPIs?.activeProjectsCount || 0}</div>
              <div className={styles.kpiLabel}>Progetti Attivi</div>
            </div>
          </div>

          <div className={styles.kpiCard}>
            <div className={styles.kpiIcon}>💰</div>
            <div className={styles.kpiContent}>
              <div className={styles.kpiValue}>
                €{dashboard.costKPIs?.totalCostThisMonth?.toLocaleString('it-IT') || 0}
              </div>
              <div className={styles.kpiLabel}>Costo Totale (Mese)</div>
            </div>
          </div>

          <div className={styles.kpiCard}>
            <div className={styles.kpiIcon}>⚠️</div>
            <div className={styles.kpiContent}>
              <div className={styles.kpiValue}>{dashboard.projectKPIs?.overBudgetCount || 0}</div>
              <div className={styles.kpiLabel}>Progetti Fuori Budget</div>
            </div>
          </div>
        </div>
      </div>

      {/* Report Generator */}
      <div className={styles.section}>
        <h2>Generatore Report</h2>
        <div className={styles.reportGenerator}>
          <div className={styles.formRow}>
            <div className={styles.formGroup}>
              <label htmlFor="reportType">Tipo di Report</label>
              <select
                id="reportType"
                value={reportType}
                onChange={(e) => setReportType(e.target.value)}
              >
                <option value="">Seleziona...</option>
                <option value="attendance">Report Presenze</option>
                <option value="leave">Report Ferie/Permessi</option>
                <option value="project">Report Progetti</option>
                <option value="workload">Report Carico di Lavoro</option>
              </select>
            </div>

            <div className={styles.formGroup}>
              <label htmlFor="startDate">Data Inizio</label>
              <input
                type="date"
                id="startDate"
                value={reportParams.startDate}
                onChange={(e) => setReportParams(prev => ({ ...prev, startDate: e.target.value }))}
              />
            </div>

            <div className={styles.formGroup}>
              <label htmlFor="endDate">Data Fine</label>
              <input
                type="date"
                id="endDate"
                value={reportParams.endDate}
                onChange={(e) => setReportParams(prev => ({ ...prev, endDate: e.target.value }))}
              />
            </div>
          </div>

          <div className={styles.reportActions}>
            <button
              className={styles.btnGenerate}
              onClick={handleGenerateReport}
              disabled={generatingReport || !reportType || !reportParams.startDate || !reportParams.endDate}
            >
              {generatingReport ? 'Generazione...' : '📊 Genera Report'}
            </button>

            <div className={styles.exportButtons}>
              <button
                className={styles.btnExport}
                onClick={() => handleExportReport('excel')}
                disabled={!reportType}
              >
                📑 Excel
              </button>
              <button
                className={styles.btnExport}
                onClick={() => handleExportReport('pdf')}
                disabled={!reportType}
              >
                📄 PDF
              </button>
              <button
                className={styles.btnExport}
                onClick={() => handleExportReport('csv')}
                disabled={!reportType}
              >
                📋 CSV
              </button>
            </div>
          </div>
        </div>
      </div>

      {/* Department Summaries */}
      {dashboard.departmentSummaries && dashboard.departmentSummaries.length > 0 && (
        <div className={styles.section}>
          <h2>Riepilogo per Dipartimento</h2>
          <div className={styles.tableContainer}>
            <table className={styles.table}>
              <thead>
                <tr>
                  <th>Dipartimento</th>
                  <th>Dipendenti</th>
                  <th>Presenti Oggi</th>
                  <th>Ore Mese</th>
                  <th>Costo Mese</th>
                  <th>Assenze Mese</th>
                </tr>
              </thead>
              <tbody>
                {dashboard.departmentSummaries.map(dept => (
                  <tr key={dept.departmentId}>
                    <td><strong>{dept.departmentName}</strong></td>
                    <td>{dept.employeeCount}</td>
                    <td>
                      <span className={styles.badge} style={{
                        backgroundColor: dept.presentTodayCount === dept.employeeCount ? '#10b981' : '#f59e0b'
                      }}>
                        {dept.presentTodayCount}
                      </span>
                    </td>
                    <td>{dept.totalHoursThisMonth?.toFixed(1) || 0}</td>
                    <td>€{dept.totalCostThisMonth?.toLocaleString('it-IT') || 0}</td>
                    <td>{dept.absentThisMonth || 0}</td>
                  </tr>
                ))}
              </tbody>
            </table>
          </div>
        </div>
      )}

      {/* Attendance Trend */}
      {dashboard.attendanceTrend && dashboard.attendanceTrend.length > 0 && (
        <div className={styles.section}>
          <h2>Trend Presenze (Ultimi 7 Giorni)</h2>
          <div className={styles.chartPlaceholder}>
            <p>Grafico trend presenze - {dashboard.attendanceTrend.length} punti dati</p>
            <div className={styles.trendList}>
              {dashboard.attendanceTrend.slice(0, 7).map((trend, idx) => (
                <div key={idx} className={styles.trendItem}>
                  <span className={styles.trendDate}>
                    {new Date(trend.date).toLocaleDateString('it-IT')}
                  </span>
                  <span className={styles.trendValue}>{trend.value}</span>
                </div>
              ))}
            </div>
          </div>
        </div>
      )}
    </div>
  );
};

export default ReportDashboard;
