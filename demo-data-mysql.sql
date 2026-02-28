-- =====================================================
-- SmartTimbra - Demo Data for MySQL
-- =====================================================
-- Execute this script on your MySQL database
-- Server: 192.168.200.187:3306
-- Database: BadgeSystemDB
-- User: sviluppo
-- =====================================================

USE BadgeSystemDB;

-- Disable foreign key checks temporarily
SET FOREIGN_KEY_CHECKS = 0;

-- Clear existing data (in correct order to avoid FK violations)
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
DELETE FROM VehicleAssignments;
DELETE FROM Vehicles;
DELETE FROM UserSites;
DELETE FROM UserGroups;
DELETE FROM EmployeeGroups;
DELETE FROM Sites;
DELETE FROM WorkScheduleRules;
DELETE FROM WorkSchedules;
DELETE FROM HRSettings;
DELETE FROM WorkSessions;
DELETE FROM TimeEntries;
DELETE FROM PhysicalBadges;
DELETE FROM Users;
DELETE FROM Departments;

-- Re-enable foreign key checks
SET FOREIGN_KEY_CHECKS = 1;

-- =====================================================
-- 1. Departments
-- =====================================================
INSERT INTO Departments (Id, Name, Description, CreatedAt, UpdatedAt, ManagerId) VALUES
(1, 'Amministrazione', 'Dipartimento Amministrativo e Risorse Umane', NOW(), NOW(), NULL),
(2, 'Produzione', 'Dipartimento Produzione e Manufacturing', NOW(), NOW(), NULL),
(3, 'Logistica', 'Dipartimento Logistica e Magazzino', NOW(), NOW(), NULL),
(4, 'Qualità', 'Controllo Qualità e Certificazioni', NOW(), NOW(), NULL),
(5, 'Manutenzione', 'Manutenzione Impianti e Facilities', NOW(), NOW(), NULL),
(6, 'IT', 'Information Technology', NOW(), NOW(), NULL);

-- =====================================================
-- 2. Users
-- =====================================================
INSERT INTO Users (Id, Username, Email, PasswordHash, FirstName, LastName, BadgeCode, Role, DepartmentId, IsActive, CreatedAt, UpdatedAt) VALUES
-- Admin
(1, 'admin', 'admin@smarttimbra.com', '$2a$11$ZjT8r5qKpLh0L3pZqR8rKuYQF8Q3XkqW5ZqXxMqWpKqXpZqR8rKuYQ', 'Mario', 'Rossi', 'BADGE001', 'Admin', 1, 1, NOW(), NOW()),
-- Managers
(2, 'g.bianchi', 'g.bianchi@smarttimbra.com', '$2a$11$ZjT8r5qKpLh0L3pZqR8rKuYQF8Q3XkqW5ZqXxMqWpKqXpZqR8rKuYQ', 'Giuseppe', 'Bianchi', 'BADGE002', 'Manager', 2, 1, NOW(), NOW()),
(3, 'l.verdi', 'l.verdi@smarttimbra.com', '$2a$11$ZjT8r5qKpLh0L3pZqR8rKuYQF8Q3XkqW5ZqXxMqWpKqXpZqR8rKuYQ', 'Laura', 'Verdi', 'BADGE003', 'Manager', 3, 1, NOW(), NOW()),
(4, 'a.neri', 'a.neri@smarttimbra.com', '$2a$11$ZjT8r5qKpLh0L3pZqR8rKuYQF8Q3XkqW5ZqXxMqWpKqXpZqR8rKuYQ', 'Andrea', 'Neri', 'BADGE004', 'Manager', 4, 1, NOW(), NOW()),
-- Employees - Produzione
(5, 'p.ferrari', 'p.ferrari@smarttimbra.com', '$2a$11$ZjT8r5qKpLh0L3pZqR8rKuYQF8Q3XkqW5ZqXxMqWpKqXpZqR8rKuYQ', 'Paolo', 'Ferrari', 'BADGE005', 'Employee', 2, 1, NOW(), NOW()),
(6, 'm.colombo', 'm.colombo@smarttimbra.com', '$2a$11$ZjT8r5qKpLh0L3pZqR8rKuYQF8Q3XkqW5ZqXxMqWpKqXpZqR8rKuYQ', 'Marco', 'Colombo', 'BADGE006', 'Employee', 2, 1, NOW(), NOW()),
(7, 's.ricci', 's.ricci@smarttimbra.com', '$2a$11$ZjT8r5qKpLh0L3pZqR8rKuYQF8Q3XkqW5ZqXxMqWpKqXpZqR8rKuYQ', 'Sara', 'Ricci', 'BADGE007', 'Employee', 2, 1, NOW(), NOW()),
(8, 'f.marino', 'f.marino@smarttimbra.com', '$2a$11$ZjT8r5qKpLh0L3pZqR8rKuYQF8Q3XkqW5ZqXxMqWpKqXpZqR8rKuYQ', 'Francesco', 'Marino', 'BADGE008', 'Employee', 2, 1, NOW(), NOW()),
-- Employees - Logistica
(9, 'g.greco', 'g.greco@smarttimbra.com', '$2a$11$ZjT8r5qKpLh0L3pZqR8rKuYQF8Q3XkqW5ZqXxMqWpKqXpZqR8rKuYQ', 'Giovanni', 'Greco', 'BADGE009', 'Employee', 3, 1, NOW(), NOW()),
(10, 'c.conti', 'c.conti@smarttimbra.com', '$2a$11$ZjT8r5qKpLh0L3pZqR8rKuYQF8Q3XkqW5ZqXxMqWpKqXpZqR8rKuYQ', 'Chiara', 'Conti', 'BADGE010', 'Employee', 3, 1, NOW(), NOW()),
(11, 'r.bruno', 'r.bruno@smarttimbra.com', '$2a$11$ZjT8r5qKpLh0L3pZqR8rKuYQF8Q3XkqW5ZqXxMqWpKqXpZqR8rKuYQ', 'Roberto', 'Bruno', 'BADGE011', 'Employee', 3, 1, NOW(), NOW()),
-- Employees - Qualità
(12, 'e.gallo', 'e.gallo@smarttimbra.com', '$2a$11$ZjT8r5qKpLh0L3pZqR8rKuYQF8Q3XkqW5ZqXxMqWpKqXpZqR8rKuYQ', 'Elena', 'Gallo', 'BADGE012', 'Employee', 4, 1, NOW(), NOW()),
(13, 'd.costa', 'd.costa@smarttimbra.com', '$2a$11$ZjT8r5qKpLh0L3pZqR8rKuYQF8Q3XkqW5ZqXxMqWpKqXpZqR8rKuYQ', 'Daniela', 'Costa', 'BADGE013', 'Employee', 4, 1, NOW(), NOW()),
-- Employees - Manutenzione
(14, 'l.esposito', 'l.esposito@smarttimbra.com', '$2a$11$ZjT8r5qKpLh0L3pZqR8rKuYQF8Q3XkqW5ZqXxMqWpKqXpZqR8rKuYQ', 'Luca', 'Esposito', 'BADGE014', 'Employee', 5, 1, NOW(), NOW()),
(15, 'a.romano', 'a.romano@smarttimbra.com', '$2a$11$ZjT8r5qKpLh0L3pZqR8rKuYQF8Q3XkqW5ZqXxMqWpKqXpZqR8rKuYQ', 'Alessandro', 'Romano', 'BADGE015', 'Employee', 5, 1, NOW(), NOW()),
-- Employees - IT
(16, 's.fontana', 's.fontana@smarttimbra.com', '$2a$11$ZjT8r5qKpLh0L3pZqR8rKuYQF8Q3XkqW5ZqXxMqWpKqXpZqR8rKuYQ', 'Silvia', 'Fontana', 'BADGE016', 'Employee', 6, 1, NOW(), NOW());

