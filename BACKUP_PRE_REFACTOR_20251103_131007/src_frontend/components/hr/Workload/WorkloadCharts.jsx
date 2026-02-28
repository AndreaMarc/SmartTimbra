import React, { useState, useEffect } from 'react';
import { useNavigate } from 'react-router-dom';
import {
  BarChart, Bar, LineChart, Line, PieChart, Pie, Cell,
  XAxis, YAxis, CartesianGrid, Tooltip, Legend, ResponsiveContainer
} from 'recharts';
import { hrApi } from '../../../services/hrApi';
import './WorkloadCharts.css';

const COLORS = {
  overworked: '#ef4444',
  balanced: '#10b981',
  underworked: '#f59e0b',
  primary: '#4f46e5',
  secondary: '#8b5cf6'
};

function WorkloadCharts() {
  const navigate = useNavigate();
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState('');
  const [selectedMonth, setSelectedMonth] = useState(new Date().getMonth() + 1);
  const [selectedYear, setSelectedYear] = useState(new Date().getFullYear());
  const [chartsData, setChartsData] = useState(null);

  useEffect(() => {
    loadChartsData();
  }, [selectedMonth, selectedYear]);

  const loadChartsData = async () => {
    try {
      setLoading(true);
      setError('');

      const analysis = await hrApi.workload.getMonthlyAnalysis(selectedMonth, selectedYear);

      if (!analysis || !analysis.employeeWorkloads) {
        throw new Error('Invalid analysis data');
      }

      const employeeWorkloads = analysis.employeeWorkloads;

      // Status Distribution for Pie Chart
      const statusCounts = {
        overworked: employeeWorkloads.filter(e => e.workloadStatus === 'Overworked').length,
        balanced: employeeWorkloads.filter(e => e.workloadStatus === 'Balanced').length,
        underworked: employeeWorkloads.filter(e => e.workloadStatus === 'Underworked').length
      };

      const statusDistribution = [
        { name: 'Sovraccarico', value: statusCounts.overworked, color: COLORS.overworked },
        { name: 'Bilanciato', value: statusCounts.balanced, color: COLORS.balanced },
        { name: 'Sottoutilizzo', value: statusCounts.underworked, color: COLORS.underworked }
      ].filter(item => item.value > 0);

      // Top 10 by Workload for Bar Chart
      const topWorkload = [...employeeWorkloads]
        .sort((a, b) => b.workloadPercentage - a.workloadPercentage)
        .slice(0, 10)
        .map(e => ({
          name: e.employeeName.split(' ')[0], // First name only
          carico: parseFloat(e.workloadPercentage.toFixed(1)),
          fill: e.workloadPercentage >= 110 ? COLORS.overworked :
                e.workloadPercentage >= 90 ? COLORS.balanced :
                e.workloadPercentage >= 70 ? COLORS.underworked : COLORS.primary
        }));

      // Hours Comparison for Bar Chart
      const hoursComparison = employeeWorkloads
        .slice(0, 10)
        .map(e => ({
          name: e.employeeName.split(' ')[0],
          attese: parseFloat(e.expectedHours.toFixed(1)),
          effettive: parseFloat(e.actualHours.toFixed(1)),
          straordinari: parseFloat(e.overtimeHours.toFixed(1))
        }));

      // Department Summary
      const departmentMap = {};
      employeeWorkloads.forEach(e => {
        const dept = e.department || 'Non Assegnato';
        if (!departmentMap[dept]) {
          departmentMap[dept] = {
            count: 0,
            totalWorkload: 0,
            overworked: 0,
            balanced: 0,
            underworked: 0
          };
        }
        departmentMap[dept].count++;
        departmentMap[dept].totalWorkload += e.workloadPercentage;
        if (e.workloadStatus === 'Overworked') departmentMap[dept].overworked++;
        if (e.workloadStatus === 'Balanced') departmentMap[dept].balanced++;
        if (e.workloadStatus === 'Underworked') departmentMap[dept].underworked++;
      });

      const departmentData = Object.keys(departmentMap).map(dept => ({
        name: dept,
        media: parseFloat((departmentMap[dept].totalWorkload / departmentMap[dept].count).toFixed(1)),
        dipendenti: departmentMap[dept].count
      }));

      setChartsData({
        statusDistribution,
        topWorkload,
        hoursComparison,
        departmentData
      });

    } catch (err) {
      console.error('Error loading charts data:', err);
      setError('Errore nel caricamento dei grafici');
    } finally {
      setLoading(false);
    }
  };

  const getMonthName = (month) => {
    const months = [
      'Gennaio', 'Febbraio', 'Marzo', 'Aprile', 'Maggio', 'Giugno',
      'Luglio', 'Agosto', 'Settembre', 'Ottobre', 'Novembre', 'Dicembre'
    ];
    return months[month - 1];
  };

  if (loading) {
    return (
      <div className="workload-charts">
        <div className="loading">Caricamento grafici...</div>
      </div>
    );
  }

  return (
    <div className="workload-charts">
      <div className="charts-header">
        <div className="header-content">
          <h1>Grafici e Trend Carico di Lavoro</h1>
          <p>Visualizza statistiche grafiche e analisi trend</p>
        </div>
        <button className="btn-back" onClick={() => navigate('/hr/workload')}>
          ← Torna alla Dashboard
        </button>
      </div>

      {error && <div className="error-message">{error}</div>}

      {/* Period Selector */}
      <div className="period-selector">
        <label>Seleziona Periodo:</label>
        <div className="period-inputs">
          <select
            value={selectedMonth}
            onChange={(e) => setSelectedMonth(parseInt(e.target.value))}
          >
            {Array.from({ length: 12 }, (_, i) => i + 1).map(month => (
              <option key={month} value={month}>
                {getMonthName(month)}
              </option>
            ))}
          </select>
          <select
            value={selectedYear}
            onChange={(e) => setSelectedYear(parseInt(e.target.value))}
          >
            <option value="2024">2024</option>
            <option value="2025">2025</option>
            <option value="2026">2026</option>
          </select>
        </div>
      </div>

      {chartsData && (
        <div className="charts-grid">
          {/* Status Distribution - Pie Chart */}
          <div className="chart-card">
            <h2>Distribuzione Stato Carico</h2>
            <div className="chart-container">
              <ResponsiveContainer width="100%" height={300}>
                <PieChart>
                  <Pie
                    data={chartsData.statusDistribution}
                    cx="50%"
                    cy="50%"
                    labelLine={false}
                    label={({ name, percent }) => `${name} ${(percent * 100).toFixed(0)}%`}
                    outerRadius={100}
                    fill="#8884d8"
                    dataKey="value"
                  >
                    {chartsData.statusDistribution.map((entry, index) => (
                      <Cell key={`cell-${index}`} fill={entry.color} />
                    ))}
                  </Pie>
                  <Tooltip />
                  <Legend />
                </PieChart>
              </ResponsiveContainer>
            </div>
          </div>

          {/* Top 10 Workload - Bar Chart */}
          <div className="chart-card full-width">
            <h2>Top 10 Dipendenti per Carico di Lavoro</h2>
            <div className="chart-container">
              <ResponsiveContainer width="100%" height={300}>
                <BarChart data={chartsData.topWorkload}>
                  <CartesianGrid strokeDasharray="3 3" />
                  <XAxis dataKey="name" />
                  <YAxis label={{ value: '%', angle: 0, position: 'insideLeft' }} />
                  <Tooltip />
                  <Bar dataKey="carico" fill={COLORS.primary} />
                </BarChart>
              </ResponsiveContainer>
            </div>
          </div>

          {/* Hours Comparison - Bar Chart */}
          <div className="chart-card full-width">
            <h2>Confronto Ore: Attese vs Effettive vs Straordinari</h2>
            <div className="chart-container">
              <ResponsiveContainer width="100%" height={300}>
                <BarChart data={chartsData.hoursComparison}>
                  <CartesianGrid strokeDasharray="3 3" />
                  <XAxis dataKey="name" />
                  <YAxis label={{ value: 'Ore', angle: -90, position: 'insideLeft' }} />
                  <Tooltip />
                  <Legend />
                  <Bar dataKey="attese" fill="#3b82f6" name="Ore Attese" />
                  <Bar dataKey="effettive" fill="#10b981" name="Ore Effettive" />
                  <Bar dataKey="straordinari" fill="#f59e0b" name="Straordinari" />
                </BarChart>
              </ResponsiveContainer>
            </div>
          </div>

          {/* Department Comparison - Line Chart */}
          {chartsData.departmentData.length > 0 && (
            <div className="chart-card full-width">
              <h2>Carico Medio per Dipartimento</h2>
              <div className="chart-container">
                <ResponsiveContainer width="100%" height={300}>
                  <BarChart data={chartsData.departmentData}>
                    <CartesianGrid strokeDasharray="3 3" />
                    <XAxis dataKey="name" />
                    <YAxis yAxisId="left" label={{ value: '%', angle: 0, position: 'insideLeft' }} />
                    <YAxis yAxisId="right" orientation="right" label={{ value: 'N°', angle: 0, position: 'insideRight' }} />
                    <Tooltip />
                    <Legend />
                    <Bar yAxisId="left" dataKey="media" fill={COLORS.secondary} name="Carico Medio %" />
                    <Bar yAxisId="right" dataKey="dipendenti" fill={COLORS.primary} name="N° Dipendenti" />
                  </BarChart>
                </ResponsiveContainer>
              </div>
            </div>
          )}
        </div>
      )}
    </div>
  );
}

export default WorkloadCharts;
