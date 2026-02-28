/**
 * Export Utilities
 * Functions for exporting dashboard data to various formats
 */

/**
 * Export attendance data to CSV
 * @param {Object} data - Dashboard data with present/absent employees
 * @param {string} filename - Name of the file to download
 */
export const exportToCSV = (data, filename = 'presenze.csv') => {
  if (!data) return;

  // Prepare CSV rows
  const rows = [];

  // Header
  rows.push(['Nome', 'Cognome', 'Dipartimento', 'Sede', 'Stato', 'Ora Entrata'].join(','));

  // Present employees
  data.presentEmployees?.forEach(emp => {
    const entryTime = emp.entryTime
      ? new Date(emp.entryTime).toLocaleTimeString('it-IT', { hour: '2-digit', minute: '2-digit' })
      : '-';

    rows.push([
      `"${emp.firstName}"`,
      `"${emp.lastName}"`,
      `"${emp.departmentName || '-'}"`,
      `"${emp.primarySiteName || '-'}"`,
      'Presente',
      entryTime
    ].join(','));
  });

  // Absent employees
  data.absentEmployees?.forEach(emp => {
    rows.push([
      `"${emp.firstName}"`,
      `"${emp.lastName}"`,
      `"${emp.departmentName || '-'}"`,
      `"${emp.primarySiteName || '-'}"`,
      'Assente',
      '-'
    ].join(','));
  });

  // Create CSV string
  const csvContent = rows.join('\n');

  // Create blob and download
  const blob = new Blob(['\uFEFF' + csvContent], { type: 'text/csv;charset=utf-8;' });
  const link = document.createElement('a');
  const url = URL.createObjectURL(blob);

  link.setAttribute('href', url);
  link.setAttribute('download', filename);
  link.style.visibility = 'hidden';

  document.body.appendChild(link);
  link.click();
  document.body.removeChild(link);
};

/**
 * Export current dashboard view as PDF (uses print)
 */
export const exportToPDF = () => {
  window.print();
};

/**
 * Export department summary to CSV
 * @param {Array} departments - Array of department data
 * @param {string} filename - Name of the file to download
 */
export const exportDepartmentSummary = (departments, filename = 'riepilogo_dipartimenti.csv') => {
  if (!departments || departments.length === 0) return;

  // Prepare CSV rows
  const rows = [];

  // Header
  rows.push(['Dipartimento', 'Totale', 'Presenti', 'Assenti', 'Percentuale Presenza'].join(','));

  // Department rows
  departments.forEach(dept => {
    const presencePercent = ((dept.present / dept.total) * 100).toFixed(1);

    rows.push([
      `"${dept.name}"`,
      dept.total,
      dept.present,
      dept.absent,
      `${presencePercent}%`
    ].join(','));
  });

  // Add summary row
  const totals = departments.reduce((acc, dept) => ({
    total: acc.total + dept.total,
    present: acc.present + dept.present,
    absent: acc.absent + dept.absent
  }), { total: 0, present: 0, absent: 0 });

  const overallPercent = ((totals.present / totals.total) * 100).toFixed(1);

  rows.push(''); // Empty row
  rows.push([
    '"TOTALE"',
    totals.total,
    totals.present,
    totals.absent,
    `${overallPercent}%`
  ].join(','));

  // Create CSV string
  const csvContent = rows.join('\n');

  // Create blob and download
  const blob = new Blob(['\uFEFF' + csvContent], { type: 'text/csv;charset=utf-8;' });
  const link = document.createElement('a');
  const url = URL.createObjectURL(blob);

  link.setAttribute('href', url);
  link.setAttribute('download', filename);
  link.style.visibility = 'hidden';

  document.body.appendChild(link);
  link.click();
  document.body.removeChild(link);
};

/**
 * Format current date for filename
 * @returns {string} Formatted date string (YYYY-MM-DD)
 */
export const getDateForFilename = () => {
  const now = new Date();
  const year = now.getFullYear();
  const month = String(now.getMonth() + 1).padStart(2, '0');
  const day = String(now.getDate()).padStart(2, '0');
  return `${year}-${month}-${day}`;
};
