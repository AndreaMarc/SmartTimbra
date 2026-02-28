-- =====================================================
-- SmartTimbra - Additional Tables Demo Data
-- =====================================================
-- Script 2 di 2: Tabelle Aggiuntive (TimeEntries, PPE, Overtime, Leave, Projects, etc.)
-- Eseguire DOPO 01-core-tables.sql
-- =====================================================

USE BadgeSystemDB;

SET FOREIGN_KEY_CHECKS = 0;

-- Clean additional tables
DELETE FROM EmployeeSkills;
DELETE FROM CourseSkills;
DELETE FROM TrainingParticipants;
DELETE FROM Trainings;
DELETE FROM Skills;
DELETE FROM Courses;
DELETE FROM EmployeeDocuments;
DELETE FROM DocumentCategories;
DELETE FROM ProjectTimeEntries;
DELETE FROM ProjectTasks;
DELETE FROM ProjectAssignments;
DELETE FROM Projects;
DELETE FROM PublicHolidays;
DELETE FROM LeaveRequests;
DELETE FROM LeaveBalances;
DELETE FROM LeaveTypes;
DELETE FROM EmployeeCertifications;
DELETE FROM CertificationTypes;
DELETE FROM PPEAssignments;
DELETE FROM PPEItems;
DELETE FROM PPETypes;
DELETE FROM WorkloadAlerts;
DELETE FROM OvertimeRecords;
DELETE FROM WorkScheduleRules;
DELETE FROM WorkSchedules;
DELETE FROM WorkSessions;
DELETE FROM TimeEntries;

SET FOREIGN_KEY_CHECKS = 1;

-- =====================================================
-- 10. Time Entries (ultimi 7 giorni)
-- =====================================================
-- Oggi
INSERT INTO TimeEntries (UserId, Timestamp, EntryType, BadgeType, BadgeCode, CreatedAt) VALUES
(1, CONCAT(CURDATE(), ' 09:00:00'), 'Entry', 'Physical', 'BADGE001', NOW()),
(5, CONCAT(CURDATE(), ' 06:00:00'), 'Entry', 'Physical', 'BADGE005', NOW()),
(9, CONCAT(CURDATE(), ' 07:00:00'), 'Entry', 'Physical', 'BADGE009', NOW());

-- Ieri
INSERT INTO TimeEntries (UserId, Timestamp, EntryType, BadgeType, BadgeCode, CreatedAt) VALUES
(1, DATE_ADD(CURDATE(), INTERVAL -1 DAY) + INTERVAL 9 HOUR, 'Entry', 'Physical', 'BADGE001', NOW()),
(1, DATE_ADD(CURDATE(), INTERVAL -1 DAY) + INTERVAL 18 HOUR, 'Exit', 'Physical', 'BADGE001', NOW()),
(5, DATE_ADD(CURDATE(), INTERVAL -1 DAY) + INTERVAL 6 HOUR, 'Entry', 'Physical', 'BADGE005', NOW()),
(5, DATE_ADD(CURDATE(), INTERVAL -1 DAY) + INTERVAL 14 HOUR, 'Exit', 'Physical', 'BADGE005', NOW()),
(9, DATE_ADD(CURDATE(), INTERVAL -1 DAY) + INTERVAL 7 HOUR, 'Entry', 'Physical', 'BADGE009', NOW()),
(9, DATE_ADD(CURDATE(), INTERVAL -1 DAY) + INTERVAL 16 HOUR, 'Exit', 'Physical', 'BADGE009', NOW());

-- 2 giorni fa
INSERT INTO TimeEntries (UserId, Timestamp, EntryType, BadgeType, BadgeCode, CreatedAt) VALUES
(1, DATE_ADD(CURDATE(), INTERVAL -2 DAY) + INTERVAL 9 HOUR, 'Entry', 'Physical', 'BADGE001', NOW()),
(1, DATE_ADD(CURDATE(), INTERVAL -2 DAY) + INTERVAL 18 HOUR, 'Exit', 'Physical', 'BADGE001', NOW()),
(6, DATE_ADD(CURDATE(), INTERVAL -2 DAY) + INTERVAL 6 HOUR, 'Entry', 'Physical', 'BADGE006', NOW()),
(6, DATE_ADD(CURDATE(), INTERVAL -2 DAY) + INTERVAL 14 HOUR, 'Exit', 'Physical', 'BADGE006', NOW());

