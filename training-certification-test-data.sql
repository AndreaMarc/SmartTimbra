-- ============================================================================
-- SMARTTIMBRA - TEST DATA FOR TRAINING AND CERTIFICATION MODULES
-- ============================================================================
-- Database: BadgeSystemDB
-- Created: 2025-12-04
-- Purpose: Comprehensive test data for training/certification dashboards
-- ============================================================================

USE BadgeSystemDB;

-- ============================================================================
-- 1. CERTIFICATION TYPES (CertificationTypes table)
-- ============================================================================
-- Create 10 different certification types covering various categories

INSERT INTO CertificationTypes (Name, Description, Category, RequiresRenewal, ValidityMonths, AlertDaysBeforeExpiry, IsMandatory, IssuingAuthority, RequiresDocument, IsActive, CreatedAt, UpdatedAt)
VALUES
-- Safety Certifications
('Patentino Muletto', 'Abilitazione alla conduzione di carrelli elevatori e muletti. Obbligatorio per operatori di magazzino.', 'Safety', 1, 60, 30, 1, 'INAIL', 1, 1, NOW(), NOW()),
('Corso Sicurezza Base', 'Formazione generale sulla sicurezza nei luoghi di lavoro (D.Lgs. 81/2008)', 'Safety', 1, 60, 45, 1, 'Azienda USL', 1, 1, NOW(), NOW()),
('Corso Sicurezza Specifica Rischio Alto', 'Formazione specifica per lavoratori esposti a rischio alto', 'Safety', 1, 60, 45, 1, 'Organismo Paritetico', 1, 1, NOW(), NOW()),
('Primo Soccorso Aziendale', 'Abilitazione addetto primo soccorso aziendale', 'Safety', 1, 36, 60, 0, 'Croce Rossa Italiana', 1, 1, NOW(), NOW()),
('Antincendio Rischio Medio', 'Corso antincendio per attività a rischio medio', 'Safety', 1, 60, 45, 1, 'Vigili del Fuoco', 1, 1, NOW(), NOW()),

-- Technical Certifications
('Abilitazione PES-PAV', 'Persona Esperta (PES) e Persona Avvertita (PAV) per lavori elettrici', 'Technical', 1, 60, 30, 0, 'CEI 11-27', 1, 1, NOW(), NOW()),
('Saldatore Certificato', 'Certificazione saldatura secondo normativa UNI EN 287-1', 'Technical', 1, 36, 60, 0, 'Istituto Italiano Saldatura', 1, 1, NOW(), NOW()),

-- Professional Certifications
('Certificazione ISO 9001 Lead Auditor', 'Qualifica per condurre audit di sistemi qualità ISO 9001', 'Professional', 1, 36, 90, 0, 'CEPAS', 1, 1, NOW(), NOW()),
('Project Management Professional (PMP)', 'Certificazione internazionale project management', 'Professional', 1, 36, 90, 0, 'PMI', 1, 1, NOW(), NOW()),

-- Medical/Legal
('Visita Medica Idoneità Lavoro', 'Controllo medico periodico per idoneità mansione', 'Medical', 1, 12, 30, 1, 'Medico Competente Aziendale', 1, 1, NOW(), NOW());


-- ============================================================================
-- 2. COURSES (Courses table)
-- ============================================================================
-- Create 15 training courses with realistic Italian content