-- Update department managers
UPDATE Departments SET ManagerId = 2 WHERE Id = 2;
UPDATE Departments SET ManagerId = 3 WHERE Id = 3;
UPDATE Departments SET ManagerId = 4 WHERE Id = 4;

-- =====================================================
-- 3. Physical Badges
-- =====================================================
INSERT INTO PhysicalBadges (Id, BadgeCode, UserId, Status, IssuedDate, ExpiryDate, Notes, CreatedAt, UpdatedAt) VALUES
(1, 'BADGE001', 1, 'Active', '2024-01-01', '2026-01-01', 'Badge amministratore principale', NOW(), NOW()),
(2, 'BADGE002', 2, 'Active', '2024-01-01', '2026-01-01', 'Badge manager produzione', NOW(), NOW()),
(3, 'BADGE003', 3, 'Active', '2024-01-01', '2026-01-01', 'Badge manager logistica', NOW(), NOW()),
(4, 'BADGE004', 4, 'Active', '2024-01-01', '2026-01-01', 'Badge manager qualità', NOW(), NOW()),
(5, 'BADGE005', 5, 'Active', '2024-02-01', '2026-02-01', NULL, NOW(), NOW()),
(6, 'BADGE006', 6, 'Active', '2024-02-01', '2026-02-01', NULL, NOW(), NOW()),
(7, 'BADGE007', 7, 'Active', '2024-02-15', '2026-02-15', NULL, NOW(), NOW()),
(8, 'BADGE008', 8, 'Active', '2024-03-01', '2026-03-01', NULL, NOW(), NOW()),
(9, 'BADGE009', 9, 'Active', '2024-03-01', '2026-03-01', NULL, NOW(), NOW()),
(10, 'BADGE010', 10, 'Active', '2024-03-15', '2026-03-15', NULL, NOW(), NOW()),
(11, 'BADGE011', 11, 'Active', '2024-04-01', '2026-04-01', NULL, NOW(), NOW()),
(12, 'BADGE012', 12, 'Active', '2024-04-01', '2026-04-01', NULL, NOW(), NOW()),
(13, 'BADGE013', 13, 'Active', '2024-04-15', '2026-04-15', NULL, NOW(), NOW()),
(14, 'BADGE014', 14, 'Active', '2024-05-01', '2026-05-01', NULL, NOW(), NOW()),
(15, 'BADGE015', 15, 'Active', '2024-05-01', '2026-05-01', NULL, NOW(), NOW()),
(16, 'BADGE016', 16, 'Active', '2024-05-15', '2026-05-15', NULL, NOW(), NOW());

-- =====================================================
-- 4. Sites (Sedi Aziendali)
-- =====================================================
INSERT INTO Sites (Id, Name, Code, Address, City, PostalCode, Country, Latitude, Longitude, SiteManagerId, IsActive, Notes, CreatedAt, UpdatedAt) VALUES
(1, 'Sede Centrale', 'HQ', 'Via Roma 100', 'Milano', '20100', 'Italia', 45.4642, 9.1900, 1, 1, 'Sede principale con uffici amministrativi', NOW(), NOW()),
(2, 'Stabilimento Produzione Nord', 'PROD-N', 'Via Industria 50', 'Torino', '10100', 'Italia', 45.0703, 7.6869, 2, 1, 'Stabilimento produttivo principale', NOW(), NOW()),
(3, 'Magazzino Logistico', 'LOG-1', 'Via Logistica 25', 'Bologna', '40100', 'Italia', 44.4949, 11.3426, 3, 1, 'Centro logistico e magazzino principale', NOW(), NOW()),
(4, 'Centro Qualità', 'QA-1', 'Viale Certificazione 10', 'Firenze', '50100', 'Italia', 43.7696, 11.2558, 4, 1, 'Laboratorio controllo qualità', NOW(), NOW());

-- =====================================================
-- 5. Employee Groups
-- =====================================================
INSERT INTO EmployeeGroups (Id, Name, Description, GroupLeaderId, DefaultSiteId, IsActive, CreatedAt, UpdatedAt) VALUES
(1, 'Turno Mattina Produzione', 'Operatori turno mattutino 06:00-14:00', 2, 2, 1, NOW(), NOW()),
(2, 'Turno Pomeriggio Produzione', 'Operatori turno pomeridiano 14:00-22:00', 2, 2, 1, NOW(), NOW()),
(3, 'Team Logistica', 'Squadra logistica e magazzino', 3, 3, 1, NOW(), NOW()),
(4, 'Team Qualità', 'Ispettori controllo qualità', 4, 4, 1, NOW(), NOW()),
(5, 'Squadra Manutenzione', 'Tecnici manutenzione impianti', NULL, 2, 1, NOW(), NOW());

-- =====================================================
-- 6. User Groups (Many-to-Many)
-- =====================================================
INSERT INTO UserGroups (UserId, EmployeeGroupId, JoinedDate, Notes) VALUES
(5, 1, '2024-02-01', NULL),
(6, 1, '2024-02-01', NULL),
(7, 2, '2024-02-15', NULL),
(8, 2, '2024-03-01', NULL),
(9, 3, '2024-03-01', NULL),
(10, 3, '2024-03-15', NULL),
(11, 3, '2024-04-01', NULL),
(12, 4, '2024-04-01', NULL),
(13, 4, '2024-04-15', NULL),
(14, 5, '2024-05-01', NULL),
(15, 5, '2024-05-01', NULL);