-- 3 giorni fa
INSERT INTO TimeEntries (UserId, Timestamp, EntryType, BadgeType, BadgeCode, CreatedAt) VALUES
(1, DATE_ADD(CURDATE(), INTERVAL -3 DAY) + INTERVAL 9 HOUR, 'Entry', 'Physical', 'BADGE001', NOW()),
(1, DATE_ADD(CURDATE(), INTERVAL -3 DAY) + INTERVAL 18 HOUR, 'Exit', 'Physical', 'BADGE001', NOW()),
(5, DATE_ADD(CURDATE(), INTERVAL -3 DAY) + INTERVAL 6 HOUR, 'Entry', 'Physical', 'BADGE005', NOW()),
(5, DATE_ADD(CURDATE(), INTERVAL -3 DAY) + INTERVAL 14 HOUR, 'Exit', 'Physical', 'BADGE005', NOW());

-- =====================================================
-- 11. PPE Types
-- =====================================================
INSERT INTO PPETypes (Id, Name, Category, AverageLifespanMonths, IsMandatory, CertificationStandard, IsActive, CreatedAt, UpdatedAt) VALUES
(1, 'Casco di Sicurezza', 'Head', 36, 1, 'EN 397', 1, NOW(), NOW()),
(2, 'Occhiali Protettivi', 'Eyes', 24, 1, 'EN 166', 1, NOW(), NOW()),
(3, 'Guanti Anticalore', 'Hands', 6, 1, 'EN 407', 1, NOW(), NOW()),
(4, 'Scarpe Antinfortunistiche S3', 'Feet', 18, 1, 'EN ISO 20345', 1, NOW(), NOW()),
(5, 'Giubbotto Alta Visibilità', 'Body', 24, 1, 'EN ISO 20471', 1, NOW(), NOW());

-- =====================================================
-- 12. PPE Items
-- =====================================================
INSERT INTO PPEItems (Id, PPETypeId, SerialNumber, Size, PurchaseDate, ExpiryDate, Status, Notes, CreatedAt, UpdatedAt) VALUES
(1, 1, 'CASCO-001', 'Universal', '2024-01-15', '2027-01-15', 'Assigned', NULL, NOW(), NOW()),
(2, 1, 'CASCO-002', 'Universal', '2024-01-15', '2027-01-15', 'Assigned', NULL, NOW(), NOW()),
(3, 1, 'CASCO-003', 'Universal', '2024-01-15', '2027-01-15', 'InStock', NULL, NOW(), NOW()),
(4, 2, 'OCCH-001', 'Universal', '2024-02-01', '2026-02-01', 'Assigned', NULL, NOW(), NOW()),
(5, 2, 'OCCH-002', 'Universal', '2024-02-01', '2026-02-01', 'InStock', NULL, NOW(), NOW()),
(6, 4, 'SCARPE-001', '42', '2024-03-01', '2025-09-01', 'Assigned', NULL, NOW(), NOW()),
(7, 4, 'SCARPE-002', '43', '2024-03-01', '2025-09-01', 'Assigned', NULL, NOW(), NOW()),
(8, 5, 'GIUB-001', 'L', '2024-01-10', '2026-01-10', 'Assigned', NULL, NOW(), NOW()),
(9, 5, 'GIUB-002', 'M', '2024-01-10', '2026-01-10', 'InStock', NULL, NOW(), NOW());

-- =====================================================
-- 13. PPE Assignments
-- =====================================================
INSERT INTO PPEAssignments (PPEItemId, UserId, AssignedDate, ReturnedDate, Status, ConditionAtIssue, IsAcknowledged, AssignedById, Notes, CreatedAt) VALUES
(1, 5, '2024-02-01', NULL, 'Active', 'New', 1, 2, 'Assegnazione permanente', NOW()),
(2, 6, '2024-02-01', NULL, 'Active', 'New', 1, 2, 'Assegnazione permanente', NOW()),
(4, 5, '2024-02-01', NULL, 'Active', 'New', 1, 2, NULL, NOW()),
(6, 5, '2024-03-01', NULL, 'Active', 'New', 1, 2, NULL, NOW()),
(7, 6, '2024-03-01', NULL, 'Active', 'New', 1, 2, NULL, NOW()),
(8, 9, '2024-03-01', NULL, 'Active', 'New', 1, 3, NULL, NOW());