INSERT INTO Courses (Code, Name, Description, Category, Provider, DeliveryMethod, DurationHours, MaxParticipants, IsRecurring, RecurrenceMonths, CostPerParticipant, Currency, Prerequisites, IsMandatory, TargetAudience, ProvidesCertification, CertificateValidityMonths, IsActive, CreatedAt, UpdatedAt, CreatedByUserId)
VALUES
-- Safety Courses
('SAFE-001', 'Sicurezza sui Luoghi di Lavoro - Formazione Generale', 'Corso base obbligatorio D.Lgs. 81/2008 - 4 ore formazione generale valida per tutti i settori', 'Safety', 'Azienda USL Locale', 'Classroom', 4.0, 25, 1, 60, 80.00, 'EUR', NULL, 1, 'Tutti i dipendenti neo-assunti', 1, 60, 1, NOW(), NOW(), 1),
('SAFE-002', 'Sicurezza Specifica Rischio Alto', 'Formazione specifica 12 ore per lavoratori settore manifatturiero - rischio alto', 'Safety', 'Organismo Paritetico Regionale', 'Blended', 12.0, 20, 1, 60, 200.00, 'EUR', 'Completamento corso SAFE-001', 1, 'Operai produzione, manutentori', 1, 60, 1, NOW(), NOW(), 1),
('SAFE-003', 'Corso Mulettista', 'Abilitazione conduzione carrelli elevatori con patentino - teoria e pratica', 'Safety', 'Centro Formazione Professionale', 'Classroom', 12.0, 12, 0, NULL, 350.00, 'EUR', NULL, 0, 'Operatori magazzino e logistica', 1, 60, 1, NOW(), NOW(), 1),
('SAFE-004', 'Primo Soccorso Aziendale', 'Corso per addetti primo soccorso - 12 ore secondo D.M. 388/2003', 'Safety', 'Croce Rossa Italiana', 'Classroom', 12.0, 15, 1, 36, 180.00, 'EUR', NULL, 0, 'Addetti emergenza designati', 1, 36, 1, NOW(), NOW(), 1),
('SAFE-005', 'Antincendio Rischio Medio', 'Formazione addetti antincendio per attività a rischio medio - 8 ore', 'Safety', 'Vigili del Fuoco', 'Classroom', 8.0, 18, 1, 60, 150.00, 'EUR', NULL, 0, 'Addetti antincendio', 1, 60, 1, NOW(), NOW(), 1),

-- Technical Courses
('TECH-001', 'PES-PAV: Lavori Elettrici in Sicurezza', 'Corso teorico-pratico su rischio elettrico e norma CEI 11-27', 'Technical', 'Ente Formazione Elettrotecnica', 'Classroom', 16.0, 15, 1, 60, 400.00, 'EUR', NULL, 0, 'Elettricisti e manutentori', 1, 60, 1, NOW(), NOW(), 1),
('TECH-002', 'Manutenzione Preventiva Impianti Industriali', 'Tecniche di manutenzione programmata e diagnostica predittiva', 'Technical', 'Internal', 'On-the-job', 24.0, 10, 0, NULL, 0.00, 'EUR', 'Esperienza base in manutenzione', 0, 'Manutentori meccanici', 0, NULL, 1, NOW(), NOW(), 1),
('TECH-003', 'Saldatura Base MIG-MAG', 'Corso pratico di saldatura a filo continuo secondo UNI EN 287', 'Technical', 'Istituto Italiano Saldatura', 'Classroom', 40.0, 8, 0, NULL, 800.00, 'EUR', NULL, 0, 'Operai saldatori', 1, 36, 1, NOW(), NOW(), 1),
('TECH-004', 'Programmazione PLC Siemens S7', 'Programmazione base PLC Siemens Step 7 e TIA Portal', 'Technical', 'Siemens Training Center', 'Classroom', 32.0, 12, 0, NULL, 1200.00, 'EUR', 'Conoscenze elettriche base', 0, 'Tecnici automazione', 1, 24, 1, NOW(), NOW(), 1),

-- IT Courses
('IT-001', 'Microsoft Excel Avanzato', 'Funzioni avanzate, tabelle pivot, macro e analisi dati', 'IT', 'Internal', 'Online', 16.0, 20, 1, 24, 0.00, 'EUR', 'Conoscenza base Excel', 0, 'Impiegati amministrativi', 0, NULL, 1, NOW(), NOW(), 1),
('IT-002', 'Cybersecurity Awareness', 'Sensibilizzazione sulla sicurezza informatica e protezione dati', 'IT', 'External - CyberSafe srl', 'Online', 4.0, 50, 1, 12, 50.00, 'EUR', NULL, 1, 'Tutti i dipendenti', 0, NULL, 1, NOW(), NOW(), 1),

-- Soft Skills & Management
('MGMT-001', 'Leadership e Gestione del Team', 'Sviluppo competenze di leadership per supervisori e capi reparto', 'Management', 'Business School Partner', 'Blended', 24.0, 15, 0, NULL, 600.00, 'EUR', NULL, 0, 'Manager e supervisori', 0, NULL, 1, NOW(), NOW(), 1),
('SOFT-001', 'Comunicazione Efficace', 'Tecniche di comunicazione interpersonale e gestione conflitti', 'Soft Skills', 'Internal', 'Classroom', 8.0, 20, 1, 24, 0.00, 'EUR', NULL, 0, 'Tutti i livelli', 0, NULL, 1, NOW(), NOW(), 1),