-- =====================================================
-- 7. User Sites
-- =====================================================
INSERT INTO UserSites (UserId, SiteId, IsPrimary, AssignedDate, Notes) VALUES
(1, 1, 1, '2024-01-01', 'Amministratore presso sede centrale'),
(2, 2, 1, '2024-01-01', 'Manager stabilimento'),
(5, 2, 1, '2024-02-01', NULL),
(6, 2, 1, '2024-02-01', NULL),
(7, 2, 1, '2024-02-15', NULL),
(8, 2, 1, '2024-03-01', NULL),
(3, 3, 1, '2024-01-01', 'Responsabile logistica'),
(9, 3, 1, '2024-03-01', NULL),
(10, 3, 1, '2024-03-15', NULL),
(11, 3, 1, '2024-04-01', NULL),
(4, 4, 1, '2024-01-01', 'Responsabile qualità'),
(12, 4, 1, '2024-04-01', NULL),
(13, 4, 1, '2024-04-15', NULL),
(14, 2, 1, '2024-05-01', 'Manutentore stabilimento'),
(15, 2, 1, '2024-05-01', 'Manutentore stabilimento');

-- =====================================================
-- 8. Vehicles
-- =====================================================
INSERT INTO Vehicles (Id, LicensePlate, Brand, Model, Year, VehicleType, Status, CurrentSiteId, PurchaseDate, LastMaintenanceDate, NextMaintenanceDate, InsuranceExpiryDate, RegistrationExpiryDate, Notes, IsActive, CreatedAt, UpdatedAt) VALUES
(1, 'AB123CD', 'Fiat', 'Ducato', 2022, 'Van', 'Available', 3, '2022-01-15', '2024-10-01', '2025-04-01', '2025-12-31', '2025-06-30', 'Furgone logistica principale', 1, NOW(), NOW()),
(2, 'EF456GH', 'Ford', 'Transit', 2023, 'Van', 'InUse', 2, '2023-03-20', '2024-09-15', '2025-03-15', '2025-11-30', '2025-05-31', 'Furgone produzione', 1, NOW(), NOW()),
(3, 'IJ789KL', 'Toyota', 'Hilux', 2021, 'Pickup', 'Available', 2, '2021-06-10', '2024-08-20', '2025-02-20', '2025-10-31', '2025-04-30', 'Pickup manutenzione', 1, NOW(), NOW()),
(4, 'MN012OP', 'Volkswagen', 'Caddy', 2023, 'Van', 'Available', 1, '2023-09-05', '2024-11-01', '2025-05-01', '2026-01-31', '2025-07-31', 'Furgone sede centrale', 1, NOW(), NOW()),
(5, 'QR345ST', 'Renault', 'Master', 2022, 'Van', 'Maintenance', 3, '2022-07-12', '2024-10-10', '2025-04-10', '2025-12-15', '2025-06-15', 'In manutenzione straordinaria', 1, NOW(), NOW());

-- =====================================================
-- 9. Vehicle Assignments
-- =====================================================
INSERT INTO VehicleAssignments (VehicleId, UserId, AssignedAt, ReturnedAt, Notes, AssignedByUserId) VALUES
(2, 5, '2024-11-01 08:00:00', NULL, 'Assegnazione corrente per trasporti produzione', 2),
(1, 9, '2024-10-15 07:30:00', '2024-10-31 18:00:00', 'Consegne ottobre', 3),
(3, 14, '2024-10-01 08:00:00', '2024-10-15 17:00:00', 'Interventi manutenzione', 2);

-- =====================================================
-- 10. Work Schedules
-- =====================================================
INSERT INTO WorkSchedules (Name, UserId, EffectiveFrom, EffectiveTo, WeeklyHours, IsActive, Notes, CreatedAt, UpdatedAt) VALUES
('Full Time Standard - Admin', 1, '2024-01-01', NULL, 40, 1, 'Orario standard amministrazione', NOW(), NOW()),
('Full Time Standard - Manager Prod', 2, '2024-01-01', NULL, 40, 1, 'Orario standard manager', NOW(), NOW()),
('Full Time Standard - Manager Log', 3, '2024-01-01', NULL, 40, 1, 'Orario standard manager', NOW(), NOW()),
('Full Time Standard - Manager QA', 4, '2024-01-01', NULL, 40, 1, 'Orario standard manager', NOW(), NOW()),
('Turno Mattina 06-14', 5, '2024-02-01', NULL, 40, 1, 'Turno mattutino produzione', NOW(), NOW()),
('Turno Mattina 06-14', 6, '2024-02-01', NULL, 40, 1, 'Turno mattutino produzione', NOW(), NOW()),
('Turno Pomeriggio 14-22', 7, '2024-02-15', NULL, 40, 1, 'Turno pomeridiano produzione', NOW(), NOW()),
('Turno Pomeriggio 14-22', 8, '2024-03-01', NULL, 40, 1, 'Turno pomeridiano produzione', NOW(), NOW()),
('Orario Logistica 07-16', 9, '2024-03-01', NULL, 40, 1, 'Orario logistica', NOW(), NOW()),
('Orario Logistica 07-16', 10, '2024-03-15', NULL, 40, 1, 'Orario logistica', NOW(), NOW()),
('Orario Logistica 07-16', 11, '2024-04-01', NULL, 40, 1, 'Orario logistica', NOW(), NOW()),
('Orario Qualità 08-17', 12, '2024-04-01', NULL, 38, 1, 'Orario controllo qualità', NOW(), NOW()),
('Orario Qualità 08-17', 13, '2024-04-15', NULL, 38, 1, 'Orario controllo qualità', NOW(), NOW()),
('Orario Manutenzione', 14, '2024-05-01', NULL, 40, 1, 'Orario manutenzione', NOW(), NOW()),
('Orario Manutenzione', 15, '2024-05-01', NULL, 40, 1, 'Orario manutenzione', NOW(), NOW()),
('Orario IT', 16, '2024-05-15', NULL, 38, 1, 'Orario IT', NOW(), NOW());

-- =====================================================
-- 11. Work Schedule Rules (solo per alcuni orari come esempio)
-- =====================================================
-- Admin (Lun-Ven 09:00-18:00, 1h pausa)
INSERT INTO WorkScheduleRules (WorkScheduleId, DayOfWeek, StartTime, EndTime, BreakMinutes, IsWorkingDay) VALUES
(1, 1, '09:00:00', '18:00:00', 60, 1),
(1, 2, '09:00:00', '18:00:00', 60, 1),
(1, 3, '09:00:00', '18:00:00', 60, 1),
(1, 4, '09:00:00', '18:00:00', 60, 1),
(1, 5, '09:00:00', '18:00:00', 60, 1),
(1, 6, NULL, NULL, 0, 0),
(1, 0, NULL, NULL, 0, 0);