-- =====================================================
-- 14. Overtime Records
-- =====================================================
INSERT INTO OvertimeRecords (UserId, Date, ExpectedMinutes, ActualMinutes, OvertimeMinutes, IsApproved, ApprovedById, ApprovedAt, Notes, CreatedAt) VALUES
(5, DATE_ADD(CURDATE(), INTERVAL -30 DAY), 480, 600, 120, 1, 2, DATE_ADD(DATE_ADD(CURDATE(), INTERVAL -30 DAY), INTERVAL 1 DAY), 'Straordinario per consegna urgente', NOW()),
(7, DATE_ADD(CURDATE(), INTERVAL -28 DAY), 480, 570, 90, 1, 2, DATE_ADD(DATE_ADD(CURDATE(), INTERVAL -28 DAY), INTERVAL 1 DAY), 'Completamento produzione', NOW()),
(9, DATE_ADD(CURDATE(), INTERVAL -25 DAY), 480, 540, 60, 1, 3, DATE_ADD(DATE_ADD(CURDATE(), INTERVAL -25 DAY), INTERVAL 1 DAY), 'Scarico merci extra', NOW()),
(5, DATE_ADD(CURDATE(), INTERVAL -15 DAY), 480, 600, 120, 1, 2, DATE_ADD(DATE_ADD(CURDATE(), INTERVAL -15 DAY), INTERVAL 1 DAY), 'Straordinario per consegna urgente', NOW()),
(7, DATE_ADD(CURDATE(), INTERVAL -10 DAY), 480, 570, 90, 1, 2, DATE_ADD(DATE_ADD(CURDATE(), INTERVAL -10 DAY), INTERVAL 1 DAY), 'Completamento produzione', NOW()),
-- In attesa di approvazione
(5, CURDATE(), 480, 540, 60, 0, NULL, NULL, 'In attesa approvazione', NOW()),
(6, CURDATE(), 480, 570, 90, 0, NULL, NULL, 'In attesa approvazione', NOW());

-- =====================================================
-- 15. Leave Types
-- =====================================================
INSERT INTO LeaveTypes (Id, Name, Description, RequiresApproval, IsPaid, CountsTowardsBalance, RequiresAttachment, IsActive, Color, CreatedAt, UpdatedAt) VALUES
(1, 'Ferie', 'Ferie annuali retribuite', 1, 1, 1, 0, 1, '#10b981', NOW(), NOW()),
(2, 'Permesso ROL', 'Riduzione Orario di Lavoro', 1, 1, 1, 0, 1, '#3b82f6', NOW(), NOW()),
(3, 'Permesso Straordinario', 'Permesso straordinario retribuito', 1, 1, 0, 0, 1, '#f59e0b', NOW(), NOW()),
(4, 'Malattia', 'Assenza per malattia', 0, 1, 0, 1, 1, '#ef4444', NOW(), NOW());

-- =====================================================
-- 16. Leave Balances
-- =====================================================
INSERT INTO LeaveBalances (UserId, Year, VacationDaysTotal, VacationDaysUsed, VacationDaysPending, VacationDaysPreviousYear, VacationDaysPreviousYearUsed, ROLHoursTotal, ROLHoursUsed, ROLHoursPending, PermitHoursTotal, PermitHoursUsed, PermitHoursPending, OvertimeHoursAccumulated, OvertimeHoursUsed, CreatedAt, UpdatedAt)
SELECT Id, 2024, 26, 10, 0, 0, 0, 88, 32, 0, 24, 8, 0, 0, 0, NOW(), NOW() FROM Users WHERE IsActive = 1;

INSERT INTO LeaveBalances (UserId, Year, VacationDaysTotal, VacationDaysUsed, VacationDaysPending, VacationDaysPreviousYear, VacationDaysPreviousYearUsed, ROLHoursTotal, ROLHoursUsed, ROLHoursPending, PermitHoursTotal, PermitHoursUsed, PermitHoursPending, OvertimeHoursAccumulated, OvertimeHoursUsed, CreatedAt, UpdatedAt)
SELECT Id, 2025, 26, 2, 0, 5, 0, 88, 8, 0, 24, 0, 0, 0, 0, NOW(), NOW() FROM Users WHERE IsActive = 1;