-- Quality
('QUAL-001', 'Sistema Qualità ISO 9001:2015', 'Introduzione al sistema di gestione qualità aziendale', 'Quality', 'Consulente Qualità', 'Classroom', 8.0, 25, 1, 24, 150.00, 'EUR', NULL, 0, 'Responsabili di processo', 0, NULL, 1, NOW(), NOW(), 1),
('QUAL-002', 'Audit Interni ISO 9001', 'Formazione auditor interni per verifiche conformità ISO 9001', 'Quality', 'CEPAS', 'Classroom', 16.0, 12, 0, NULL, 450.00, 'EUR', 'Conoscenza ISO 9001', 0, 'Auditor interni', 1, 36, 1, NOW(), NOW(), 1);


-- ============================================================================
-- 3. SKILLS (Skills table)
-- ============================================================================
-- Create 20 diverse skills covering multiple domains

INSERT INTO Skills (Name, Description, Category, SubCategory, Icon, Color, RequiresCertification, IsVerifiable, IsActive, CreatedAt, UpdatedAt)
VALUES
-- Technical Skills
('Saldatura MIG-MAG', 'Saldatura a filo continuo con gas protettivo', 'Technical', 'Mechanical', 'wrench', '#f59e0b', 1, 1, 1, NOW(), NOW()),
('Programmazione PLC', 'Programmazione e troubleshooting controllori logici programmabili', 'Technical', 'Automation', 'cpu', '#8b5cf6', 0, 1, 1, NOW(), NOW()),
('Manutenzione Meccanica', 'Manutenzione ordinaria e straordinaria impianti meccanici', 'Technical', 'Mechanical', 'cog', '#64748b', 0, 1, 1, NOW(), NOW()),
('Lettura Disegno Tecnico', 'Interpretazione disegni meccanici e schemi elettrici', 'Technical', 'General', 'file-text', '#0ea5e9', 0, 1, 1, NOW(), NOW()),
('Conduzione Muletto', 'Guida carrelli elevatori e transpallet elettrici', 'Technical', 'Logistics', 'truck', '#ef4444', 1, 1, 1, NOW(), NOW()),
('Impianti Elettrici', 'Installazione e manutenzione impianti elettrici industriali', 'Technical', 'Electrical', 'zap', '#eab308', 1, 1, 1, NOW(), NOW()),

-- IT Skills
('Microsoft Excel', 'Utilizzo fogli di calcolo, formule, tabelle pivot', 'IT', 'Office', 'file-spreadsheet', '#10b981', 0, 0, 1, NOW(), NOW()),
('SAP ERP', 'Utilizzo sistema gestionale SAP per produzione e logistica', 'IT', 'Software', 'database', '#3b82f6', 0, 1, 1, NOW(), NOW()),
('AutoCAD', 'Disegno tecnico assistito al computer 2D/3D', 'IT', 'Software', 'pencil', '#06b6d4', 0, 1, 1, NOW(), NOW()),
('Power BI', 'Creazione dashboard e analisi dati business intelligence', 'IT', 'Software', 'chart-bar', '#a855f7', 0, 1, 1, NOW(), NOW()),

-- Language Skills
('Inglese Tecnico', 'Lettura documentazione tecnica e comunicazione base in inglese', 'Language', 'English', 'globe', '#14b8a6', 0, 1, 1, NOW(), NOW()),
('Tedesco Base', 'Conoscenza base lingua tedesca per interazioni con fornitori', 'Language', 'German', 'globe', '#f97316', 0, 1, 1, NOW(), NOW()),

-- Soft Skills
('Problem Solving', 'Capacità di analisi e risoluzione problemi complessi', 'Soft Skills', 'Cognitive', 'lightbulb', '#ec4899', 0, 0, 1, NOW(), NOW()),
('Lavoro di Squadra', 'Collaborazione efficace in team multi-funzionali', 'Soft Skills', 'Interpersonal', 'users', '#8b5cf6', 0, 0, 1, NOW(), NOW()),
('Gestione del Tempo', 'Pianificazione e prioritizzazione attività', 'Soft Skills', 'Organizational', 'clock', '#06b6d4', 0, 0, 1, NOW(), NOW()),