-- Turno Mattina (Lun-Ven 06:00-14:00, 30min pausa)
INSERT INTO WorkScheduleRules (WorkScheduleId, DayOfWeek, StartTime, EndTime, BreakMinutes, IsWorkingDay) VALUES
(5, 1, '06:00:00', '14:00:00', 30, 1),
(5, 2, '06:00:00', '14:00:00', 30, 1),
(5, 3, '06:00:00', '14:00:00', 30, 1),
(5, 4, '06:00:00', '14:00:00', 30, 1),
(5, 5, '06:00:00', '14:00:00', 30, 1),
(5, 6, NULL, NULL, 0, 0),
(5, 0, NULL, NULL, 0, 0);

-- =====================================================
-- 12. Time Entries (ultimi 7 giorni - solo giorni lavorativi)
-- =====================================================
-- Giorno -6 (se lavorativo)
INSERT INTO TimeEntries (UserId, Timestamp, EntryType, BadgeCode, Location, Notes, CreatedAt) VALUES
(1, DATE_ADD(CURDATE(), INTERVAL -6 DAY) + INTERVAL 9 HOUR, 'Entry', 'BADGE001', 'Sede Centrale', NULL, NOW()),
(1, DATE_ADD(CURDATE(), INTERVAL -6 DAY) + INTERVAL 18 HOUR, 'Exit', 'BADGE001', 'Sede Centrale', NULL, NOW()),
(5, DATE_ADD(CURDATE(), INTERVAL -6 DAY) + INTERVAL 6 HOUR, 'Entry', 'BADGE005', 'Stabilimento Produzione', NULL, NOW()),
(5, DATE_ADD(CURDATE(), INTERVAL -6 DAY) + INTERVAL 14 HOUR, 'Exit', 'BADGE005', 'Stabilimento Produzione', NULL, NOW());

-- Giorno -5
INSERT INTO TimeEntries (UserId, Timestamp, EntryType, BadgeCode, Location, Notes, CreatedAt) VALUES
(1, DATE_ADD(CURDATE(), INTERVAL -5 DAY) + INTERVAL 9 HOUR, 'Entry', 'BADGE001', 'Sede Centrale', NULL, NOW()),
(1, DATE_ADD(CURDATE(), INTERVAL -5 DAY) + INTERVAL 18 HOUR, 'Exit', 'BADGE001', 'Sede Centrale', NULL, NOW()),
(5, DATE_ADD(CURDATE(), INTERVAL -5 DAY) + INTERVAL 6 HOUR, 'Entry', 'BADGE005', 'Stabilimento Produzione', NULL, NOW()),
(5, DATE_ADD(CURDATE(), INTERVAL -5 DAY) + INTERVAL 14 HOUR, 'Exit', 'BADGE005', 'Stabilimento Produzione', NULL, NOW()),
(6, DATE_ADD(CURDATE(), INTERVAL -5 DAY) + INTERVAL 6 HOUR, 'Entry', 'BADGE006', 'Stabilimento Produzione', NULL, NOW()),
(6, DATE_ADD(CURDATE(), INTERVAL -5 DAY) + INTERVAL 14 HOUR, 'Exit', 'BADGE006', 'Stabilimento Produzione', NULL, NOW());

-- Giorno -4
INSERT INTO TimeEntries (UserId, Timestamp, EntryType, BadgeCode, Location, Notes, CreatedAt) VALUES
(1, DATE_ADD(CURDATE(), INTERVAL -4 DAY) + INTERVAL 9 HOUR, 'Entry', 'BADGE001', 'Sede Centrale', NULL, NOW()),
(1, DATE_ADD(CURDATE(), INTERVAL -4 DAY) + INTERVAL 18 HOUR, 'Exit', 'BADGE001', 'Sede Centrale', NULL, NOW()),
(7, DATE_ADD(CURDATE(), INTERVAL -4 DAY) + INTERVAL 14 HOUR, 'Entry', 'BADGE007', 'Stabilimento Produzione', NULL, NOW()),
(7, DATE_ADD(CURDATE(), INTERVAL -4 DAY) + INTERVAL 22 HOUR, 'Exit', 'BADGE007', 'Stabilimento Produzione', NULL, NOW()),
(9, DATE_ADD(CURDATE(), INTERVAL -4 DAY) + INTERVAL 7 HOUR, 'Entry', 'BADGE009', 'Magazzino Logistico', NULL, NOW()),
(9, DATE_ADD(CURDATE(), INTERVAL -4 DAY) + INTERVAL 16 HOUR, 'Exit', 'BADGE009', 'Magazzino Logistico', NULL, NOW());

-- Giorno -3
INSERT INTO TimeEntries (UserId, Timestamp, EntryType, BadgeCode, Location, Notes, CreatedAt) VALUES
(1, DATE_ADD(CURDATE(), INTERVAL -3 DAY) + INTERVAL 9 HOUR, 'Entry', 'BADGE001', 'Sede Centrale', NULL, NOW()),
(1, DATE_ADD(CURDATE(), INTERVAL -3 DAY) + INTERVAL 18 HOUR, 'Exit', 'BADGE001', 'Sede Centrale', NULL, NOW()),
(5, DATE_ADD(CURDATE(), INTERVAL -3 DAY) + INTERVAL 6 HOUR, 'Entry', 'BADGE005', 'Stabilimento Produzione', NULL, NOW()),
(5, DATE_ADD(CURDATE(), INTERVAL -3 DAY) + INTERVAL 14 HOUR, 'Exit', 'BADGE005', 'Stabilimento Produzione', NULL, NOW());

-- Giorno -2
INSERT INTO TimeEntries (UserId, Timestamp, EntryType, BadgeCode, Location, Notes, CreatedAt) VALUES
(1, DATE_ADD(CURDATE(), INTERVAL -2 DAY) + INTERVAL 9 HOUR, 'Entry', 'BADGE001', 'Sede Centrale', NULL, NOW()),
(1, DATE_ADD(CURDATE(), INTERVAL -2 DAY) + INTERVAL 18 HOUR, 'Exit', 'BADGE001', 'Sede Centrale', NULL, NOW()),
(6, DATE_ADD(CURDATE(), INTERVAL -2 DAY) + INTERVAL 6 HOUR, 'Entry', 'BADGE006', 'Stabilimento Produzione', NULL, NOW()),
(6, DATE_ADD(CURDATE(), INTERVAL -2 DAY) + INTERVAL 14 HOUR, 'Exit', 'BADGE006', 'Stabilimento Produzione', NULL, NOW());

