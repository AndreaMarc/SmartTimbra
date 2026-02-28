-- =====================================================
-- SmartTimbra - Demo Data Script
-- =====================================================
-- This script populates the database with demo data
-- for testing and demonstration purposes
-- =====================================================

USE BadgeSystemDB;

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

-- Reset identity columns
DBCC CHECKIDENT ('Departments', RESEED, 0);
DBCC CHECKIDENT ('Users', RESEED, 0);
DBCC CHECKIDENT ('PhysicalBadges', RESEED, 0);
DBCC CHECKIDENT ('TimeEntries', RESEED, 0);
DBCC CHECKIDENT ('WorkSessions', RESEED, 0);
DBCC CHECKIDENT ('Sites', RESEED, 0);
DBCC CHECKIDENT ('EmployeeGroups', RESEED, 0);
DBCC CHECKIDENT ('Vehicles', RESEED, 0);

-- =====================================================
-- 1. Departments
-- =====================================================
SET IDENTITY_INSERT Departments ON;
INSERT INTO Departments (Id, Name, Code, Description, IsActive, CreatedAt, UpdatedAt, ManagerId) VALUES
(1, 'Amministrazione', 'ADMIN', 'Dipartimento Amministrativo e Risorse Umane', 1, GETDATE(), GETDATE(), NULL),
(2, 'Produzione', 'PROD', 'Dipartimento Produzione e Manufacturing', 1, GETDATE(), GETDATE(), NULL),
(3, 'Logistica', 'LOG', 'Dipartimento Logistica e Magazzino', 1, GETDATE(), GETDATE(), NULL),
(4, 'Qualità', 'QA', 'Controllo Qualità e Certificazioni', 1, GETDATE(), GETDATE(), NULL),
(5, 'Manutenzione', 'MAINT', 'Manutenzione Impianti e Facilities', 1, GETDATE(), GETDATE(), NULL),
(6, 'IT', 'IT', 'Information Technology', 1, GETDATE(), GETDATE(), NULL);
SET IDENTITY_INSERT Departments OFF;

-- =====================================================
-- 2. Users
-- =====================================================
SET IDENTITY_INSERT Users ON;
INSERT INTO Users (Id, Username, Email, PasswordHash, FirstName, LastName, BadgeCode, Role, DepartmentId, IsActive, CreatedAt, UpdatedAt) VALUES
-- Admin
(1, 'admin', 'admin@smarttimbra.com', '$2a$11$ZjT8r5qKpLh0L3pZqR8rKuYQF8Q3XkqW5ZqXxMqWpKqXpZqR8rKuYQ', 'Mario', 'Rossi', 'BADGE001', 'Admin', 1, 1, GETDATE(), GETDATE()),
-- Managers
(2, 'g.bianchi', 'g.bianchi@smarttimbra.com', '$2a$11$ZjT8r5qKpLh0L3pZqR8rKuYQF8Q3XkqW5ZqXxMqWpKqXpZqR8rKuYQ', 'Giuseppe', 'Bianchi', 'BADGE002', 'Manager', 2, 1, GETDATE(), GETDATE()),
(3, 'l.verdi', 'l.verdi@smarttimbra.com', '$2a$11$ZjT8r5qKpLh0L3pZqR8rKuYQF8Q3XkqW5ZqXxMqWpKqXpZqR8rKuYQ', 'Laura', 'Verdi', 'BADGE003', 'Manager', 3, 1, GETDATE(), GETDATE()),
(4, 'a.neri', 'a.neri@smarttimbra.com', '$2a$11$ZjT8r5qKpLh0L3pZqR8rKuYQF8Q3XkqW5ZqXxMqWpKqXpZqR8rKuYQ', 'Andrea', 'Neri', 'BADGE004', 'Manager', 4, 1, GETDATE(), GETDATE()),
-- Employees - Produzione
(5, 'p.ferrari', 'p.ferrari@smarttimbra.com', '$2a$11$ZjT8r5qKpLh0L3pZqR8rKuYQF8Q3XkqW5ZqXxMqWpKqXpZqR8rKuYQ', 'Paolo', 'Ferrari', 'BADGE005', 'Employee', 2, 1, GETDATE(), GETDATE()),
(6, 'm.colombo', 'm.colombo@smarttimbra.com', '$2a$11$ZjT8r5qKpLh0L3pZqR8rKuYQF8Q3XkqW5ZqXxMqWpKqXpZqR8rKuYQ', 'Marco', 'Colombo', 'BADGE006', 'Employee', 2, 1, GETDATE(), GETDATE()),
(7, 's.ricci', 's.ricci@smarttimbra.com', '$2a$11$ZjT8r5qKpLh0L3pZqR8rKuYQF8Q3XkqW5ZqXxMqWpKqXpZqR8rKuYQ', 'Sara', 'Ricci', 'BADGE007', 'Employee', 2, 1, GETDATE(), GETDATE()),
(8, 'f.marino', 'f.marino@smarttimbra.com', '$2a$11$ZjT8r5qKpLh0L3pZqR8rKuYQF8Q3XkqW5ZqXxMqWpKqXpZqR8rKuYQ', 'Francesco', 'Marino', 'BADGE008', 'Employee', 2, 1, GETDATE(), GETDATE()),
-- Employees - Logistica
(9, 'g.greco', 'g.greco@smarttimbra.com', '$2a$11$ZjT8r5qKpLh0L3pZqR8rKuYQF8Q3XkqW5ZqXxMqWpKqXpZqR8rKuYQ', 'Giovanni', 'Greco', 'BADGE009', 'Employee', 3, 1, GETDATE(), GETDATE()),
(10, 'c.conti', 'c.conti@smarttimbra.com', '$2a$11$ZjT8r5qKpLh0L3pZqR8rKuYQF8Q3XkqW5ZqXxMqWpKqXpZqR8rKuYQ', 'Chiara', 'Conti', 'BADGE010', 'Employee', 3, 1, GETDATE(), GETDATE()),
(11, 'r.bruno', 'r.bruno@smarttimbra.com', '$2a$11$ZjT8r5qKpLh0L3pZqR8rKuYQF8Q3XkqW5ZqXxMqWpKqXpZqR8rKuYQ', 'Roberto', 'Bruno', 'BADGE011', 'Employee', 3, 1, GETDATE(), GETDATE()),
-- Employees - Qualità
(12, 'e.gallo', 'e.gallo@smarttimbra.com', '$2a$11$ZjT8r5qKpLh0L3pZqR8rKuYQF8Q3XkqW5ZqXxMqWpKqXpZqR8rKuYQ', 'Elena', 'Gallo', 'BADGE012', 'Employee', 4, 1, GETDATE(), GETDATE()),
(13, 'd.costa', 'd.costa@smarttimbra.com', '$2a$11$ZjT8r5qKpLh0L3pZqR8rKuYQF8Q3XkqW5ZqXxMqWpKqXpZqR8rKuYQ', 'Daniela', 'Costa', 'BADGE013', 'Employee', 4, 1, GETDATE(), GETDATE()),
-- Employees - Manutenzione
(14, 'l.esposito', 'l.esposito@smarttimbra.com', '$2a$11$ZjT8r5qKpLh0L3pZqR8rKuYQF8Q3XkqW5ZqXxMqWpKqXpZqR8rKuYQ', 'Luca', 'Esposito', 'BADGE014', 'Employee', 5, 1, GETDATE(), GETDATE()),
(15, 'a.romano', 'a.romano@smarttimbra.com', '$2a$11$ZjT8r5qKpLh0L3pZqR8rKuYQF8Q3XkqW5ZqXxMqWpKqXpZqR8rKuYQ', 'Alessandro', 'Romano', 'BADGE015', 'Employee', 5, 1, GETDATE(), GETDATE()),
-- Employees - IT
(16, 's.fontana', 's.fontana@smarttimbra.com', '$2a$11$ZjT8r5qKpLh0L3pZqR8rKuYQF8Q3XkqW5ZqXxMqWpKqXpZqR8rKuYQ', 'Silvia', 'Fontana', 'BADGE016', 'Employee', 6, 1, GETDATE(), GETDATE());
SET IDENTITY_INSERT Users OFF;

