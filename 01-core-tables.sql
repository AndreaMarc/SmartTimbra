-- =====================================================
-- SmartTimbra - Core Tables Demo Data
-- =====================================================
-- Script 1 di 2: Tabelle Core (Departments, Users, Sites, Groups, Vehicles)
-- =====================================================

USE BadgeSystemDB;

SET FOREIGN_KEY_CHECKS = 0;

-- Clean core tables
DELETE FROM PhysicalBadges;
DELETE FROM UserSites;
DELETE FROM UserGroups;
DELETE FROM EmployeeGroups;
DELETE FROM VehicleAssignments;
DELETE FROM Vehicles;
DELETE FROM Sites;
DELETE FROM Users;
DELETE FROM Departments;

SET FOREIGN_KEY_CHECKS = 1;

-- =====================================================
-- 1. Departments
-- =====================================================
INSERT INTO Departments (Id, Name, Description, ManagerId, CreatedAt, UpdatedAt) VALUES
(1, 'Amministrazione', 'Dipartimento Amministrativo e Risorse Umane', NULL, NOW(), NOW()),
(2, 'Produzione', 'Dipartimento Produzione e Manufacturing', NULL, NOW(), NOW()),
(3, 'Logistica', 'Dipartimento Logistica e Magazzino', NULL, NOW(), NOW()),
(4, 'Qualità', 'Controllo Qualità e Certificazioni', NULL, NOW(), NOW()),
(5, 'Manutenzione', 'Manutenzione Impianti', NULL, NOW(), NOW()),
(6, 'IT', 'Information Technology', NULL, NOW(), NOW());

-- =====================================================
-- 2. Users
-- =====================================================
-- Password for all users: admin123
INSERT INTO Users (Id, Username, Email, PasswordHash, FirstName, LastName, BadgeCode, Role, DepartmentId, IsActive, CreatedAt, UpdatedAt) VALUES
-- Admin
(1, 'admin', 'admin@smarttimbra.com', '$2a$11$BmgS1n4UIbfbpKWXR87vt.NKWE4JO1nV4ItLUXAd7WgDKotquvwLy', 'Mario', 'Rossi', 'BADGE001', 'Admin', 1, 1, NOW(), NOW()),
-- Managers
(2, 'g.bianchi', 'g.bianchi@smarttimbra.com', '$2a$11$BmgS1n4UIbfbpKWXR87vt.NKWE4JO1nV4ItLUXAd7WgDKotquvwLy', 'Giuseppe', 'Bianchi', 'BADGE002', 'Manager', 2, 1, NOW(), NOW()),
(3, 'l.verdi', 'l.verdi@smarttimbra.com', '$2a$11$BmgS1n4UIbfbpKWXR87vt.NKWE4JO1nV4ItLUXAd7WgDKotquvwLy', 'Laura', 'Verdi', 'BADGE003', 'Manager', 3, 1, NOW(), NOW()),
(4, 'a.neri', 'a.neri@smarttimbra.com', '$2a$11$BmgS1n4UIbfbpKWXR87vt.NKWE4JO1nV4ItLUXAd7WgDKotquvwLy', 'Andrea', 'Neri', 'BADGE004', 'Manager', 4, 1, NOW(), NOW()),
-- Employees - Produzione
(5, 'p.ferrari', 'p.ferrari@smarttimbra.com', '$2a$11$BmgS1n4UIbfbpKWXR87vt.NKWE4JO1nV4ItLUXAd7WgDKotquvwLy', 'Paolo', 'Ferrari', 'BADGE005', 'Employee', 2, 1, NOW(), NOW()),
(6, 'm.colombo', 'm.colombo@smarttimbra.com', '$2a$11$BmgS1n4UIbfbpKWXR87vt.NKWE4JO1nV4ItLUXAd7WgDKotquvwLy', 'Marco', 'Colombo', 'BADGE006', 'Employee', 2, 1, NOW(), NOW()),
(7, 's.ricci', 's.ricci@smarttimbra.com', '$2a$11$BmgS1n4UIbfbpKWXR87vt.NKWE4JO1nV4ItLUXAd7WgDKotquvwLy', 'Sara', 'Ricci', 'BADGE007', 'Employee', 2, 1, NOW(), NOW()),
(8, 'f.marino', 'f.marino@smarttimbra.com', '$2a$11$BmgS1n4UIbfbpKWXR87vt.NKWE4JO1nV4ItLUXAd7WgDKotquvwLy', 'Francesco', 'Marino', 'BADGE008', 'Employee', 2, 1, NOW(), NOW()),
-- Employees - Logistica
(9, 'g.greco', 'g.greco@smarttimbra.com', '$2a$11$BmgS1n4UIbfbpKWXR87vt.NKWE4JO1nV4ItLUXAd7WgDKotquvwLy', 'Giovanni', 'Greco', 'BADGE009', 'Employee', 3, 1, NOW(), NOW()),
(10, 'c.conti', 'c.conti@smarttimbra.com', '$2a$11$BmgS1n4UIbfbpKWXR87vt.NKWE4JO1nV4ItLUXAd7WgDKotquvwLy', 'Chiara', 'Conti', 'BADGE010', 'Employee', 3, 1, NOW(), NOW()),
(11, 'r.bruno', 'r.bruno@smarttimbra.com', '$2a$11$BmgS1n4UIbfbpKWXR87vt.NKWE4JO1nV4ItLUXAd7WgDKotquvwLy', 'Roberto', 'Bruno', 'BADGE011', 'Employee', 3, 1, NOW(), NOW()),
-- Employees - Qualità
(12, 'e.gallo', 'e.gallo@smarttimbra.com', '$2a$11$BmgS1n4UIbfbpKWXR87vt.NKWE4JO1nV4ItLUXAd7WgDKotquvwLy', 'Elena', 'Gallo', 'BADGE012', 'Employee', 4, 1, NOW(), NOW()),
(13, 'd.costa', 'd.costa@smarttimbra.com', '$2a$11$BmgS1n4UIbfbpKWXR87vt.NKWE4JO1nV4ItLUXAd7WgDKotquvwLy', 'Daniela', 'Costa', 'BADGE013', 'Employee', 4, 1, NOW(), NOW()),
-- Employees - Manutenzione
(14, 'l.esposito', 'l.esposito@smarttimbra.com', '$2a$11$BmgS1n4UIbfbpKWXR87vt.NKWE4JO1nV4ItLUXAd7WgDKotquvwLy', 'Luca', 'Esposito', 'BADGE014', 'Employee', 5, 1, NOW(), NOW()),
(15, 'a.romano', 'a.romano@smarttimbra.com', '$2a$11$BmgS1n4UIbfbpKWXR87vt.NKWE4JO1nV4ItLUXAd7WgDKotquvwLy', 'Alessandro', 'Romano', 'BADGE015', 'Employee', 5, 1, NOW(), NOW()),
-- Employees - IT
(16, 's.fontana', 's.fontana@smarttimbra.com', '$2a$11$BmgS1n4UIbfbpKWXR87vt.NKWE4JO1nV4ItLUXAd7WgDKotquvwLy', 'Silvia', 'Fontana', 'BADGE016', 'Employee', 6, 1, NOW(), NOW());