-- Giorno -1
INSERT INTO TimeEntries (UserId, Timestamp, EntryType, BadgeCode, Location, Notes, CreatedAt) VALUES
(1, DATE_ADD(CURDATE(), INTERVAL -1 DAY) + INTERVAL 9 HOUR, 'Entry', 'BADGE001', 'Sede Centrale', NULL, NOW()),
(1, DATE_ADD(CURDATE(), INTERVAL -1 DAY) + INTERVAL 18 HOUR, 'Exit', 'BADGE001', 'Sede Centrale', NULL, NOW()),
(5, DATE_ADD(CURDATE(), INTERVAL -1 DAY) + INTERVAL 6 HOUR, 'Entry', 'BADGE005', 'Stabilimento Produzione', NULL, NOW()),
(5, DATE_ADD(CURDATE(), INTERVAL -1 DAY) + INTERVAL 14 HOUR, 'Exit', 'BADGE005', 'Stabilimento Produzione', NULL, NOW()),
(9, DATE_ADD(CURDATE(), INTERVAL -1 DAY) + INTERVAL 7 HOUR, 'Entry', 'BADGE009', 'Magazzino Logistico', NULL, NOW()),
(9, DATE_ADD(CURDATE(), INTERVAL -1 DAY) + INTERVAL 16 HOUR, 'Exit', 'BADGE009', 'Magazzino Logistico', NULL, NOW());

-- Oggi
INSERT INTO TimeEntries (UserId, Timestamp, EntryType, BadgeCode, Location, Notes, CreatedAt) VALUES
(1, CURDATE() + INTERVAL 9 HOUR, 'Entry', 'BADGE001', 'Sede Centrale', NULL, NOW()),
(5, CURDATE() + INTERVAL 6 HOUR, 'Entry', 'BADGE005', 'Stabilimento Produzione', NULL, NOW()),
(9, CURDATE() + INTERVAL 7 HOUR, 'Entry', 'BADGE009', 'Magazzino Logistico', NULL, NOW());

-- =====================================================
-- 13. PPE Types
-- =====================================================
INSERT INTO PPETypes (Name, Category, AverageLifespanMonths, IsMandatory, CertificationStandard, IsActive, CreatedAt, UpdatedAt) VALUES
('Casco di Sicurezza', 'Head', 36, 1, 'EN 397', 1, NOW(), NOW()),
('Occhiali Protettivi', 'Eyes', 24, 1, 'EN 166', 1, NOW(), NOW()),
('Tappi Auricolari', 'Ears', 3, 1, 'EN 352-2', 1, NOW(), NOW()),
('Guanti Anticalore', 'Hands', 6, 1, 'EN 407', 1, NOW(), NOW()),
('Scarpe Antinfortunistiche S3', 'Feet', 18, 1, 'EN ISO 20345', 1, NOW(), NOW()),
('Giubbotto Alta Visibilità', 'Body', 24, 1, 'EN ISO 20471', 1, NOW(), NOW()),
('Mascherina FFP2', 'Respiratory', 1, 1, 'EN 149', 1, NOW(), NOW()),
('Imbracatura Anticaduta', 'Fall Protection', 60, 0, 'EN 361', 1, NOW(), NOW());

-- =====================================================
-- 14. PPE Items
-- =====================================================
INSERT INTO PPEItems (PPETypeId, SerialNumber, Size, PurchaseDate, ExpiryDate, Status, Condition, Location, Notes, CreatedAt, UpdatedAt) VALUES
(1, 'CASCO-001', 'Universal', '2024-01-15', '2027-01-15', 'Assigned', 'Good', 'Stabilimento Produzione', NULL, NOW(), NOW()),
(1, 'CASCO-002', 'Universal', '2024-01-15', '2027-01-15', 'Assigned', 'Good', 'Stabilimento Produzione', NULL, NOW(), NOW()),
(1, 'CASCO-003', 'Universal', '2024-01-15', '2027-01-15', 'InStock', 'New', 'Magazzino DPI', NULL, NOW(), NOW()),
(1, 'CASCO-004', 'Universal', '2024-01-15', '2027-01-15', 'InStock', 'New', 'Magazzino DPI', NULL, NOW(), NOW()),
(2, 'OCCH-001', 'Universal', '2024-02-01', '2026-02-01', 'Assigned', 'Good', 'Stabilimento Produzione', NULL, NOW(), NOW()),
(2, 'OCCH-002', 'Universal', '2024-02-01', '2026-02-01', 'Assigned', 'Good', 'Lab Qualità', NULL, NOW(), NOW()),
(2, 'OCCH-003', 'Universal', '2024-02-01', '2026-02-01', 'InStock', 'New', 'Magazzino DPI', NULL, NOW(), NOW()),
(5, 'SCARPE-001', '42', '2024-03-01', '2025-09-01', 'Assigned', 'Good', NULL, NOW(), NOW()),
(5, 'SCARPE-002', '43', '2024-03-01', '2025-09-01', 'Assigned', 'Good', NULL, NOW(), NOW()),
(5, 'SCARPE-003', '41', '2024-03-01', '2025-09-01', 'Assigned', 'Fair', NULL, NOW(), NOW()),
(5, 'SCARPE-004', '44', '2024-03-01', '2025-09-01', 'InStock', 'New', 'Magazzino DPI', NULL, NOW(), NOW()),
(6, 'GIUB-001', 'L', '2024-01-10', '2026-01-10', 'Assigned', 'Good', NULL, NOW(), NOW()),
(6, 'GIUB-002', 'M', '2024-01-10', '2026-01-10', 'Assigned', 'Good', NULL, NOW(), NOW()),
(6, 'GIUB-003', 'XL', '2024-01-10', '2026-01-10', 'InStock', 'New', 'Magazzino DPI', NULL, NOW(), NOW());

-- =====================================================
-- 15. PPE Assignments
-- =====================================================
INSERT INTO PPEAssignments (PPEItemId, UserId, AssignedDate, ReturnedDate, Status, AssignedById, Notes, CreatedAt, UpdatedAt) VALUES
(1, 5, '2024-02-01', NULL, 'Active', 2, 'Assegnazione permanente', NOW(), NOW()),
(2, 6, '2024-02-01', NULL, 'Active', 2, 'Assegnazione permanente', NOW(), NOW()),
(5, 5, '2024-02-01', NULL, 'Active', 2, NULL, NOW(), NOW()),
(6, 12, '2024-04-01', NULL, 'Active', 4, NULL, NOW(), NOW()),
(8, 5, '2024-03-01', NULL, 'Active', 2, NULL, NOW(), NOW()),
(9, 6, '2024-03-01', NULL, 'Active', 2, NULL, NOW(), NOW()),
(10, 9, '2024-03-01', NULL, 'Active', 3, NULL, NOW(), NOW()),
(12, 9, '2024-03-01', NULL, 'Active', 3, NULL, NOW(), NOW()),
(13, 10, '2024-03-15', NULL, 'Active', 3, NULL, NOW(), NOW());