-- Update department managers
UPDATE Departments SET ManagerId = 2 WHERE Id = 2; -- Produzione
UPDATE Departments SET ManagerId = 3 WHERE Id = 3; -- Logistica
UPDATE Departments SET ManagerId = 4 WHERE Id = 4; -- Qualità

-- =====================================================
-- 3. Physical Badges
-- =====================================================
SET IDENTITY_INSERT PhysicalBadges ON;
INSERT INTO PhysicalBadges (Id, BadgeCode, UserId, Status, IssuedDate, ExpiryDate, Notes, CreatedAt, UpdatedAt) VALUES
(1, 'BADGE001', 1, 'Active', '2024-01-01', '2026-01-01', 'Badge amministratore principale', GETDATE(), GETDATE()),
(2, 'BADGE002', 2, 'Active', '2024-01-01', '2026-01-01', 'Badge manager produzione', GETDATE(), GETDATE()),
(3, 'BADGE003', 3, 'Active', '2024-01-01', '2026-01-01', 'Badge manager logistica', GETDATE(), GETDATE()),
(4, 'BADGE004', 4, 'Active', '2024-01-01', '2026-01-01', 'Badge manager qualità', GETDATE(), GETDATE()),
(5, 'BADGE005', 5, 'Active', '2024-02-01', '2026-02-01', NULL, GETDATE(), GETDATE()),
(6, 'BADGE006', 6, 'Active', '2024-02-01', '2026-02-01', NULL, GETDATE(), GETDATE()),
(7, 'BADGE007', 7, 'Active', '2024-02-15', '2026-02-15', NULL, GETDATE(), GETDATE()),
(8, 'BADGE008', 8, 'Active', '2024-03-01', '2026-03-01', NULL, GETDATE(), GETDATE()),
(9, 'BADGE009', 9, 'Active', '2024-03-01', '2026-03-01', NULL, GETDATE(), GETDATE()),
(10, 'BADGE010', 10, 'Active', '2024-03-15', '2026-03-15', NULL, GETDATE(), GETDATE()),
(11, 'BADGE011', 11, 'Active', '2024-04-01', '2026-04-01', NULL, GETDATE(), GETDATE()),
(12, 'BADGE012', 12, 'Active', '2024-04-01', '2026-04-01', NULL, GETDATE(), GETDATE()),
(13, 'BADGE013', 13, 'Active', '2024-04-15', '2026-04-15', NULL, GETDATE(), GETDATE()),
(14, 'BADGE014', 14, 'Active', '2024-05-01', '2026-05-01', NULL, GETDATE(), GETDATE()),
(15, 'BADGE015', 15, 'Active', '2024-05-01', '2026-05-01', NULL, GETDATE(), GETDATE()),
(16, 'BADGE016', 16, 'Active', '2024-05-15', '2026-05-15', NULL, GETDATE(), GETDATE());
SET IDENTITY_INSERT PhysicalBadges OFF;

-- =====================================================
-- 4. Sites (Sedi Aziendali)
-- =====================================================
SET IDENTITY_INSERT Sites ON;
INSERT INTO Sites (Id, Name, Code, Address, City, PostalCode, Country, Latitude, Longitude, SiteManagerId, IsActive, Notes, CreatedAt, UpdatedAt) VALUES
(1, 'Sede Centrale', 'HQ', 'Via Roma 100', 'Milano', '20100', 'Italia', 45.4642, 9.1900, 1, 1, 'Sede principale con uffici amministrativi', GETDATE(), GETDATE()),
(2, 'Stabilimento Produzione Nord', 'PROD-N', 'Via Industria 50', 'Torino', '10100', 'Italia', 45.0703, 7.6869, 2, 1, 'Stabilimento produttivo principale', GETDATE(), GETDATE()),
(3, 'Magazzino Logistico', 'LOG-1', 'Via Logistica 25', 'Bologna', '40100', 'Italia', 44.4949, 11.3426, 3, 1, 'Centro logistico e magazzino principale', GETDATE(), GETDATE()),
(4, 'Centro Qualità', 'QA-1', 'Viale Certificazione 10', 'Firenze', '50100', 'Italia', 43.7696, 11.2558, 4, 1, 'Laboratorio controllo qualità', GETDATE(), GETDATE());
SET IDENTITY_INSERT Sites OFF;

-- =====================================================
-- 5. Employee Groups
-- =====================================================
SET IDENTITY_INSERT EmployeeGroups ON;
INSERT INTO EmployeeGroups (Id, Name, Description, GroupLeaderId, DefaultSiteId, IsActive, CreatedAt, UpdatedAt) VALUES
(1, 'Turno Mattina Produzione', 'Operatori turno mattutino 06:00-14:00', 2, 2, 1, GETDATE(), GETDATE()),
(2, 'Turno Pomeriggio Produzione', 'Operatori turno pomeridiano 14:00-22:00', 2, 2, 1, GETDATE(), GETDATE()),
(3, 'Team Logistica', 'Squadra logistica e magazzino', 3, 3, 1, GETDATE(), GETDATE()),
(4, 'Team Qualità', 'Ispettori controllo qualità', 4, 4, 1, GETDATE(), GETDATE()),
(5, 'Squadra Manutenzione', 'Tecnici manutenzione impianti', NULL, 2, 1, GETDATE(), GETDATE());
SET IDENTITY_INSERT EmployeeGroups OFF;