-- Leadership Skills
('Leadership', 'Guida e motivazione team, delega responsabilità', 'Leadership', 'Management', 'award', '#f59e0b', 0, 0, 1, NOW(), NOW()),
('Project Management', 'Pianificazione e controllo progetti multi-fase', 'Leadership', 'Management', 'briefcase', '#10b981', 1, 1, 1, NOW(), NOW()),

-- Quality Skills
('Audit ISO 9001', 'Conduzione audit interni sistema qualità', 'Quality', 'Compliance', 'check-circle', '#6366f1', 1, 1, 1, NOW(), NOW()),
('Controllo Qualità', 'Ispezione prodotti e controllo conformità specifiche', 'Quality', 'Inspection', 'search', '#84cc16', 0, 1, 1, NOW(), NOW()),

-- Safety Skills
('Primo Soccorso', 'Intervento primo soccorso e gestione emergenze sanitarie', 'Safety', 'Emergency', 'heart', '#ef4444', 1, 1, 1, NOW(), NOW());


-- ============================================================================
-- 4. EMPLOYEE CERTIFICATIONS (EmployeeCertifications table)
-- ============================================================================
-- Create 20 certifications with various statuses and expiry dates
-- Using UserIds 1-20 (adjust based on actual Users in database)

-- Note: Adjust UserIds based on actual data in your Users table
-- These use generic UserIds that should exist after demo data load

INSERT INTO EmployeeCertifications (UserId, CertificationTypeId, CertificateNumber, IssueDate, ExpiryDate, Status, IssuedBy, Grade, Notes, SendRenewalReminder, RenewedFromId, CreatedById, CreatedAt, UpdatedAt)
VALUES
-- Valid certifications (not expiring soon)
(2, 1, 'MULETTO-2023-001', '2023-06-15', '2028-06-15', 'Valid', 'INAIL Sede Bologna', NULL, 'Prima certificazione conseguita', 1, NULL, 1, NOW(), NOW()),
(3, 2, 'SAFE-BASE-2024-042', '2024-01-20', '2029-01-20', 'Valid', 'Azienda USL', NULL, 'Corso superato con successo', 1, NULL, 1, NOW(), NOW()),
(4, 3, 'SAFE-ALTO-2023-156', '2023-09-10', '2028-09-10', 'Valid', 'OPR Emilia Romagna', NULL, 'Formazione specifica rischio alto', 1, NULL, 1, NOW(), NOW()),
(5, 6, 'PES-PAV-2024-089', '2024-03-12', '2029-03-12', 'Valid', 'Ente Formazione CEI', NULL, 'Abilitazione lavori elettrici', 1, NULL, 1, NOW(), NOW()),
(6, 7, 'WELD-2023-234', '2023-05-22', '2026-05-22', 'Valid', 'IIS Bologna', '8.5/10', 'Ottimo risultato prove pratiche', 1, NULL, 1, NOW(), NOW()),

-- Certifications expiring soon (next 30 days)
(7, 2, 'SAFE-BASE-2020-188', '2020-01-05', DATE_ADD(CURDATE(), INTERVAL 15 DAY), 'Valid', 'Azienda USL', NULL, 'Scadenza imminente - programmare rinnovo', 1, NULL, 1, NOW(), NOW()),
(8, 10, 'MEDICO-2024-445', '2024-01-10', DATE_ADD(CURDATE(), INTERVAL 25 DAY), 'Valid', 'Dr. Rossi - Medico Competente', 'Idoneo', 'Prossima visita da programmare', 1, NULL, 1, NOW(), NOW()),
(9, 5, 'ANTINC-2020-312', '2020-02-18', DATE_ADD(CURDATE(), INTERVAL 20 DAY), 'Valid', 'Vigili del Fuoco Modena', NULL, 'Richiedere aggiornamento', 1, NULL, 1, NOW(), NOW()),
(10, 4, 'PRIMSOC-2022-567', '2022-01-28', DATE_ADD(CURDATE(), INTERVAL 10 DAY), 'Valid', 'CRI Comitato Locale', NULL, 'Scade a breve', 1, NULL, 1, NOW(), NOW()),