-- =====================================================
-- 17. Leave Requests
-- =====================================================
INSERT INTO LeaveRequests (UserId, LeaveTypeId, StartDate, EndDate, TotalDays, TotalHours, IsHalfDay, Status, Reason, RequestDate, ApprovedByUserId, ApprovedDate, CreatedAt, UpdatedAt) VALUES
(5, 1, '2024-08-01', '2024-08-14', 10, 0, 0, 'Approved', 'Ferie estive', '2024-07-15', 2, '2024-07-20', '2024-07-15', NOW()),
(9, 1, '2024-09-15', '2024-09-21', 5, 0, 0, 'Approved', 'Ferie settembre', '2024-08-25', 3, '2024-09-01', '2024-08-25', NOW()),
(6, 1, '2024-12-23', '2025-01-06', 8, 0, 0, 'Pending', 'Ferie natalizie', NOW(), NULL, NULL, NOW(), NOW()),
(10, 1, '2024-12-27', '2025-01-03', 5, 0, 0, 'Pending', 'Fine anno', NOW(), NULL, NULL, NOW(), NOW());

-- =====================================================
-- 18. Public Holidays 2024-2025
-- =====================================================
INSERT INTO PublicHolidays (Date, Year, Name, IsNational, IsRecurring, RecurringMonth, RecurringDay, CreatedAt, UpdatedAt) VALUES
('2024-01-01', 2024, 'Capodanno', 1, 1, 1, 1, NOW(), NOW()),
('2024-01-06', 2024, 'Epifania', 1, 1, 1, 6, NOW(), NOW()),
('2024-04-25', 2024, 'Liberazione', 1, 1, 4, 25, NOW(), NOW()),
('2024-05-01', 2024, 'Festa del Lavoro', 1, 1, 5, 1, NOW(), NOW()),
('2024-06-02', 2024, 'Festa della Repubblica', 1, 1, 6, 2, NOW(), NOW()),
('2024-08-15', 2024, 'Ferragosto', 1, 1, 8, 15, NOW(), NOW()),
('2024-11-01', 2024, 'Ognissanti', 1, 1, 11, 1, NOW(), NOW()),
('2024-12-08', 2024, 'Immacolata', 1, 1, 12, 8, NOW(), NOW()),
('2024-12-25', 2024, 'Natale', 1, 1, 12, 25, NOW(), NOW()),
('2024-12-26', 2024, 'Santo Stefano', 1, 1, 12, 26, NOW(), NOW()),
('2025-01-01', 2025, 'Capodanno', 1, 1, 1, 1, NOW(), NOW()),
('2025-01-06', 2025, 'Epifania', 1, 1, 1, 6, NOW(), NOW()),
('2025-04-25', 2025, 'Liberazione', 1, 1, 4, 25, NOW(), NOW()),
('2025-05-01', 2025, 'Festa del Lavoro', 1, 1, 5, 1, NOW(), NOW()),
('2025-06-02', 2025, 'Festa della Repubblica', 1, 1, 6, 2, NOW(), NOW()),
('2025-08-15', 2025, 'Ferragosto', 1, 1, 8, 15, NOW(), NOW()),
('2025-11-01', 2025, 'Ognissanti', 1, 1, 11, 1, NOW(), NOW()),
('2025-12-08', 2025, 'Immacolata', 1, 1, 12, 8, NOW(), NOW()),
('2025-12-25', 2025, 'Natale', 1, 1, 12, 25, NOW(), NOW()),
('2025-12-26', 2025, 'Santo Stefano', 1, 1, 12, 26, NOW(), NOW());

-- =====================================================
-- 19. Certification Types
-- =====================================================
INSERT INTO CertificationTypes (Id, Name, Category, Description, ValidityMonths, AlertDaysBeforeExpiry, IsMandatory, RequiresRenewal, RequiresDocument, IsActive, CreatedAt, UpdatedAt) VALUES
(1, 'Patentino Muletto', 'Safety', 'Abilitazione alla guida di carrelli elevatori', 60, 30, 1, 1, 1, 1, NOW(), NOW()),
(2, 'Primo Soccorso', 'Safety', 'Corso di primo soccorso aziendale', 36, 30, 1, 1, 1, 1, NOW(), NOW()),
(3, 'Antincendio Rischio Medio', 'Safety', 'Addetto antincendio rischio medio', 36, 30, 1, 1, 1, 1, NOW(), NOW());