-- =====================================================
-- 6. User Groups (Many-to-Many)
-- =====================================================
INSERT INTO UserGroups (UserId, EmployeeGroupId, JoinedDate, Notes) VALUES
-- Turno Mattina Produzione
(5, 1, '2024-02-01', NULL),
(6, 1, '2024-02-01', NULL),
-- Turno Pomeriggio Produzione
(7, 2, '2024-02-15', NULL),
(8, 2, '2024-03-01', NULL),
-- Team Logistica
(9, 3, '2024-03-01', NULL),
(10, 3, '2024-03-15', NULL),
(11, 3, '2024-04-01', NULL),
-- Team Qualità
(12, 4, '2024-04-01', NULL),
(13, 4, '2024-04-15', NULL),
-- Squadra Manutenzione
(14, 5, '2024-05-01', NULL),
(15, 5, '2024-05-01', NULL);

-- =====================================================
-- 7. User Sites (Assegnazioni dipendenti a sedi)
-- =====================================================
INSERT INTO UserSites (UserId, SiteId, IsPrimary, AssignedDate, Notes) VALUES
-- Sede Centrale
(1, 1, 1, '2024-01-01', 'Amministratore presso sede centrale'),
-- Stabilimento Produzione
(2, 2, 1, '2024-01-01', 'Manager stabilimento'),
(5, 2, 1, '2024-02-01', NULL),
(6, 2, 1, '2024-02-01', NULL),
(7, 2, 1, '2024-02-15', NULL),
(8, 2, 1, '2024-03-01', NULL),
-- Magazzino Logistico
(3, 3, 1, '2024-01-01', 'Responsabile logistica'),
(9, 3, 1, '2024-03-01', NULL),
(10, 3, 1, '2024-03-15', NULL),
(11, 3, 1, '2024-04-01', NULL),
-- Centro Qualità
(4, 4, 1, '2024-01-01', 'Responsabile qualità'),
(12, 4, 1, '2024-04-01', NULL),
(13, 4, 1, '2024-04-15', NULL),
-- Manutenzione (sede produzione)
(14, 2, 1, '2024-05-01', 'Manutentore stabilimento'),
(15, 2, 1, '2024-05-01', 'Manutentore stabilimento');

-- =====================================================
-- 8. Vehicles
-- =====================================================
SET IDENTITY_INSERT Vehicles ON;
INSERT INTO Vehicles (Id, LicensePlate, Brand, Model, Year, VehicleType, Status, CurrentSiteId, PurchaseDate, LastMaintenanceDate, NextMaintenanceDate, InsuranceExpiryDate, RegistrationExpiryDate, Notes, IsActive, CreatedAt, UpdatedAt) VALUES
(1, 'AB123CD', 'Fiat', 'Ducato', 2022, 'Van', 'Available', 3, '2022-01-15', '2024-10-01', '2025-04-01', '2025-12-31', '2025-06-30', 'Furgone logistica principale', 1, GETDATE(), GETDATE()),
(2, 'EF456GH', 'Ford', 'Transit', 2023, 'Van', 'InUse', 2, '2023-03-20', '2024-09-15', '2025-03-15', '2025-11-30', '2025-05-31', 'Furgone produzione', 1, GETDATE(), GETDATE()),
(3, 'IJ789KL', 'Toyota', 'Hilux', 2021, 'Pickup', 'Available', 2, '2021-06-10', '2024-08-20', '2025-02-20', '2025-10-31', '2025-04-30', 'Pickup manutenzione', 1, GETDATE(), GETDATE()),
(4, 'MN012OP', 'Volkswagen', 'Caddy', 2023, 'Van', 'Available', 1, '2023-09-05', '2024-11-01', '2025-05-01', '2026-01-31', '2025-07-31', 'Furgone sede centrale', 1, GETDATE(), GETDATE()),
(5, 'QR345ST', 'Renault', 'Master', 2022, 'Van', 'Maintenance', 3, '2022-07-12', '2024-10-10', '2025-04-10', '2025-12-15', '2025-06-15', 'In manutenzione straordinaria', 1, GETDATE(), GETDATE());
SET IDENTITY_INSERT Vehicles OFF;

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
-- Full Time Standard (40h)
('Full Time Standard - Admin', 1, '2024-01-01', NULL, 40, 1, 'Orario standard amministrazione', GETDATE(), GETDATE()),
('Full Time Standard - Manager Prod', 2, '2024-01-01', NULL, 40, 1, 'Orario standard manager', GETDATE(), GETDATE()),
('Full Time Standard - Manager Log', 3, '2024-01-01', NULL, 40, 1, 'Orario standard manager', GETDATE(), GETDATE()),
('Full Time Standard - Manager QA', 4, '2024-01-01', NULL, 40, 1, 'Orario standard manager', GETDATE(), GETDATE()),
-- Turni Produzione Mattina (40h)
('Turno Mattina 06-14', 5, '2024-02-01', NULL, 40, 1, 'Turno mattutino produzione', GETDATE(), GETDATE()),
('Turno Mattina 06-14', 6, '2024-02-01', NULL, 40, 1, 'Turno mattutino produzione', GETDATE(), GETDATE()),
-- Turni Produzione Pomeriggio (40h)
('Turno Pomeriggio 14-22', 7, '2024-02-15', NULL, 40, 1, 'Turno pomeridiano produzione', GETDATE(), GETDATE()),
('Turno Pomeriggio 14-22', 8, '2024-03-01', NULL, 40, 1, 'Turno pomeridiano produzione', GETDATE(), GETDATE()),
-- Logistica (40h)
('Orario Logistica 07-16', 9, '2024-03-01', NULL, 40, 1, 'Orario logistica', GETDATE(), GETDATE()),
('Orario Logistica 07-16', 10, '2024-03-15', NULL, 40, 1, 'Orario logistica', GETDATE(), GETDATE()),
('Orario Logistica 07-16', 11, '2024-04-01', NULL, 40, 1, 'Orario logistica', GETDATE(), GETDATE()),
-- Qualità (38h)
('Orario Qualità 08-17', 12, '2024-04-01', NULL, 38, 1, 'Orario controllo qualità', GETDATE(), GETDATE()),
('Orario Qualità 08-17', 13, '2024-04-15', NULL, 38, 1, 'Orario controllo qualità', GETDATE(), GETDATE()),
-- Manutenzione (40h)
('Orario Manutenzione', 14, '2024-05-01', NULL, 40, 1, 'Orario manutenzione', GETDATE(), GETDATE()),
('Orario Manutenzione', 15, '2024-05-01', NULL, 40, 1, 'Orario manutenzione', GETDATE(), GETDATE()),
-- IT (38h)
('Orario IT', 16, '2024-05-15', NULL, 38, 1, 'Orario IT', GETDATE(), GETDATE());