-- =====================================================
-- 16. Overtime Records
-- =====================================================
INSERT INTO OvertimeRecords (UserId, Date, OvertimeMinutes, ApprovalStatus, ApprovedById, ApprovedAt, Notes, CreatedAt, UpdatedAt) VALUES
(5, DATE_ADD(CURDATE(), INTERVAL -30 DAY), 120, 'Approved', 2, DATE_ADD(DATE_ADD(CURDATE(), INTERVAL -30 DAY), INTERVAL 1 DAY), 'Straordinario per consegna urgente', NOW(), NOW()),
(7, DATE_ADD(CURDATE(), INTERVAL -28 DAY), 90, 'Approved', 2, DATE_ADD(DATE_ADD(CURDATE(), INTERVAL -28 DAY), INTERVAL 1 DAY), 'Completamento produzione', NOW(), NOW()),
(9, DATE_ADD(CURDATE(), INTERVAL -25 DAY), 60, 'Approved', 3, DATE_ADD(DATE_ADD(CURDATE(), INTERVAL -25 DAY), INTERVAL 1 DAY), 'Scarico merci extra', NOW(), NOW()),
(5, DATE_ADD(CURDATE(), INTERVAL -21 DAY), 120, 'Approved', 2, DATE_ADD(DATE_ADD(CURDATE(), INTERVAL -21 DAY), INTERVAL 1 DAY), 'Straordinario per consegna urgente', NOW(), NOW()),
(7, DATE_ADD(CURDATE(), INTERVAL -20 DAY), 90, 'Approved', 2, DATE_ADD(DATE_ADD(CURDATE(), INTERVAL -20 DAY), INTERVAL 1 DAY), 'Completamento produzione', NOW(), NOW()),
(5, DATE_ADD(CURDATE(), INTERVAL -15 DAY), 120, 'Approved', 2, DATE_ADD(DATE_ADD(CURDATE(), INTERVAL -15 DAY), INTERVAL 1 DAY), 'Straordinario per consegna urgente', NOW(), NOW()),
(9, DATE_ADD(CURDATE(), INTERVAL -10 DAY), 60, 'Approved', 3, DATE_ADD(DATE_ADD(CURDATE(), INTERVAL -10 DAY), INTERVAL 1 DAY), 'Scarico merci extra', NOW(), NOW()),
(7, DATE_ADD(CURDATE(), INTERVAL -8 DAY), 90, 'Approved', 2, DATE_ADD(DATE_ADD(CURDATE(), INTERVAL -8 DAY), INTERVAL 1 DAY), 'Completamento produzione', NOW(), NOW()),
(5, DATE_ADD(CURDATE(), INTERVAL -6 DAY), 120, 'Approved', 2, DATE_ADD(DATE_ADD(CURDATE(), INTERVAL -6 DAY), INTERVAL 1 DAY), 'Straordinario per consegna urgente', NOW(), NOW()),
(9, DATE_ADD(CURDATE(), INTERVAL -5 DAY), 60, 'Approved', 3, DATE_ADD(DATE_ADD(CURDATE(), INTERVAL -5 DAY), INTERVAL 1 DAY), 'Scarico merci extra', NOW(), NOW()),
-- Alcuni in attesa di approvazione
(5, CURDATE(), 60, 'Pending', NULL, NULL, 'In attesa approvazione', NOW(), NOW()),
(6, CURDATE(), 90, 'Pending', NULL, NULL, 'In attesa approvazione', NOW(), NOW());

-- =====================================================
-- 17. Leave Types
-- =====================================================
INSERT INTO LeaveTypes (Name, Code, Description, DefaultDaysPerYear, RequiresApproval, IsPaid, IsActive, Color, CreatedAt, UpdatedAt) VALUES
('Ferie', 'VAC', 'Ferie annuali retribuite', 22, 1, 1, 1, '#10b981', NOW(), NOW()),
('Permesso ROL', 'ROL', 'Riduzione Orario di Lavoro', 0, 1, 1, 1, '#3b82f6', NOW(), NOW()),
('Permesso Straordinario', 'PERM', 'Permesso straordinario retribuito', 3, 1, 1, 1, '#f59e0b', NOW(), NOW()),
('Malattia', 'SICK', 'Assenza per malattia', 0, 0, 1, 1, '#ef4444', NOW(), NOW()),
('Congedo Parentale', 'PAR', 'Congedo parentale', 0, 1, 1, 1, '#8b5cf6', NOW(), NOW());

-- =====================================================
-- 18. Leave Balances
-- =====================================================
INSERT INTO LeaveBalances (UserId, Year, VacationDaysTotal, VacationDaysUsed, ROLHoursTotal, ROLHoursUsed, PermitHoursTotal, PermitHoursUsed, OvertimeHoursTotal, OvertimeHoursUsed, CreatedAt, UpdatedAt)
SELECT Id, 2024, 22, 10, 88, 32, 24, 8, 0, 0, NOW(), NOW() FROM Users WHERE IsActive = 1;

INSERT INTO LeaveBalances (UserId, Year, VacationDaysTotal, VacationDaysUsed, ROLHoursTotal, ROLHoursUsed, PermitHoursTotal, PermitHoursUsed, OvertimeHoursTotal, OvertimeHoursUsed, CreatedAt, UpdatedAt)
SELECT Id, 2025, 22, 2, 88, 8, 24, 0, 0, 0, NOW(), NOW() FROM Users WHERE IsActive = 1;

-- =====================================================
-- 19. Leave Requests
-- =====================================================
INSERT INTO LeaveRequests (UserId, LeaveTypeId, StartDate, EndDate, TotalDays, TotalHours, Status, Reason, Notes, ApprovedByUserId, ApprovedAt, CreatedAt, UpdatedAt) VALUES
(5, 1, '2024-08-01', '2024-08-14', 10, 0, 'Approved', 'Ferie estive', NULL, 2, '2024-07-20', '2024-07-15', NOW()),
(9, 1, '2024-09-15', '2024-09-21', 5, 0, 'Approved', 'Ferie settembre', NULL, 3, '2024-09-01', '2024-08-25', NOW()),
(6, 1, '2024-12-23', '2025-01-06', 8, 0, 'Pending', 'Ferie natalizie', NULL, NULL, NULL, NOW(), NOW()),
(10, 1, '2024-12-27', '2025-01-03', 5, 0, 'Pending', 'Fine anno', NULL, NULL, NULL, NOW(), NOW()),
(7, 2, '2024-11-04', '2024-11-04', 0, 4, 'Approved', 'Visita medica', NULL, 2, '2024-11-03', '2024-11-01', NOW()),
(12, 2, '2024-10-15', '2024-10-15', 0, 8, 'Approved', 'Motivi personali', NULL, 4, '2024-10-10', '2024-10-08', NOW());