-- =====================================================
-- 20. Employee Certifications
-- =====================================================
INSERT INTO EmployeeCertifications (UserId, CertificationTypeId, CertificateNumber, IssueDate, ExpiryDate, IssuedBy, Status, SendRenewalReminder, CreatedAt, UpdatedAt, CreatedById) VALUES
(9, 1, 'FORK-2024-001', '2024-03-15', '2029-03-15', 'Centro Formazione Sicurezza', 'Valid', 1, NOW(), NOW(), 3),
(10, 1, 'FORK-2024-002', '2024-04-01', '2029-04-01', 'Centro Formazione Sicurezza', 'Valid', 1, NOW(), NOW(), 3),
(2, 2, 'PS-2024-001', '2024-02-01', '2027-02-01', 'Croce Rossa Italiana', 'Valid', 1, NOW(), NOW(), 1),
(5, 2, 'PS-2024-005', '2024-03-10', '2027-03-10', 'Croce Rossa Italiana', 'Valid', 1, NOW(), NOW(), 2);

-- =====================================================
-- 21. Projects
-- =====================================================
INSERT INTO Projects (Id, Code, Name, Description, ProjectManagerId, StartDate, EndDate, BudgetAmount, ActualHours, ActualCost, IsBillable, Status, CreatedAt, UpdatedAt) VALUES
(1, 'PRJ-2024-001', 'Automazione Linea 1', 'Progetto di automazione della linea produttiva 1', 2, '2024-01-15', '2024-12-31', 150000.00, 0, 0, 1, 'Active', NOW(), NOW()),
(2, 'PRJ-2024-002', 'Certificazione ISO 14001', 'Ottenimento certificazione ambientale ISO 14001', 4, '2024-03-01', '2025-02-28', 50000.00, 0, 0, 1, 'Active', NOW(), NOW()),
(3, 'PRJ-2024-003', 'Nuovo WMS', 'Implementazione nuovo sistema di gestione magazzino', 3, '2024-06-01', '2025-05-31', 80000.00, 0, 0, 1, 'Active', NOW(), NOW());

-- =====================================================
-- 22. Project Assignments
-- =====================================================
INSERT INTO ProjectAssignments (ProjectId, UserId, Role, HourlyRate, AllocationPercentage, StartDate, EndDate, IsActive, CreatedAt, UpdatedAt) VALUES
(1, 2, 'Project Manager', 50.00, 50, '2024-01-15', NULL, 1, NOW(), NOW()),
(1, 5, 'Tecnico Produzione', 30.00, 40, '2024-01-15', NULL, 1, NOW(), NOW()),
(1, 6, 'Tecnico Produzione', 30.00, 40, '2024-01-15', NULL, 1, NOW(), NOW()),
(2, 4, 'Project Manager', 45.00, 40, '2024-03-01', NULL, 1, NOW(), NOW()),
(2, 12, 'Quality Specialist', 35.00, 50, '2024-03-01', NULL, 1, NOW(), NOW()),
(3, 3, 'Project Manager', 45.00, 60, '2024-06-01', NULL, 1, NOW(), NOW()),
(3, 9, 'Key User Logistica', 30.00, 25, '2024-06-01', NULL, 1, NOW(), NOW());

-- =====================================================
-- 23. Document Categories
-- =====================================================
INSERT INTO DocumentCategories (Name, Description, Icon, Color, IsActive, RequiresExpiry, RequiresApproval, IsConfidentialByDefault, IsPersonalDataCategory, DisplayOrder, CreatedAt, UpdatedAt) VALUES
('Contratto di Lavoro', 'Contratti e lettere di assunzione', '📝', '#10b981', 1, 0, 1, 1, 1, 1, NOW(), NOW()),
('Documento Identità', 'Carta identità, passaporto', '🪪', '#3b82f6', 1, 1, 0, 1, 1, 2, NOW(), NOW()),
('Certificati Medici', 'Visite mediche e certificazioni sanitarie', '⚕️', '#ef4444', 1, 1, 0, 1, 1, 3, NOW(), NOW()),
('Formazione', 'Attestati corsi e formazione', '🎓', '#f59e0b', 1, 1, 0, 0, 0, 4, NOW(), NOW());