-- Recently expired certifications
(11, 2, 'SAFE-BASE-2019-299', '2019-11-10', DATE_SUB(CURDATE(), INTERVAL 5 DAY), 'Expired', 'Azienda USL', NULL, 'Scaduta - bloccare accesso aree produzione', 1, NULL, 1, NOW(), NOW()),
(12, 1, 'MULETTO-2019-445', '2019-10-15', DATE_SUB(CURDATE(), INTERVAL 15 DAY), 'Expired', 'INAIL', NULL, 'Non può più condurre mezzi', 1, NULL, 1, NOW(), NOW()),
(13, 10, 'MEDICO-2023-778', '2023-12-01', DATE_SUB(CURDATE(), INTERVAL 8 DAY), 'Expired', 'Dr. Bianchi', 'Idoneo', 'Visita scaduta - urgente rinnovo', 1, NULL, 1, NOW(), NOW()),

-- Certifications pending renewal
(14, 3, 'SAFE-ALTO-2019-445', '2019-08-20', DATE_ADD(CURDATE(), INTERVAL 45 DAY), 'PendingRenewal', 'OPR', NULL, 'Iscritto a corso rinnovo Gennaio 2025', 1, NULL, 1, NOW(), NOW()),
(15, 6, 'PES-PAV-2020-123', '2020-04-10', DATE_ADD(CURDATE(), INTERVAL 60 DAY), 'PendingRenewal', 'CEI', NULL, 'Programmato aggiornamento', 1, NULL, 1, NOW(), NOW()),

-- Professional certifications (longer validity)
(16, 8, 'ISO-LA-2023-089', '2023-03-15', '2026-03-15', 'Valid', 'CEPAS', NULL, 'Lead Auditor certificato - 3 audit condotti', 1, NULL, 1, NOW(), NOW()),
(17, 9, 'PMP-2024-567234', '2024-06-20', '2027-06-20', 'Valid', 'PMI', 'Pass', 'Certificazione internazionale conseguita', 1, NULL, 1, NOW(), NOW()),

-- Additional varied certifications
(18, 4, 'PRIMSOC-2023-890', '2023-07-10', '2026-07-10', 'Valid', 'Croce Rossa', NULL, NULL, 1, NULL, 1, NOW(), NOW()),
(19, 5, 'ANTINC-2024-445', '2024-05-15', '2029-05-15', 'Valid', 'VVF', NULL, 'Corso completato con esito positivo', 1, NULL, 1, NOW(), NOW()),
(20, 1, 'MULETTO-2024-567', '2024-08-01', '2029-08-01', 'Valid', 'INAIL', NULL, 'Abilitazione conseguita dopo corso aziendale', 1, NULL, 1, NOW(), NOW());


-- ============================================================================
-- 5. EMPLOYEE SKILLS (EmployeeSkills table)
-- ============================================================================
-- Assign skills to users with varying proficiency levels

INSERT INTO EmployeeSkills (UserId, SkillId, ProficiencyLevel, ProficiencyScore, AcquiredDate, AcquisitionMethod, IsVerified, VerifiedByUserId, VerifiedAt, CertificationNumber, CertificationDate, CertificationExpiryDate, TrainingParticipantId, LastUsedDate, YearsOfExperience, SelfRating, Notes, IsActive, CreatedAt, UpdatedAt)
VALUES
-- User 2 - Operatore magazzino esperto
(2, 5, 'Expert', 95.0, '2018-06-15', 'Certification', 1, 1, '2023-06-15', 'MULETTO-2023-001', '2023-06-15', '2028-06-15', NULL, CURDATE(), 6, 5.0, 'Esperienza pluriennale, forma anche nuovi assunti', 1, NOW(), NOW()),
(2, 8, 'Intermediate', 70.0, '2022-03-10', 'Training', 1, 1, '2022-03-15', NULL, NULL, NULL, NULL, DATE_SUB(CURDATE(), INTERVAL 2 DAY), 2, 3.5, 'Uso quotidiano per gestione magazzino', 1, NOW(), NOW()),
(2, 14, 'Advanced', 80.0, '2019-01-10', 'Experience', 0, NULL, NULL, NULL, NULL, NULL, NULL, CURDATE(), 6, 4.0, 'Ottima capacità di lavoro in team', 1, NOW(), NOW()),