-- =====================================================
-- 20. Public Holidays 2024-2025
-- =====================================================
INSERT INTO PublicHolidays (Date, Year, Name, IsNational, Region, Notes, CreatedAt, UpdatedAt) VALUES
('2024-01-01', 2024, 'Capodanno', 1, NULL, NULL, NOW(), NOW()),
('2024-01-06', 2024, 'Epifania', 1, NULL, NULL, NOW(), NOW()),
('2024-04-01', 2024, 'Pasquetta', 1, NULL, NULL, NOW(), NOW()),
('2024-04-25', 2024, 'Liberazione', 1, NULL, NULL, NOW(), NOW()),
('2024-05-01', 2024, 'Festa del Lavoro', 1, NULL, NULL, NOW(), NOW()),
('2024-06-02', 2024, 'Festa della Repubblica', 1, NULL, NULL, NOW(), NOW()),
('2024-08-15', 2024, 'Ferragosto', 1, NULL, NULL, NOW(), NOW()),
('2024-11-01', 2024, 'Ognissanti', 1, NULL, NULL, NOW(), NOW()),
('2024-12-08', 2024, 'Immacolata', 1, NULL, NULL, NOW(), NOW()),
('2024-12-25', 2024, 'Natale', 1, NULL, NULL, NOW(), NOW()),
('2024-12-26', 2024, 'Santo Stefano', 1, NULL, NULL, NOW(), NOW()),
('2025-01-01', 2025, 'Capodanno', 1, NULL, NULL, NOW(), NOW()),
('2025-01-06', 2025, 'Epifania', 1, NULL, NULL, NOW(), NOW()),
('2025-04-21', 2025, 'Pasquetta', 1, NULL, NULL, NOW(), NOW()),
('2025-04-25', 2025, 'Liberazione', 1, NULL, NULL, NOW(), NOW()),
('2025-05-01', 2025, 'Festa del Lavoro', 1, NULL, NULL, NOW(), NOW()),
('2025-06-02', 2025, 'Festa della Repubblica', 1, NULL, NULL, NOW(), NOW()),
('2025-08-15', 2025, 'Ferragosto', 1, NULL, NULL, NOW(), NOW()),
('2025-11-01', 2025, 'Ognissanti', 1, NULL, NULL, NOW(), NOW()),
('2025-12-08', 2025, 'Immacolata', 1, NULL, NULL, NOW(), NOW()),
('2025-12-25', 2025, 'Natale', 1, NULL, NULL, NOW(), NOW()),
('2025-12-26', 2025, 'Santo Stefano', 1, NULL, NULL, NOW(), NOW());

-- =====================================================
-- 21. Certification Types
-- =====================================================
INSERT INTO CertificationTypes (Name, Code, Category, Description, ValidityMonths, IsMandatory, RequiresRenewal, IsActive, CreatedAt, UpdatedAt) VALUES
('Patentino Muletto', 'FORK', 'Safety', 'Abilitazione alla guida di carrelli elevatori', 60, 1, 1, 1, NOW(), NOW()),
('Primo Soccorso', 'FIRST-AID', 'Safety', 'Corso di primo soccorso aziendale', 36, 1, 1, 1, NOW(), NOW()),
('Antincendio Rischio Medio', 'FIRE-M', 'Safety', 'Addetto antincendio rischio medio', 36, 1, 1, 1, NOW(), NOW()),
('Lavori in Quota', 'HEIGHT', 'Safety', 'Abilitazione lavori in quota', 48, 0, 1, 1, NOW(), NOW()),
('ISO 9001 Auditor', 'ISO9001', 'Quality', 'Auditor interno ISO 9001', 24, 0, 1, 1, NOW(), NOW());

-- =====================================================
-- 22. Employee Certifications
-- =====================================================
INSERT INTO EmployeeCertifications (UserId, CertificationTypeId, CertificationNumber, IssueDate, ExpiryDate, IssuingAuthority, Status, Notes, CreatedAt, UpdatedAt, CreatedById) VALUES
(9, 1, 'FORK-2024-001', '2024-03-15', '2029-03-15', 'Centro Formazione Sicurezza', 'Active', NULL, NOW(), NOW(), 3),
(10, 1, 'FORK-2024-002', '2024-04-01', '2029-04-01', 'Centro Formazione Sicurezza', 'Active', NULL, NOW(), NOW(), 3),
(11, 1, 'FORK-2023-010', '2023-06-15', '2028-06-15', 'Centro Formazione Sicurezza', 'Active', NULL, NOW(), NOW(), 3),
(2, 2, 'PS-2024-001', '2024-02-01', '2027-02-01', 'Croce Rossa Italiana', 'Active', NULL, NOW(), NOW(), 1),
(5, 2, 'PS-2024-005', '2024-03-10', '2027-03-10', 'Croce Rossa Italiana', 'Active', NULL, NOW(), NOW(), 2),
(9, 2, 'PS-2024-008', '2024-04-05', '2027-04-05', 'Croce Rossa Italiana', 'Active', NULL, NOW(), NOW(), 3),
(2, 3, 'AI-2024-001', '2024-02-15', '2027-02-15', 'Vigili del Fuoco', 'Active', NULL, NOW(), NOW(), 1),
(6, 3, 'AI-2024-003', '2024-03-20', '2027-03-20', 'Vigili del Fuoco', 'Active', NULL, NOW(), NOW(), 2),
(4, 5, 'ISO-2023-015', '2023-11-10', '2025-11-10', 'CEPAS', 'Active', NULL, NOW(), NOW(), 1),
(12, 5, 'ISO-2024-020', '2024-05-15', '2026-05-15', 'CEPAS', 'Active', NULL, NOW(), NOW(), 4);

-- =====================================================
-- 23. Projects
-- =====================================================
INSERT INTO Projects (Code, Name, Description, ProjectManagerId, StartDate, EndDate, Budget, Status, Priority, Notes, CreatedAt, UpdatedAt) VALUES
('PRJ-2024-001', 'Automazione Linea 1', 'Progetto di automazione della linea produttiva 1', 2, '2024-01-15', '2024-12-31', 150000.00, 'InProgress', 'High', 'Progetto strategico per efficienza produttiva', NOW(), NOW()),
('PRJ-2024-002', 'Certificazione ISO 14001', 'Ottenimento certificazione ambientale ISO 14001', 4, '2024-03-01', '2025-02-28', 50000.00, 'InProgress', 'High', 'Certificazione ambientale', NOW(), NOW()),
('PRJ-2024-003', 'Nuovo WMS', 'Implementazione nuovo sistema di gestione magazzino', 3, '2024-06-01', '2025-05-31', 80000.00, 'InProgress', 'Medium', 'Sistema WMS cloud-based', NOW(), NOW()),
('PRJ-2024-004', 'Manutenzione Straordinaria', 'Revisione completa impianti produttivi', 2, '2024-09-01', '2024-11-30', 120000.00, 'Completed', 'High', 'Completato in anticipo', NOW(), NOW());