-- =====================================================
-- 24. Skills
-- =====================================================
INSERT INTO Skills (Name, Category, SubCategory, Description, Icon, Color, RequiresCertification, IsVerifiable, IsActive, CreatedAt, UpdatedAt) VALUES
('Programmazione PLC', 'Technical', 'Automation', 'Programmazione di controllori logici programmabili', '⚙️', '#3b82f6', 0, 1, 1, NOW(), NOW()),
('Controllo Qualità ISO', 'Quality', 'Standards', 'Metodologie controllo qualità ISO', '✓', '#10b981', 1, 1, 1, NOW(), NOW()),
('Gestione Magazzino', 'Logistics', 'Inventory', 'Tecniche di gestione magazzino e inventory', '📦', '#f59e0b', 0, 0, 1, NOW(), NOW()),
('Leadership', 'Soft Skills', 'Management', 'Capacità di leadership e gestione team', '👥', '#8b5cf6', 0, 0, 1, NOW(), NOW());

-- =====================================================
-- 25. Courses
-- =====================================================
INSERT INTO Courses (Code, Name, Category, Description, Provider, DeliveryMethod, DurationHours, MaxParticipants, IsRecurring, RecurrenceMonths, CostPerParticipant, Currency, Prerequisites, IsMandatory, TargetAudience, ProvidesCertification, CertificateValidityMonths, IsActive, CreatedAt, UpdatedAt, CreatedByUserId) VALUES
('SAFE-001', 'Sicurezza Base', 'Safety', 'Corso base sicurezza sul lavoro', 'Internal', 'Classroom', 8, 20, 1, 12, 0, 'EUR', NULL, 1, 'Tutti i dipendenti', 1, 12, 1, NOW(), NOW(), 1),
('FORK-001', 'Patentino Muletto', 'Safety', 'Corso abilitazione carrelli elevatori', 'Centro Formazione Sicurezza', 'Classroom', 12, 8, 0, NULL, 350.00, 'EUR', NULL, 0, 'Operatori logistica', 1, 60, 1, NOW(), NOW(), 1),
('QUAL-001', 'Fondamenti ISO 9001', 'Quality', 'Introduzione alla norma ISO 9001', 'External Provider', 'Blended', 16, 15, 0, NULL, 500.00, 'EUR', NULL, 0, 'Team qualità', 1, 36, 1, NOW(), NOW(), 1);

-- =====================================================
-- 26. Trainings
-- =====================================================
INSERT INTO Trainings (CourseId, Title, Description, StartDate, EndDate, Location, OnlineLink, InstructorName, InstructorEmail, MaxParticipants, EnrolledCount, EnrollmentDeadline, Status, CompletionRate, TotalCost, AverageRating, Feedback, CreatedAt, UpdatedAt, CreatedByUserId) VALUES
(1, 'Sicurezza Base - Edizione Gennaio 2024', 'Prima edizione anno 2024', '2024-01-15', '2024-01-15', 'Sede Centrale - Aula Formazione', NULL, 'Ing. Marco Sicurezza', 'marco.sicurezza@safety.com', 20, 18, '2024-01-10', 'Completed', 100.0, 0, 4.5, 'Ottima partecipazione', NOW(), NOW(), 1),
(2, 'Patentino Muletto - Marzo 2024', NULL, '2024-03-10', '2024-03-12', 'Stabilimento Produzione', NULL, 'Istruttore Certificato', NULL, 8, 6, '2024-03-05', 'Completed', 100.0, 2100.00, 4.8, NULL, NOW(), NOW(), 1);

SELECT 'Additional tables populated successfully!' AS Result;
SELECT COUNT(*) AS TimeEntries FROM TimeEntries;
SELECT COUNT(*) AS PPETypes FROM PPETypes;
SELECT COUNT(*) AS PPEItems FROM PPEItems;
SELECT COUNT(*) AS OvertimeRecords FROM OvertimeRecords;
SELECT COUNT(*) AS LeaveRequests FROM LeaveRequests;
SELECT COUNT(*) AS Projects FROM Projects;