-- User 3 - Manutentore meccanico senior
(3, 3, 'Expert', 92.0, '2015-05-20', 'Experience', 1, 1, '2023-05-20', NULL, NULL, NULL, NULL, CURDATE(), 9, 5.0, 'Specialista manutenzione impianti produzione', 1, NOW(), NOW()),
(3, 4, 'Advanced', 88.0, '2016-02-10', 'Training', 1, 1, '2016-02-15', NULL, NULL, NULL, NULL, DATE_SUB(CURDATE(), INTERVAL 1 DAY), 8, 4.5, 'Lettura disegni complessi', 1, NOW(), NOW()),
(3, 13, 'Advanced', 82.0, '2015-05-20', 'Experience', 0, NULL, NULL, NULL, NULL, NULL, NULL, CURDATE(), 9, 4.0, 'Risolve problemi tecnici complessi autonomamente', 1, NOW(), NOW()),
(3, 11, 'Intermediate', 65.0, '2020-09-15', 'Self-taught', 0, NULL, NULL, NULL, NULL, NULL, NULL, DATE_SUB(CURDATE(), INTERVAL 5 DAY), 4, 3.0, 'Legge manuali tecnici in inglese', 1, NOW(), NOW()),

-- User 4 - Elettricista industriale
(4, 6, 'Expert', 90.0, '2017-03-12', 'Certification', 1, 1, '2024-03-12', 'PES-PAV-2024-089', '2024-03-12', '2029-03-12', NULL, CURDATE(), 7, 5.0, 'Abilitato lavori su impianti AT/BT', 1, NOW(), NOW()),
(4, 4, 'Advanced', 85.0, '2017-03-01', 'Training', 1, 1, '2017-03-15', NULL, NULL, NULL, NULL, CURDATE(), 7, 4.5, 'Schemi elettrici e logici', 1, NOW(), NOW()),
(4, 2, 'Intermediate', 72.0, '2021-06-10', 'Training', 1, 1, '2021-06-30', NULL, NULL, NULL, NULL, DATE_SUB(CURDATE(), INTERVAL 3 DAY), 3, 4.0, 'Programmazione base PLC Siemens', 1, NOW(), NOW()),
(4, 13, 'Advanced', 80.0, '2017-01-10', 'Experience', 0, NULL, NULL, NULL, NULL, NULL, NULL, CURDATE(), 7, 4.0, 'Diagnostica guasti elettrici complessi', 1, NOW(), NOW()),

-- User 5 - Saldatore certificato
(5, 1, 'Expert', 93.0, '2019-05-22', 'Certification', 1, 1, '2023-05-22', 'WELD-2023-234', '2023-05-22', '2026-05-22', NULL, CURDATE(), 5, 5.0, 'Certificato IIS per saldature strutturali', 1, NOW(), NOW()),
(5, 4, 'Advanced', 86.0, '2019-04-10', 'Training', 1, 1, '2019-05-01', NULL, NULL, NULL, NULL, CURDATE(), 5, 4.5, 'Interpretazione disegni di saldatura', 1, NOW(), NOW()),
(5, 3, 'Intermediate', 68.0, '2020-02-15', 'Experience', 0, NULL, NULL, NULL, NULL, NULL, NULL, DATE_SUB(CURDATE(), INTERVAL 1 DAY), 4, 3.5, 'Manutenzione attrezzature saldatura', 1, NOW(), NOW()),

-- User 6 - Responsabile qualità
(6, 18, 'Expert', 94.0, '2020-03-15', 'Certification', 1, 1, '2023-03-15', 'ISO-LA-2023-089', '2023-03-15', '2026-03-15', NULL, DATE_SUB(CURDATE(), INTERVAL 2 DAY), 4, 5.0, 'Lead Auditor certificato CEPAS', 1, NOW(), NOW()),
(6, 19, 'Advanced', 87.0, '2018-01-10', 'Experience', 1, 1, '2020-01-10', NULL, NULL, NULL, NULL, CURDATE(), 6, 4.5, 'Controllo qualità in accettazione e produzione', 1, NOW(), NOW()),
(6, 7, 'Advanced', 82.0, '2019-06-20', 'Training', 0, NULL, NULL, NULL, NULL, NULL, NULL, DATE_SUB(CURDATE(), INTERVAL 1 DAY), 5, 4.0, 'Analisi dati qualità con Excel', 1, NOW(), NOW()),
(6, 10, 'Intermediate', 70.0, '2022-11-15', 'Training', 0, NULL, NULL, NULL, NULL, NULL, NULL, DATE_SUB(CURDATE(), INTERVAL 5 DAY), 2, 3.5, 'Dashboard qualità Power BI', 1, NOW(), NOW()),