-- =====================================================
-- 11. Work Schedule Rules
-- =====================================================
-- Admin (Lun-Ven 09:00-18:00, 1h pausa)
INSERT INTO WorkScheduleRules (WorkScheduleId, DayOfWeek, StartTime, EndTime, BreakMinutes, IsWorkingDay) VALUES
(1, 1, '09:00:00', '18:00:00', 60, 1), -- Lunedì
(1, 2, '09:00:00', '18:00:00', 60, 1), -- Martedì
(1, 3, '09:00:00', '18:00:00', 60, 1), -- Mercoledì
(1, 4, '09:00:00', '18:00:00', 60, 1), -- Giovedì
(1, 5, '09:00:00', '18:00:00', 60, 1), -- Venerdì
(1, 6, NULL, NULL, 0, 0), -- Sabato
(1, 0, NULL, NULL, 0, 0); -- Domenica

-- Turno Mattina 06-14 (Lun-Ven, 30min pausa)
INSERT INTO WorkScheduleRules (WorkScheduleId, DayOfWeek, StartTime, EndTime, BreakMinutes, IsWorkingDay) VALUES
(5, 1, '06:00:00', '14:00:00', 30, 1),
(5, 2, '06:00:00', '14:00:00', 30, 1),
(5, 3, '06:00:00', '14:00:00', 30, 1),
(5, 4, '06:00:00', '14:00:00', 30, 1),
(5, 5, '06:00:00', '14:00:00', 30, 1),
(5, 6, NULL, NULL, 0, 0),
(5, 0, NULL, NULL, 0, 0);

-- Turno Pomeriggio 14-22 (Lun-Ven, 30min pausa)
INSERT INTO WorkScheduleRules (WorkScheduleId, DayOfWeek, StartTime, EndTime, BreakMinutes, IsWorkingDay) VALUES
(7, 1, '14:00:00', '22:00:00', 30, 1),
(7, 2, '14:00:00', '22:00:00', 30, 1),
(7, 3, '14:00:00', '22:00:00', 30, 1),
(7, 4, '14:00:00', '22:00:00', 30, 1),
(7, 5, '14:00:00', '22:00:00', 30, 1),
(7, 6, NULL, NULL, 0, 0),
(7, 0, NULL, NULL, 0, 0);

-- =====================================================
-- 12. Time Entries (ultimi 7 giorni)
-- =====================================================
DECLARE @Today DATE = CAST(GETDATE() AS DATE);
DECLARE @i INT = -6;

WHILE @i <= 0
BEGIN
    DECLARE @CurrentDate DATETIME = DATEADD(DAY, @i, @Today);
    DECLARE @DayOfWeek INT = DATEPART(WEEKDAY, @CurrentDate);

    -- Solo giorni lavorativi (Lun-Ven)
    IF @DayOfWeek BETWEEN 2 AND 6
    BEGIN
        -- Admin: 09:00 - 18:00
        INSERT INTO TimeEntries (UserId, Timestamp, EntryType, BadgeCode, Location, Notes, CreatedAt)
        VALUES (1, DATEADD(HOUR, 9, @CurrentDate), 'Entry', 'BADGE001', 'Sede Centrale', NULL, GETDATE());
        INSERT INTO TimeEntries (UserId, Timestamp, EntryType, BadgeCode, Location, Notes, CreatedAt)
        VALUES (1, DATEADD(HOUR, 18, @CurrentDate), 'Exit', 'BADGE001', 'Sede Centrale', NULL, GETDATE());

        -- Turno Mattina (06:00 - 14:00)
        INSERT INTO TimeEntries (UserId, Timestamp, EntryType, BadgeCode, Location, Notes, CreatedAt)
        VALUES (5, DATEADD(HOUR, 6, @CurrentDate), 'Entry', 'BADGE005', 'Stabilimento Produzione', NULL, GETDATE());
        INSERT INTO TimeEntries (UserId, Timestamp, EntryType, BadgeCode, Location, Notes, CreatedAt)
        VALUES (5, DATEADD(HOUR, 14, @CurrentDate), 'Exit', 'BADGE005', 'Stabilimento Produzione', NULL, GETDATE());

        INSERT INTO TimeEntries (UserId, Timestamp, EntryType, BadgeCode, Location, Notes, CreatedAt)
        VALUES (6, DATEADD(HOUR, 6, @CurrentDate), 'Entry', 'BADGE006', 'Stabilimento Produzione', NULL, GETDATE());
        INSERT INTO TimeEntries (UserId, Timestamp, EntryType, BadgeCode, Location, Notes, CreatedAt)
        VALUES (6, DATEADD(HOUR, 14, @CurrentDate), 'Exit', 'BADGE006', 'Stabilimento Produzione', NULL, GETDATE());

        -- Turno Pomeriggio (14:00 - 22:00)
        INSERT INTO TimeEntries (UserId, Timestamp, EntryType, BadgeCode, Location, Notes, CreatedAt)
        VALUES (7, DATEADD(HOUR, 14, @CurrentDate), 'Entry', 'BADGE007', 'Stabilimento Produzione', NULL, GETDATE());
        INSERT INTO TimeEntries (UserId, Timestamp, EntryType, BadgeCode, Location, Notes, CreatedAt)
        VALUES (7, DATEADD(HOUR, 22, @CurrentDate), 'Exit', 'BADGE007', 'Stabilimento Produzione', NULL, GETDATE());

        -- Logistica (07:00 - 16:00)
        INSERT INTO TimeEntries (UserId, Timestamp, EntryType, BadgeCode, Location, Notes, CreatedAt)
        VALUES (9, DATEADD(HOUR, 7, @CurrentDate), 'Entry', 'BADGE009', 'Magazzino Logistico', NULL, GETDATE());
        INSERT INTO TimeEntries (UserId, Timestamp, EntryType, BadgeCode, Location, Notes, CreatedAt)
        VALUES (9, DATEADD(HOUR, 16, @CurrentDate), 'Exit', 'BADGE009', 'Magazzino Logistico', NULL, GETDATE());
    END

    SET @i = @i + 1;
END