-- Update department managers
UPDATE Departments SET ManagerId = 2 WHERE Id = 2;
UPDATE Departments SET ManagerId = 3 WHERE Id = 3;
UPDATE Departments SET ManagerId = 4 WHERE Id = 4;

-- =====================================================
-- 3. Physical Badges
-- =====================================================
INSERT INTO PhysicalBadges (Id, BadgeCode, UserId, IsActive, AssignedAt) VALUES
(1, 'BADGE001', 1, 1, NOW()),
(2, 'BADGE002', 2, 1, NOW()),
(3, 'BADGE003', 3, 1, NOW()),
(4, 'BADGE004', 4, 1, NOW()),
(5, 'BADGE005', 5, 1, NOW()),
(6, 'BADGE006', 6, 1, NOW()),
(7, 'BADGE007', 7, 1, NOW()),
(8, 'BADGE008', 8, 1, NOW()),
(9, 'BADGE009', 9, 1, NOW()),
(10, 'BADGE010', 10, 1, NOW()),
(11, 'BADGE011', 11, 1, NOW()),
(12, 'BADGE012', 12, 1, NOW()),
(13, 'BADGE013', 13, 1, NOW()),
(14, 'BADGE014', 14, 1, NOW()),
(15, 'BADGE015', 15, 1, NOW()),
(16, 'BADGE016', 16, 1, NOW());

-- =====================================================
-- 4. Sites
-- =====================================================
INSERT INTO Sites (Id, Name, Code, Address, City, PostalCode, Country, Latitude, Longitude, SiteManagerId, IsActive, Notes, CreatedAt) VALUES
(1, 'Sede Centrale', 'HQ', 'Via Roma 100', 'Milano', '20100', 'Italia', 45.4642, 9.1900, 1, 1, 'Sede principale con uffici amministrativi', NOW()),
(2, 'Stabilimento Produzione Nord', 'PROD-N', 'Via Industria 50', 'Torino', '10100', 'Italia', 45.0703, 7.6869, 2, 1, 'Stabilimento produttivo principale', NOW()),
(3, 'Magazzino Logistico', 'LOG-1', 'Via Logistica 25', 'Bologna', '40100', 'Italia', 44.4949, 11.3426, 3, 1, 'Centro logistico e magazzino principale', NOW()),
(4, 'Centro Qualità', 'QA-1', 'Viale Certificazione 10', 'Firenze', '50100', 'Italia', 43.7696, 11.2558, 4, 1, 'Laboratorio controllo qualità', NOW());

-- =====================================================
-- 5. Employee Groups
-- =====================================================
INSERT INTO EmployeeGroups (Id, Name, Description, GroupLeaderId, DefaultSiteId, Color, IsActive, CreatedAt) VALUES
(1, 'Turno Mattina Produzione', 'Operatori turno mattutino 06:00-14:00', 2, 2, '#10b981', 1, NOW()),
(2, 'Turno Pomeriggio Produzione', 'Operatori turno pomeridiano 14:00-22:00', 2, 2, '#f59e0b', 1, NOW()),
(3, 'Team Logistica', 'Squadra logistica e magazzino', 3, 3, '#3b82f6', 1, NOW()),
(4, 'Team Qualità', 'Ispettori controllo qualità', 4, 4, '#8b5cf6', 1, NOW()),
(5, 'Squadra Manutenzione', 'Tecnici manutenzione impianti', NULL, 2, '#ef4444', 1, NOW());