-- =====================================================
-- 24. Project Assignments
-- =====================================================
INSERT INTO ProjectAssignments (ProjectId, UserId, Role, HourlyRate, AllocatedHoursPerWeek, StartDate, EndDate, IsActive, Notes, CreatedAt, UpdatedAt) VALUES
(1, 2, 'Project Manager', 50.00, 20, '2024-01-15', NULL, 1, NULL, NOW(), NOW()),
(1, 5, 'Tecnico Produzione', 30.00, 15, '2024-01-15', NULL, 1, NULL, NOW(), NOW()),
(1, 6, 'Tecnico Produzione', 30.00, 15, '2024-01-15', NULL, 1, NULL, NOW(), NOW()),
(1, 14, 'Tecnico Manutenzione', 35.00, 10, '2024-01-15', NULL, 1, NULL, NOW(), NOW()),
(2, 4, 'Project Manager', 45.00, 15, '2024-03-01', NULL, 1, NULL, NOW(), NOW()),
(2, 12, 'Quality Specialist', 35.00, 20, '2024-03-01', NULL, 1, NULL, NOW(), NOW()),
(2, 13, 'Quality Specialist', 35.00, 20, '2024-03-01', NULL, 1, NULL, NOW(), NOW()),
(3, 3, 'Project Manager', 45.00, 25, '2024-06-01', NULL, 1, NULL, NOW(), NOW()),
(3, 9, 'Key User Logistica', 30.00, 10, '2024-06-01', NULL, 1, NULL, NOW(), NOW()),
(3, 16, 'IT Specialist', 40.00, 30, '2024-06-01', NULL, 1, NULL, NOW(), NOW());

-- =====================================================
-- 25. Document Categories
-- =====================================================
INSERT INTO DocumentCategories (Name, Code, Description, IsActive, RequiresExpiry, DisplayOrder, CreatedAt, UpdatedAt) VALUES
('Contratto di Lavoro', 'CONTRACT', 'Contratti e lettere di assunzione', 1, 0, 1, NOW(), NOW()),
('Documento Identità', 'ID', 'Carta identità, passaporto', 1, 1, 2, NOW(), NOW()),
('Certificati Medici', 'MEDICAL', 'Visite mediche e certificazioni sanitarie', 1, 1, 3, NOW(), NOW()),
('Patenti e Abilitazioni', 'LICENSE', 'Patenti di guida e abilitazioni professionali', 1, 1, 4, NOW(), NOW()),
('Formazione', 'TRAINING', 'Attestati corsi e formazione', 1, 1, 5, NOW(), NOW()),
('Privacy e GDPR', 'PRIVACY', 'Consensi privacy e GDPR', 1, 0, 6, NOW(), NOW());

-- =====================================================
-- 26. Skills
-- =====================================================
INSERT INTO Skills (Name, Category, Description, IsActive, CreatedAt, UpdatedAt) VALUES
('Programmazione PLC', 'Technical', 'Programmazione di controllori logici programmabili', 1, NOW(), NOW()),
('Saldatura TIG', 'Technical', 'Saldatura con metodo TIG', 1, NOW(), NOW()),
('Controllo Qualità ISO', 'Quality', 'Metodologie controllo qualità ISO', 1, NOW(), NOW()),
('Gestione Magazzino', 'Logistics', 'Tecniche di gestione magazzino e inventory', 1, NOW(), NOW()),
('Manutenzione Preventiva', 'Maintenance', 'Tecniche di manutenzione preventiva e predittiva', 1, NOW(), NOW()),
('Leadership', 'Soft Skills', 'Capacità di leadership e gestione team', 1, NOW(), NOW()),
('Problem Solving', 'Soft Skills', 'Capacità di analisi e risoluzione problemi', 1, NOW(), NOW());

-- =====================================================
-- 27. Courses
-- =====================================================
INSERT INTO Courses (Code, Name, Category, Description, DurationHours, IsMandatory, IsActive, CertificationTypeId, CreatedAt, UpdatedAt) VALUES
('SAFE-001', 'Sicurezza Base', 'Safety', 'Corso base sicurezza sul lavoro', 8, 1, 1, NULL, NOW(), NOW()),
('FORK-001', 'Patentino Muletto', 'Safety', 'Corso abilitazione carrelli elevatori', 12, 0, 1, 1, NOW(), NOW()),
('FIRE-001', 'Antincendio Medio Rischio', 'Safety', 'Corso addetti antincendio rischio medio', 8, 0, 1, 3, NOW(), NOW()),
('QUAL-001', 'Fondamenti ISO 9001', 'Quality', 'Introduzione alla norma ISO 9001', 16, 0, 1, NULL, NOW(), NOW()),
('LEAD-001', 'Leadership per Team Leader', 'Management', 'Sviluppo competenze leadership', 24, 0, 1, NULL, NOW(), NOW());

-- =====================================================
-- 28. Trainings
-- =====================================================
INSERT INTO Trainings (CourseId, Title, StartDate, EndDate, Location, MaxParticipants, Status, InstructorName, Notes, CreatedAt, UpdatedAt) VALUES
(1, 'Sicurezza Base - Edizione Gennaio 2024', '2024-01-15', '2024-01-15', 'Sede Centrale - Aula Formazione', 20, 'Completed', 'Ing. Marco Sicurezza', 'Prima edizione anno 2024', NOW(), NOW()),
(2, 'Patentino Muletto - Marzo 2024', '2024-03-10', '2024-03-12', 'Stabilimento Produzione', 8, 'Completed', 'Istruttore Certificato', NULL, NOW(), NOW()),
(5, 'Leadership - Autunno 2024', '2024-10-15', '2024-11-05', 'Sede Centrale', 12, 'InProgress', 'Dott.ssa Laura Coach', 'Corso avanzato leadership', NOW(), NOW()),
(4, 'ISO 9001 - Dicembre 2024', '2024-12-02', '2024-12-04', 'Centro Qualità', 15, 'Scheduled', 'Dr. Paolo Qualità', 'Corso programmato', NOW(), NOW());

-- =====================================================
-- COMPLETED!
-- =====================================================

SELECT 'Demo data loaded successfully!' AS Result;