-- =====================================================
-- 13. PPE Types (Tipologie DPI)
-- =====================================================
INSERT INTO PPETypes (Name, Category, AverageLifespanMonths, IsMandatory, CertificationStandard, IsActive, CreatedAt, UpdatedAt) VALUES
('Casco di Sicurezza', 'Head', 36, 1, 'EN 397', 1, GETDATE(), GETDATE()),
('Occhiali Protettivi', 'Eyes', 24, 1, 'EN 166', 1, GETDATE(), GETDATE()),
('Tappi Auricolari', 'Ears', 3, 1, 'EN 352-2', 1, GETDATE(), GETDATE()),
('Guanti Anticalore', 'Hands', 6, 1, 'EN 407', 1, GETDATE(), GETDATE()),
('Scarpe Antinfortunistiche S3', 'Feet', 18, 1, 'EN ISO 20345', 1, GETDATE(), GETDATE()),
('Giubbotto Alta Visibilità', 'Body', 24, 1, 'EN ISO 20471', 1, GETDATE(), GETDATE()),
('Mascherina FFP2', 'Respiratory', 1, 1, 'EN 149', 1, GETDATE(), GETDATE()),
('Imbracatura Anticaduta', 'Fall Protection', 60, 0, 'EN 361', 1, GETDATE(), GETDATE());

-- =====================================================
-- 14. PPE Items (Articoli DPI)
-- =====================================================
INSERT INTO PPEItems (PPETypeId, SerialNumber, Size, PurchaseDate, ExpiryDate, Status, Condition, Location, Notes, CreatedAt, UpdatedAt) VALUES
-- Caschi
(1, 'CASCO-001', 'Universal', '2024-01-15', '2027-01-15', 'Assigned', 'Good', 'Stabilimento Produzione', NULL, GETDATE(), GETDATE()),
(1, 'CASCO-002', 'Universal', '2024-01-15', '2027-01-15', 'Assigned', 'Good', 'Stabilimento Produzione', NULL, GETDATE(), GETDATE()),
(1, 'CASCO-003', 'Universal', '2024-01-15', '2027-01-15', 'InStock', 'New', 'Magazzino DPI', NULL, GETDATE(), GETDATE()),
(1, 'CASCO-004', 'Universal', '2024-01-15', '2027-01-15', 'InStock', 'New', 'Magazzino DPI', NULL, GETDATE(), GETDATE()),
-- Occhiali
(2, 'OCCH-001', 'Universal', '2024-02-01', '2026-02-01', 'Assigned', 'Good', 'Stabilimento Produzione', NULL, GETDATE(), GETDATE()),
(2, 'OCCH-002', 'Universal', '2024-02-01', '2026-02-01', 'Assigned', 'Good', 'Lab Qualità', NULL, GETDATE(), GETDATE()),
(2, 'OCCH-003', 'Universal', '2024-02-01', '2026-02-01', 'InStock', 'New', 'Magazzino DPI', NULL, GETDATE(), GETDATE()),
-- Scarpe Antinfortunistiche
(5, 'SCARPE-001', '42', '2024-03-01', '2025-09-01', 'Assigned', 'Good', NULL, GETDATE(), GETDATE()),
(5, 'SCARPE-002', '43', '2024-03-01', '2025-09-01', 'Assigned', 'Good', NULL, GETDATE(), GETDATE()),
(5, 'SCARPE-003', '41', '2024-03-01', '2025-09-01', 'Assigned', 'Fair', NULL, GETDATE(), GETDATE()),
(5, 'SCARPE-004', '44', '2024-03-01', '2025-09-01', 'InStock', 'New', 'Magazzino DPI', NULL, GETDATE(), GETDATE()),
-- Giubbotti Alta Visibilità
(6, 'GIUB-001', 'L', '2024-01-10', '2026-01-10', 'Assigned', 'Good', NULL, GETDATE(), GETDATE()),
(6, 'GIUB-002', 'M', '2024-01-10', '2026-01-10', 'Assigned', 'Good', NULL, GETDATE(), GETDATE()),
(6, 'GIUB-003', 'XL', '2024-01-10', '2026-01-10', 'InStock', 'New', 'Magazzino DPI', NULL, GETDATE(), GETDATE());

-- =====================================================
-- 15. PPE Assignments
-- =====================================================
INSERT INTO PPEAssignments (PPEItemId, UserId, AssignedDate, ReturnedDate, Status, AssignedById, Notes, CreatedAt, UpdatedAt) VALUES
-- Assegnazioni correnti
(1, 5, '2024-02-01', NULL, 'Active', 2, 'Assegnazione permanente', GETDATE(), GETDATE()),
(2, 6, '2024-02-01', NULL, 'Active', 2, 'Assegnazione permanente', GETDATE(), GETDATE()),
(5, 5, '2024-02-01', NULL, 'Active', 2, NULL, GETDATE(), GETDATE()),
(6, 12, '2024-04-01', NULL, 'Active', 4, NULL, GETDATE(), GETDATE()),
(8, 5, '2024-03-01', NULL, 'Active', 2, NULL, GETDATE(), GETDATE()),
(9, 6, '2024-03-01', NULL, 'Active', 2, NULL, GETDATE(), GETDATE()),
(10, 9, '2024-03-01', NULL, 'Active', 3, NULL, GETDATE(), GETDATE()),
(12, 9, '2024-03-01', NULL, 'Active', 3, NULL, GETDATE(), GETDATE()),
(13, 10, '2024-03-15', NULL, 'Active', 3, NULL, GETDATE(), GETDATE());

-- =====================================================
-- 16. Overtime Records (ultimi 30 giorni)
-- =====================================================
DECLARE @OTDate DATE = DATEADD(DAY, -30, CAST(GETDATE() AS DATE));
DECLARE @OTEnd DATE = CAST(GETDATE() AS DATE);

WHILE @OTDate <= @OTEnd
BEGIN
    IF DATEPART(WEEKDAY, @OTDate) BETWEEN 2 AND 6 -- Lun-Ven
    BEGIN
        -- Straordinari produzione (alcune giornate)
        IF DATEPART(DAY, @OTDate) % 3 = 0
        BEGIN
            INSERT INTO OvertimeRecords (UserId, Date, OvertimeMinutes, ApprovalStatus, ApprovedById, ApprovedAt, Notes, CreatedAt, UpdatedAt)
            VALUES (5, @OTDate, 120, 'Approved', 2, DATEADD(DAY, 1, @OTDate), 'Straordinario per consegna urgente', GETDATE(), GETDATE());
        END

        IF DATEPART(DAY, @OTDate) % 4 = 0
        BEGIN
            INSERT INTO OvertimeRecords (UserId, Date, OvertimeMinutes, ApprovalStatus, ApprovedById, ApprovedAt, Notes, CreatedAt, UpdatedAt)
            VALUES (7, @OTDate, 90, 'Approved', 2, DATEADD(DAY, 1, @OTDate), 'Completamento produzione', GETDATE(), GETDATE());
        END

        -- Straordinari logistica
        IF DATEPART(DAY, @OTDate) % 5 = 0
        BEGIN
            INSERT INTO OvertimeRecords (UserId, Date, OvertimeMinutes, ApprovalStatus, ApprovedById, ApprovedAt, Notes, CreatedAt, UpdatedAt)
            VALUES (9, @OTDate, 60, 'Approved', 3, DATEADD(DAY, 1, @OTDate), 'Scarico merci extra', GETDATE(), GETDATE());
        END
    END

    SET @OTDate = DATEADD(DAY, 1, @OTDate);