-- User 7 - Project Manager
(7, 17, 'Expert', 91.0, '2020-06-20', 'Certification', 1, 1, '2024-06-20', 'PMP-2024-567234', '2024-06-20', '2027-06-20', NULL, CURDATE(), 4, 5.0, 'PMP certificato - gestisce progetti complessi', 1, NOW(), NOW()),
(7, 16, 'Advanced', 88.0, '2018-03-10', 'Experience', 0, NULL, NULL, NULL, NULL, NULL, NULL, CURDATE(), 6, 4.5, 'Leadership di team multifunzionali', 1, NOW(), NOW()),
(7, 15, 'Advanced', 85.0, '2018-03-10', 'Experience', 0, NULL, NULL, NULL, NULL, NULL, NULL, CURDATE(), 6, 4.5, 'Gestione priorità e pianificazione', 1, NOW(), NOW()),
(7, 11, 'Advanced', 80.0, '2017-01-15', 'Self-taught', 0, NULL, NULL, NULL, NULL, NULL, NULL, DATE_SUB(CURDATE(), INTERVAL 1 DAY), 7, 4.0, 'Comunicazione con clienti internazionali', 1, NOW(), NOW()),

-- User 8 - Tecnico automazione
(8, 2, 'Expert', 92.0, '2019-09-10', 'Training', 1, 1, '2021-09-10', NULL, NULL, NULL, NULL, CURDATE(), 5, 5.0, 'Programmazione PLC Siemens e Allen Bradley', 1, NOW(), NOW()),
(8, 9, 'Advanced', 83.0, '2020-05-15', 'Training', 1, 1, '2020-07-15', NULL, NULL, NULL, NULL, DATE_SUB(CURDATE(), INTERVAL 2 DAY), 4, 4.0, 'Disegno schemi elettrici CAD', 1, NOW(), NOW()),
(8, 4, 'Advanced', 86.0, '2019-09-01', 'Training', 1, 1, '2019-09-15', NULL, NULL, NULL, NULL, CURDATE(), 5, 4.5, 'Schemi logici e funzionali', 1, NOW(), NOW()),
(8, 13, 'Advanced', 81.0, '2019-01-10', 'Experience', 0, NULL, NULL, NULL, NULL, NULL, NULL, CURDATE(), 5, 4.0, 'Troubleshooting sistemi automatizzati', 1, NOW(), NOW()),

-- User 9 - Addetto primo soccorso
(9, 20, 'Advanced', 87.0, '2022-01-28', 'Certification', 1, 1, '2022-02-01', 'PRIMSOC-2022-567', '2022-01-28', '2025-01-28', NULL, DATE_SUB(CURDATE(), INTERVAL 30 DAY), 2, 4.5, 'Addetto emergenza primo soccorso', 1, NOW(), NOW()),
(9, 14, 'Advanced', 80.0, '2020-06-15', 'Experience', 0, NULL, NULL, NULL, NULL, NULL, NULL, CURDATE(), 4, 4.0, 'Collaborazione in team emergenza', 1, NOW(), NOW()),

-- User 10 - Impiegato amministrativo
(10, 7, 'Advanced', 88.0, '2021-03-10', 'Training', 1, 1, '2021-04-15', NULL, NULL, NULL, NULL, CURDATE(), 3, 4.5, 'Uso avanzato Excel per reportistica', 1, NOW(), NOW()),
(10, 8, 'Intermediate', 72.0, '2022-09-20', 'Training', 1, 1, '2022-10-30', NULL, NULL, NULL, NULL, CURDATE(), 2, 3.5, 'Gestione ordini e magazzino SAP', 1, NOW(), NOW()),
(10, 15, 'Advanced', 80.0, '2021-01-15', 'Experience', 0, NULL, NULL, NULL, NULL, NULL, NULL, CURDATE(), 3, 4.0, 'Gestione scadenze amministrative', 1, NOW(), NOW()),