-- =====================================================
-- 6. User Groups (Many-to-Many)
-- =====================================================
INSERT INTO UserGroups (UserId, EmployeeGroupId, JoinedAt, RoleInGroup) VALUES
(5, 1, '2024-02-01', 'member'),
(6, 1, '2024-02-01', 'member'),
(7, 2, '2024-02-15', 'member'),
(8, 2, '2024-03-01', 'member'),
(9, 3, '2024-03-01', 'member'),
(10, 3, '2024-03-15', 'member'),
(11, 3, '2024-04-01', 'member'),
(12, 4, '2024-04-01', 'member'),
(13, 4, '2024-04-15', 'member'),
(14, 5, '2024-05-01', 'member'),
(15, 5, '2024-05-01', 'member');

-- =====================================================
-- 7. User Sites
-- =====================================================
INSERT INTO UserSites (UserId, SiteId, IsPrimary, EffectiveFrom, EffectiveTo) VALUES
(1, 1, 1, '2024-01-01', NULL),
(2, 2, 1, '2024-01-01', NULL),
(5, 2, 1, '2024-02-01', NULL),
(6, 2, 1, '2024-02-01', NULL),
(7, 2, 1, '2024-02-15', NULL),
(8, 2, 1, '2024-03-01', NULL),
(3, 3, 1, '2024-01-01', NULL),
(9, 3, 1, '2024-03-01', NULL),
(10, 3, 1, '2024-03-15', NULL),
(11, 3, 1, '2024-04-01', NULL),
(4, 4, 1, '2024-01-01', NULL),
(12, 4, 1, '2024-04-01', NULL),
(13, 4, 1, '2024-04-15', NULL),
(14, 2, 1, '2024-05-01', NULL),
(15, 2, 1, '2024-05-01', NULL);

-- =====================================================
-- 8. Vehicles
-- =====================================================
INSERT INTO Vehicles (Id, LicensePlate, VehicleType, Brand, Model, Year, Color, CurrentSiteId, Status, Mileage, LastMaintenanceDate, NextMaintenanceDate, InsuranceExpiryDate, TaxExpiryDate, InspectionExpiryDate, Notes, IsActive, CreatedAt) VALUES
(1, 'AB123CD', 'Van', 'Fiat', 'Ducato', 2022, 'Bianco', 3, 'available', 45000, '2024-10-01', '2025-04-01', '2025-12-31', '2025-06-30', '2025-08-15', 'Furgone logistica principale', 1, NOW()),
(2, 'EF456GH', 'Van', 'Ford', 'Transit', 2023, 'Blu', 2, 'in_use', 28000, '2024-09-15', '2025-03-15', '2025-11-30', '2025-05-31', '2025-07-20', 'Furgone produzione', 1, NOW()),
(3, 'IJ789KL', 'Truck', 'Toyota', 'Hilux', 2021, 'Grigio', 2, 'available', 67000, '2024-08-20', '2025-02-20', '2025-10-31', '2025-04-30', '2025-06-15', 'Pickup manutenzione', 1, NOW()),
(4, 'MN012OP', 'Van', 'Volkswagen', 'Caddy', 2023, 'Bianco', 1, 'available', 15000, '2024-11-01', '2025-05-01', '2026-01-31', '2025-07-31', '2025-09-10', 'Furgone sede centrale', 1, NOW()),
(5, 'QR345ST', 'Van', 'Renault', 'Master', 2022, 'Rosso', 3, 'maintenance', 52000, '2024-10-10', '2025-04-10', '2025-12-15', '2025-06-15', '2025-08-01', 'In manutenzione straordinaria', 1, NOW());

-- =====================================================
-- 9. Vehicle Assignments
-- =====================================================
INSERT INTO VehicleAssignments (VehicleId, UserId, AssignedAt, ReturnedAt, Purpose, StartingMileage, EndingMileage, Notes) VALUES
(2, 5, '2024-11-01 08:00:00', NULL, 'Trasporti produzione', 28000, NULL, 'Assegnazione corrente per trasporti produzione'),
(1, 9, '2024-10-15 07:30:00', '2024-10-31 18:00:00', 'Consegne mensili', 43500, 45000, 'Consegne ottobre'),
(3, 14, '2024-10-01 08:00:00', '2024-10-15 17:00:00', 'Interventi manutenzione', 66200, 67000, 'Interventi manutenzione');

SELECT 'Core tables populated successfully!' AS Result;
SELECT COUNT(*) AS Departments FROM Departments;
SELECT COUNT(*) AS Users FROM Users;
SELECT COUNT(*) AS Sites FROM Sites;
SELECT COUNT(*) AS Groups FROM EmployeeGroups;
SELECT COUNT(*) AS Vehicles FROM Vehicles;