END

-- Alcuni straordinari in attesa di approvazione
INSERT INTO OvertimeRecords (UserId, Date, OvertimeMinutes, ApprovalStatus, Notes, CreatedAt, UpdatedAt) VALUES
(5, CAST(GETDATE() AS DATE), 60, 'Pending', 'In attesa approvazione', GETDATE(), GETDATE()),
(6, CAST(GETDATE() AS DATE), 90, 'Pending', 'In attesa approvazione', GETDATE(), GETDATE());

-- =====================================================
-- 17. Leave Types
-- =====================================================
INSERT INTO LeaveTypes (Name, Code, Description, DefaultDaysPerYear, RequiresApproval, IsPaid, IsActive, Color, CreatedAt, UpdatedAt) VALUES
('Ferie', 'VAC', 'Ferie annuali retribuite', 22, 1, 1, 1, '#10b981', GETDATE(), GETDATE()),
('Permesso ROL', 'ROL', 'Riduzione Orario di Lavoro', 0, 1, 1, 1, '#3b82f6', GETDATE(), GETDATE()),
('Permesso Straordinario', 'PERM', 'Permesso straordinario retribuito', 3, 1, 1, 1, '#f59e0b', GETDATE(), GETDATE()),
('Malattia', 'SICK', 'Assenza per malattia', 0, 0, 1, 1, '#ef4444', GETDATE(), GETDATE()),
('Congedo Parentale', 'PAR', 'Congedo parentale', 0, 1, 1, 1, '#8b5cf6', GETDATE(), GETDATE());

-- =====================================================
-- 18. Leave Balances (Anno 2024 e 2025)
-- =====================================================
-- Anno 2024
INSERT INTO LeaveBalances (UserId, Year, VacationDaysTotal, VacationDaysUsed, ROLHoursTotal, ROLHoursUsed, PermitHoursTotal, PermitHoursUsed, OvertimeHoursTotal, OvertimeHoursUsed, CreatedAt, UpdatedAt)
SELECT Id, 2024, 22, 10, 88, 32, 24, 8, 0, 0, GETDATE(), GETDATE()
FROM Users WHERE IsActive = 1;

-- Anno 2025
INSERT INTO LeaveBalances (UserId, Year, VacationDaysTotal, VacationDaysUsed, ROLHoursTotal, ROLHoursUsed, PermitHoursTotal, PermitHoursUsed, OvertimeHoursTotal, OvertimeHoursUsed, CreatedAt, UpdatedAt)
SELECT Id, 2025, 22, 2, 88, 8, 24, 0, 0, 0, GETDATE(), GETDATE()
FROM Users WHERE IsActive = 1;

-- =====================================================
-- 19. Leave Requests
-- =====================================================
INSERT INTO LeaveRequests (UserId, LeaveTypeId, StartDate, EndDate, TotalDays, TotalHours, Status, Reason, Notes, ApprovedByUserId, ApprovedAt, CreatedAt, UpdatedAt) VALUES
-- Ferie approvate (passate)
(5, 1, '2024-08-01', '2024-08-14', 10, 0, 'Approved', 'Ferie estive', NULL, 2, '2024-07-20', '2024-07-15', GETDATE()),
(9, 1, '2024-09-15', '2024-09-21', 5, 0, 'Approved', 'Ferie settembre', NULL, 3, '2024-09-01', '2024-08-25', GETDATE()),
-- Ferie in attesa
(6, 1, '2024-12-23', '2025-01-06', 8, 0, 'Pending', 'Ferie natalizie', NULL, NULL, NULL, GETDATE(), GETDATE()),
(10, 1, '2024-12-27', '2025-01-03', 5, 0, 'Pending', 'Fine anno', NULL, NULL, NULL, GETDATE(), GETDATE()),
-- ROL/Permessi approvati
(7, 2, '2024-11-04', '2024-11-04', 0, 4, 'Approved', 'Visita medica', NULL, 2, '2024-11-03', '2024-11-01', GETDATE()),
(12, 2, '2024-10-15', '2024-10-15', 0, 8, 'Approved', 'Motivi personali', NULL, 4, '2024-10-10', '2024-10-08', GETDATE());

-- =====================================================
-- 20. Public Holidays 2024-2025
-- =====================================================
INSERT INTO PublicHolidays (Date, Year, Name, IsNational, Region, Notes, CreatedAt, UpdatedAt) VALUES
-- 2024
('2024-01-01', 2024, 'Capodanno', 1, NULL, NULL, GETDATE(), GETDATE()),
('2024-01-06', 2024, 'Epifania', 1, NULL, NULL, GETDATE(), GETDATE()),
('2024-04-01', 2024, 'Pasquetta', 1, NULL, NULL, GETDATE(), GETDATE()),
('2024-04-25', 2024, 'Liberazione', 1, NULL, NULL, GETDATE(), GETDATE()),
('2024-05-01', 2024, 'Festa del Lavoro', 1, NULL, NULL, GETDATE(), GETDATE()),
('2024-06-02', 2024, 'Festa della Repubblica', 1, NULL, NULL, GETDATE(), GETDATE()),
('2024-08-15', 2024, 'Ferragosto', 1, NULL, NULL, GETDATE(), GETDATE()),
('2024-11-01', 2024, 'Ognissanti', 1, NULL, NULL, GETDATE(), GETDATE()),
('2024-12-08', 2024, 'Immacolata', 1, NULL, NULL, GETDATE(), GETDATE()),
('2024-12-25', 2024, 'Natale', 1, NULL, NULL, GETDATE(), GETDATE()),
('2024-12-26', 2024, 'Santo Stefano', 1, NULL, NULL, GETDATE(), GETDATE()),
-- 2025
('2025-01-01', 2025, 'Capodanno', 1, NULL, NULL, GETDATE(), GETDATE()),
('2025-01-06', 2025, 'Epifania', 1, NULL, NULL, GETDATE(), GETDATE()),
('2025-04-21', 2025, 'Pasquetta', 1, NULL, NULL, GETDATE(), GETDATE()),
('2025-04-25', 2025, 'Liberazione', 1, NULL, NULL, GETDATE(), GETDATE()),
('2025-05-01', 2025, 'Festa del Lavoro', 1, NULL, NULL, GETDATE(), GETDATE()),
('2025-06-02', 2025, 'Festa della Repubblica', 1, NULL, NULL, GETDATE(), GETDATE()),
('2025-08-15', 2025, 'Ferragosto', 1, NULL, NULL, GETDATE(), GETDATE()),
('2025-11-01', 2025, 'Ognissanti', 1, NULL, NULL, GETDATE(), GETDATE()),
('2025-12-08', 2025, 'Immacolata', 1, NULL, NULL, GETDATE(), GETDATE()),
('2025-12-25', 2025, 'Natale', 1, NULL, NULL, GETDATE(), GETDATE()),
('2025-12-26', 2025, 'Santo Stefano', 1, NULL, NULL, GETDATE(), GETDATE());