-- User 11-15 - Varie competenze per completare il dataset
(11, 5, 'Beginner', 45.0, '2024-10-01', 'Training', 0, NULL, NULL, NULL, NULL, NULL, NULL, DATE_SUB(CURDATE(), INTERVAL 5 DAY), 0, 2.5, 'Corso recente - ancora in formazione', 1, NOW(), NOW()),
(12, 3, 'Intermediate', 68.0, '2023-05-10', 'Experience', 0, NULL, NULL, NULL, NULL, NULL, NULL, DATE_SUB(CURDATE(), INTERVAL 2 DAY), 1, 3.5, 'Manutentore junior', 1, NOW(), NOW()),
(13, 14, 'Advanced', 82.0, '2022-01-15', 'Experience', 0, NULL, NULL, NULL, NULL, NULL, NULL, CURDATE(), 2, 4.0, 'Ottimo team player', 1, NOW(), NOW()),
(14, 11, 'Intermediate', 70.0, '2023-06-20', 'Training', 0, NULL, NULL, NULL, NULL, NULL, NULL, DATE_SUB(CURDATE(), INTERVAL 10 DAY), 1, 3.5, 'Inglese tecnico B1', 1, NOW(), NOW()),
(15, 12, 'Beginner', 50.0, '2024-09-15', 'Self-taught', 0, NULL, NULL, NULL, NULL, NULL, NULL, DATE_SUB(CURDATE(), INTERVAL 15 DAY), 0, 2.5, 'Studio autonomo lingua tedesca', 1, NOW(), NOW()),
(16, 16, 'Advanced', 85.0, '2021-03-10', 'Experience', 0, NULL, NULL, NULL, NULL, NULL, NULL, CURDATE(), 3, 4.5, 'Gestisce team di 5 persone', 1, NOW(), NOW()),
(17, 13, 'Expert', 90.0, '2019-01-15', 'Experience', 0, NULL, NULL, NULL, NULL, NULL, NULL, CURDATE(), 5, 5.0, 'Problem solver eccezionale', 1, NOW(), NOW()),
(18, 19, 'Advanced', 80.0, '2022-08-10', 'Training', 1, 1, '2022-09-15', NULL, NULL, NULL, NULL, CURDATE(), 2, 4.0, 'Controllo qualità prodotti finiti', 1, NOW(), NOW()),
(19, 7, 'Intermediate', 65.0, '2023-11-20', 'Training', 0, NULL, NULL, NULL, NULL, NULL, NULL, DATE_SUB(CURDATE(), INTERVAL 3 DAY), 1, 3.0, 'Excel base e intermedio', 1, NOW(), NOW()),
(20, 14, 'Intermediate', 70.0, '2023-03-15', 'Experience', 0, NULL, NULL, NULL, NULL, NULL, NULL, CURDATE(), 1, 3.5, 'Collaborativo e disponibile', 1, NOW(), NOW());


-- ============================================================================
-- END OF TEST DATA
-- ============================================================================

-- Verification queries (run these to check data insertion)
-- SELECT COUNT(*) AS CertificationTypes_Count FROM CertificationTypes;
-- SELECT COUNT(*) AS Courses_Count FROM Courses;
-- SELECT COUNT(*) AS Skills_Count FROM Skills;
-- SELECT COUNT(*) AS EmployeeCertifications_Count FROM EmployeeCertifications;
-- SELECT COUNT(*) AS EmployeeSkills_Count FROM EmployeeSkills;

-- Show certifications expiring soon (next 30 days)
-- SELECT u.FirstName, u.LastName, ct.Name, ec.ExpiryDate, DATEDIFF(ec.ExpiryDate, CURDATE()) AS DaysUntilExpiry
-- FROM EmployeeCertifications ec
-- JOIN Users u ON ec.UserId = u.Id
-- JOIN CertificationTypes ct ON ec.CertificationTypeId = ct.Id
-- WHERE ec.Status = 'Valid' AND ec.ExpiryDate BETWEEN CURDATE() AND DATE_ADD(CURDATE(), INTERVAL 30 DAY)
-- ORDER BY ec.ExpiryDate;