-- =====================================================
-- 21. Certification Types
-- =====================================================
INSERT INTO CertificationTypes (Name, Code, Category, Description, ValidityMonths, IsMandatory, RequiresRenewal, IsActive, CreatedAt, UpdatedAt) VALUES
('Patentino Muletto', 'FORK', 'Safety', 'Abilitazione alla guida di carrelli elevatori', 60, 1, 1, 1, GETDATE(), GETDATE()),
('Primo Soccorso', 'FIRST-AID', 'Safety', 'Corso di primo soccorso aziendale', 36, 1, 1, 1, GETDATE(), GETDATE()),
('Antincendio Rischio Medio', 'FIRE-M', 'Safety', 'Addetto antincendio rischio medio', 36, 1, 1, 1, GETDATE(), GETDATE()),
('Lavori in Quota', 'HEIGHT', 'Safety', 'Abilitazione lavori in quota', 48, 0, 1, 1, GETDATE(), GETDATE()),
('ISO 9001 Auditor', 'ISO9001', 'Quality', 'Auditor interno ISO 9001', 24, 0, 1, 1, GETDATE(), GETDATE());

-- =====================================================
-- 22. Employee Certifications
-- =====================================================
INSERT INTO EmployeeCertifications (UserId, CertificationTypeId, CertificationNumber, IssueDate, ExpiryDate, IssuingAuthority, Status, Notes, CreatedAt, UpdatedAt, CreatedById) VALUES
-- Patentini muletto (logistica)
(9, 1, 'FORK-2024-001', '2024-03-15', '2029-03-15', 'Centro Formazione Sicurezza', 'Active', NULL, GETDATE(), GETDATE(), 3),
(10, 1, 'FORK-2024-002', '2024-04-01', '2029-04-01', 'Centro Formazione Sicurezza', 'Active', NULL, GETDATE(), GETDATE(), 3),
(11, 1, 'FORK-2023-010', '2023-06-15', '2028-06-15', 'Centro Formazione Sicurezza', 'Active', NULL, GETDATE(), GETDATE(), 3),
-- Primo soccorso
(2, 2, 'PS-2024-001', '2024-02-01', '2027-02-01', 'Croce Rossa Italiana', 'Active', NULL, GETDATE(), GETDATE(), 1),
(5, 2, 'PS-2024-005', '2024-03-10', '2027-03-10', 'Croce Rossa Italiana', 'Active', NULL, GETDATE(), GETDATE(), 2),
(9, 2, 'PS-2024-008', '2024-04-05', '2027-04-05', 'Croce Rossa Italiana', 'Active', NULL, GETDATE(), GETDATE(), 3),
-- Antincendio
(2, 3, 'AI-2024-001', '2024-02-15', '2027-02-15', 'Vigili del Fuoco', 'Active', NULL, GETDATE(), GETDATE(), 1),
(6, 3, 'AI-2024-003', '2024-03-20', '2027-03-20', 'Vigili del Fuoco', 'Active', NULL, GETDATE(), GETDATE(), 2),
-- ISO 9001 Auditor (qualità)
(4, 5, 'ISO-2023-015', '2023-11-10', '2025-11-10', 'CEPAS', 'Active', NULL, GETDATE(), GETDATE(), 1),
(12, 5, 'ISO-2024-020', '2024-05-15', '2026-05-15', 'CEPAS', 'Active', NULL, GETDATE(), GETDATE(), 4);

-- =====================================================
-- 23. Projects
-- =====================================================
INSERT INTO Projects (Code, Name, Description, ProjectManagerId, StartDate, EndDate, Budget, Status, Priority, Notes, CreatedAt, UpdatedAt) VALUES
('PRJ-2024-001', 'Automazione Linea 1', 'Progetto di automazione della linea produttiva 1', 2, '2024-01-15', '2024-12-31', 150000.00, 'InProgress', 'High', 'Progetto strategico per efficienza produttiva', GETDATE(), GETDATE()),
('PRJ-2024-002', 'Certificazione ISO 14001', 'Ottenimento certificazione ambientale ISO 14001', 4, '2024-03-01', '2025-02-28', 50000.00, 'InProgress', 'High', 'Certificazione ambientale', GETDATE(), GETDATE()),
('PRJ-2024-003', 'Nuovo WMS', 'Implementazione nuovo sistema di gestione magazzino', 3, '2024-06-01', '2025-05-31', 80000.00, 'InProgress', 'Medium', 'Sistema WMS cloud-based', GETDATE(), GETDATE()),
('PRJ-2024-004', 'Manutenzione Straordinaria', 'Revisione completa impianti produttivi', 2, '2024-09-01', '2024-11-30', 120000.00, 'Completed', 'High', 'Completato in anticipo', GETDATE(), GETDATE());

-- =====================================================
-- 24. Project Assignments
-- =====================================================
INSERT INTO ProjectAssignments (ProjectId, UserId, Role, HourlyRate, AllocatedHoursPerWeek, StartDate, EndDate, IsActive, Notes, CreatedAt, UpdatedAt) VALUES
-- Automazione Linea 1
(1, 2, 'Project Manager', 50.00, 20, '2024-01-15', NULL, 1, NULL, GETDATE(), GETDATE()),
(1, 5, 'Tecnico Produzione', 30.00, 15, '2024-01-15', NULL, 1, NULL, GETDATE(), GETDATE()),
(1, 6, 'Tecnico Produzione', 30.00, 15, '2024-01-15', NULL, 1, NULL, GETDATE(), GETDATE()),
(1, 14, 'Tecnico Manutenzione', 35.00, 10, '2024-01-15', NULL, 1, NULL, GETDATE(), GETDATE()),
-- Certificazione ISO
(2, 4, 'Project Manager', 45.00, 15, '2024-03-01', NULL, 1, NULL, GETDATE(), GETDATE()),
(2, 12, 'Quality Specialist', 35.00, 20, '2024-03-01', NULL, 1, NULL, GETDATE(), GETDATE()),
(2, 13, 'Quality Specialist', 35.00, 20, '2024-03-01', NULL, 1, NULL, GETDATE(), GETDATE()),
-- WMS
(3, 3, 'Project Manager', 45.00, 25, '2024-06-01', NULL, 1, NULL, GETDATE(), GETDATE()),
(3, 9, 'Key User Logistica', 30.00, 10, '2024-06-01', NULL, 1, NULL, GETDATE(), GETDATE()),
(3, 16, 'IT Specialist', 40.00, 30, '2024-06-01', NULL, 1, NULL, GETDATE(), GETDATE());

-- =====================================================
-- 25. Document Categories
-- =====================================================
INSERT INTO DocumentCategories (Name, Code, Description, IsActive, RequiresExpiry, DisplayOrder, CreatedAt, UpdatedAt) VALUES
('Contratto di Lavoro', 'CONTRACT', 'Contratti e lettere di assunzione', 1, 0, 1, GETDATE(), GETDATE()),
('Documento Identità', 'ID', 'Carta identità, passaporto', 1, 1, 2, GETDATE(), GETDATE()),
('Certificati Medici', 'MEDICAL', 'Visite mediche e certificazioni sanitarie', 1, 1, 3, GETDATE(), GETDATE()),
('Patenti e Abilitazioni', 'LICENSE', 'Patenti di guida e abilitazioni professionali', 1, 1, 4, GETDATE(), GETDATE()),
('Formazione', 'TRAINING', 'Attestati corsi e formazione', 1, 1, 5, GETDATE(), GETDATE()),
('Privacy e GDPR', 'PRIVACY', 'Consensi privacy e GDPR', 1, 0, 6, GETDATE(), GETDATE());

-- =====================================================
-- 26. Skills
-- =====================================================
INSERT INTO Skills (Name, Category, Description, IsActive, CreatedAt, UpdatedAt) VALUES
('Programmazione PLC', 'Technical', 'Programmazione di controllori logici programmabili', 1, GETDATE(), GETDATE()),
('Saldatura TIG', 'Technical', 'Saldatura con metodo TIG', 1, GETDATE(), GETDATE()),
('Controllo Qualità ISO', 'Quality', 'Metodologie controllo qualità ISO', 1, GETDATE(), GETDATE()),
('Gestione Magazzino', 'Logistics', 'Tecniche di gestione magazzino e inventory', 1, GETDATE(), GETDATE()),
('Manutenzione Preventiva', 'Maintenance', 'Tecniche di manutenzione preventiva e predittiva', 1, GETDATE(), GETDATE()),
('Leadership', 'Soft Skills', 'Capacità di leadership e gestione team', 1, GETDATE(), GETDATE()),
('Problem Solving', 'Soft Skills', 'Capacità di analisi e risoluzione problemi', 1, GETDATE(), GETDATE());

-- =====================================================
-- 27. Courses
-- =====================================================
INSERT INTO Courses (Code, Name, Category, Description, DurationHours, IsMandatory, IsActive, CertificationTypeId, CreatedAt, UpdatedAt) VALUES
('SAFE-001', 'Sicurezza Base', 'Safety', 'Corso base sicurezza sul lavoro', 8, 1, 1, NULL, GETDATE(), GETDATE()),
('FORK-001', 'Patentino Muletto', 'Safety', 'Corso abilitazione carrelli elevatori', 12, 0, 1, 1, GETDATE(), GETDATE()),
('FIRE-001', 'Antincendio Medio Rischio', 'Safety', 'Corso addetti antincendio rischio medio', 8, 0, 1, 3, GETDATE(), GETDATE()),
('QUAL-001', 'Fondamenti ISO 9001', 'Quality', 'Introduzione alla norma ISO 9001', 16, 0, 1, NULL, GETDATE(), GETDATE()),
('LEAD-001', 'Leadership per Team Leader', 'Management', 'Sviluppo competenze leadership', 24, 0, 1, NULL, GETDATE(), GETDATE());

-- =====================================================
-- 28. Trainings
-- =====================================================
INSERT INTO Trainings (CourseId, Title, StartDate, EndDate, Location, MaxParticipants, Status, InstructorName, Notes, CreatedAt, UpdatedAt) VALUES
(1, 'Sicurezza Base - Edizione Gennaio 2024', '2024-01-15', '2024-01-15', 'Sede Centrale - Aula Formazione', 20, 'Completed', 'Ing. Marco Sicurezza', 'Prima edizione anno 2024', GETDATE(), GETDATE()),
(2, 'Patentino Muletto - Marzo 2024', '2024-03-10', '2024-03-12', 'Stabilimento Produzione', 8, 'Completed', 'Istruttore Certificato', NULL, GETDATE(), GETDATE()),
(5, 'Leadership - Autunno 2024', '2024-10-15', '2024-11-05', 'Sede Centrale', 12, 'InProgress', 'Dott.ssa Laura Coach', 'Corso avanzato leadership', GETDATE(), GETDATE()),
(4, 'ISO 9001 - Dicembre 2024', '2024-12-02', '2024-12-04', 'Centro Qualità', 15, 'Scheduled', 'Dr. Paolo Qualità', 'Corso programmato', GETDATE(), GETDATE());

-- =====================================================
-- COMPLETED
-- =====================================================

PRINT 'Demo data inserted successfully!';
PRINT '';
PRINT 'Summary:';
PRINT '- Departments: 6';
PRINT '- Users: 16 (1 Admin, 3 Managers, 12 Employees)';
PRINT '- Sites: 4';
PRINT '- Groups: 5';
PRINT '- Vehicles: 5';
PRINT '- Work Schedules: 16';
PRINT '- Time Entries: ~100 (last 7 days)';
PRINT '- PPE Types: 8';
PRINT '- PPE Items: 14';
PRINT '- Overtime Records: ~15';
PRINT '- Leave Requests: 6';
PRINT '- Public Holidays: 22 (2024-2025)';
PRINT '- Certifications: 10';
PRINT '- Projects: 4';
PRINT '- Documents Categories: 6';
PRINT '- Skills: 7';
PRINT '- Courses: 5';
PRINT '- Trainings: 4';
PRINT '';
PRINT 'Login credentials (all passwords are the same):';
PRINT 'Username: admin / Password: [check User table PasswordHash]';
PRINT '';
PRINT 'Note: PasswordHash is a bcrypt hash, you may need to reset passwords using your application.';
