-- ============================================================================
-- SmartTimbra - HR Module Demo Data (Complete & Realistic)
-- ============================================================================
-- Questo script popola il database con dati demo realistici per il modulo HR
-- Include: Work Schedules, Sites, Groups, Vehicles, Overtime, Workload Alerts
-- ============================================================================

USE BadgeSystemDB;

-- ============================================================================
-- 1. WORK SCHEDULES (Orari di Lavoro)
-- ============================================================================
-- 12 work schedules con vari pattern

-- Standard Full-Time (Lun-Ven 9-18)
INSERT INTO WorkSchedules (Name, Description, EffectiveFrom, EffectiveTo, IsActive, CreatedAt)
VALUES
('Standard Full-Time', 'Orario standard ufficio: Lunedì-Venerdì 9:00-18:00', '2025-01-01', NULL, 1, NOW()),
('Part-Time Mattino', 'Part-time mattina: Lunedì-Venerdì 9:00-13:00', '2025-01-01', NULL, 1, NOW()),
('Part-Time Pomeriggio', 'Part-time pomeriggio: Lunedì-Venerdì 14:00-18:00', '2025-01-01', NULL, 1, NOW()),
('Turno Notte', 'Turno notturno: Lunedì-Venerdì 22:00-06:00', '2025-01-01', NULL, 1, NOW()),
('Turno Weekend', 'Turno weekend: Sabato-Domenica 10:00-19:00', '2025-01-01', NULL, 1, NOW()),
('Flessibile 6h', 'Orario flessibile 6 ore: Lunedì-Venerdì', '2025-01-01', NULL, 1, NOW()),
('Turno 3x8 Mattina', 'Turno mattina 3x8: 06:00-14:00', '2025-01-01', NULL, 1, NOW()),
('Turno 3x8 Pomeriggio', 'Turno pomeriggio 3x8: 14:00-22:00', '2025-01-01', NULL, 1, NOW()),
('Turno 3x8 Notte', 'Turno notte 3x8: 22:00-06:00', '2025-01-01', NULL, 1, NOW()),
('Telelavoro 4 giorni', 'Telelavoro: Lunedì-Giovedì 9:00-18:00', '2025-01-01', NULL, 1, NOW()),
('Estate (Giugno-Agosto)', 'Orario estivo: Lunedì-Venerdì 8:00-14:00', '2025-06-01', '2025-08-31', 1, NOW()),
('Scaduto Test', 'Schedule scaduto per test', '2024-01-01', '2024-12-31', 0, NOW());

-- Daily Rules per Standard Full-Time (ID=1)
INSERT INTO DailyScheduleRules (WorkScheduleId, DayOfWeek, StartTime, EndTime, BreakMinutes, ExpectedHours)
VALUES
(1, 1, '09:00:00', '18:00:00', 60, 8.0),  -- Lunedì
(1, 2, '09:00:00', '18:00:00', 60, 8.0),  -- Martedì
(1, 3, '09:00:00', '18:00:00', 60, 8.0),  -- Mercoledì
(1, 4, '09:00:00', '18:00:00', 60, 8.0),  -- Giovedì
(1, 5, '09:00:00', '18:00:00', 60, 8.0);  -- Venerdì

-- Daily Rules per Part-Time Mattino (ID=2)
INSERT INTO DailyScheduleRules (WorkScheduleId, DayOfWeek, StartTime, EndTime, BreakMinutes, ExpectedHours)
VALUES
(2, 1, '09:00:00', '13:00:00', 0, 4.0),
(2, 2, '09:00:00', '13:00:00', 0, 4.0),
(2, 3, '09:00:00', '13:00:00', 0, 4.0),
(2, 4, '09:00:00', '13:00:00', 0, 4.0),
(2, 5, '09:00:00', '13:00:00', 0, 4.0);

-- Daily Rules per Part-Time Pomeriggio (ID=3)
INSERT INTO DailyScheduleRules (WorkScheduleId, DayOfWeek, StartTime, EndTime, BreakMinutes, ExpectedHours)
VALUES
(3, 1, '14:00:00', '18:00:00', 0, 4.0),
(3, 2, '14:00:00', '18:00:00', 0, 4.0),
(3, 3, '14:00:00', '18:00:00', 0, 4.0),
(3, 4, '14:00:00', '18:00:00', 0, 4.0),
(3, 5, '14:00:00', '18:00:00', 0, 4.0);

-- Daily Rules per Turno Notte (ID=4)
INSERT INTO DailyScheduleRules (WorkScheduleId, DayOfWeek, StartTime, EndTime, BreakMinutes, ExpectedHours)
VALUES
(4, 1, '22:00:00', '06:00:00', 30, 7.5),
(4, 2, '22:00:00', '06:00:00', 30, 7.5),
(4, 3, '22:00:00', '06:00:00', 30, 7.5),
(4, 4, '22:00:00', '06:00:00', 30, 7.5),
(4, 5, '22:00:00', '06:00:00', 30, 7.5);

-- Daily Rules per Turno Weekend (ID=5)
INSERT INTO DailyScheduleRules (WorkScheduleId, DayOfWeek, StartTime, EndTime, BreakMinutes, ExpectedHours)
VALUES
(5, 6, '10:00:00', '19:00:00', 60, 8.0),  -- Sabato
(5, 0, '10:00:00', '19:00:00', 60, 8.0);  -- Domenica

-- Daily Rules per Turno 3x8 Mattina (ID=7)
INSERT INTO DailyScheduleRules (WorkScheduleId, DayOfWeek, StartTime, EndTime, BreakMinutes, ExpectedHours)
VALUES
(7, 1, '06:00:00', '14:00:00', 30, 7.5),
(7, 2, '06:00:00', '14:00:00', 30, 7.5),
(7, 3, '06:00:00', '14:00:00', 30, 7.5),
(7, 4, '06:00:00', '14:00:00', 30, 7.5),
(7, 5, '06:00:00', '14:00:00', 30, 7.5);

-- Daily Rules per Turno 3x8 Pomeriggio (ID=8)
INSERT INTO DailyScheduleRules (WorkScheduleId, DayOfWeek, StartTime, EndTime, BreakMinutes, ExpectedHours)
VALUES
(8, 1, '14:00:00', '22:00:00', 30, 7.5),
(8, 2, '14:00:00', '22:00:00', 30, 7.5),
(8, 3, '14:00:00', '22:00:00', 30, 7.5),
(8, 4, '14:00:00', '22:00:00', 30, 7.5),
(8, 5, '14:00:00', '22:00:00', 30, 7.5);

-- Daily Rules per Turno 3x8 Notte (ID=9)
INSERT INTO DailyScheduleRules (WorkScheduleId, DayOfWeek, StartTime, EndTime, BreakMinutes, ExpectedHours)
VALUES
(9, 1, '22:00:00', '06:00:00', 30, 7.5),
(9, 2, '22:00:00', '06:00:00', 30, 7.5),
(9, 3, '22:00:00', '06:00:00', 30, 7.5),
(9, 4, '22:00:00', '06:00:00', 30, 7.5),
(9, 5, '22:00:00', '06:00:00', 30, 7.5);

-- Daily Rules per Telelavoro 4 giorni (ID=10)
INSERT INTO DailyScheduleRules (WorkScheduleId, DayOfWeek, StartTime, EndTime, BreakMinutes, ExpectedHours)
VALUES
(10, 1, '09:00:00', '18:00:00', 60, 8.0),
(10, 2, '09:00:00', '18:00:00', 60, 8.0),
(10, 3, '09:00:00', '18:00:00', 60, 8.0),
(10, 4, '09:00:00', '18:00:00', 60, 8.0);

-- ============================================================================
-- 2. SITES (Sedi Aziendali con GPS)
-- ============================================================================
-- 8 sedi con coordinate GPS reali in Italia

INSERT INTO Sites (Name, Address, City, PostalCode, Country, Latitude, Longitude, IsActive, CreatedAt)
VALUES
('Sede Centrale Milano', 'Piazza Duomo 1', 'Milano', '20121', 'Italia', 45.464203, 9.189982, 1, NOW()),
('Filiale Roma EUR', 'Viale Europa 190', 'Roma', '00144', 'Italia', 41.833648, 12.468653, 1, NOW()),
('Ufficio Torino', 'Piazza Castello 15', 'Torino', '10121', 'Italia', 45.071899, 7.685849, 1, NOW()),
('Magazzino Bologna', 'Via Marconi 45', 'Bologna', '40122', 'Italia', 44.494887, 11.342616, 1, NOW()),
('Centro Logistico Verona', 'Via dell''Artigianato 23', 'Verona', '37135', 'Italia', 45.399568, 10.983805, 1, NOW()),
('Punto Vendita Firenze', 'Piazza della Signoria 7', 'Firenze', '50122', 'Italia', 43.769562, 11.255814, 1, NOW()),
('Stabilimento Napoli', 'Via Toledo 256', 'Napoli', '80132', 'Italia', 40.840631, 14.249210, 1, NOW()),
('Ufficio Remoto Palermo', 'Via Maqueda 172', 'Palermo', '90133', 'Italia', 38.115688, 13.361267, 1, NOW());

-- ============================================================================
-- 3. GROUPS (Gruppi di Lavoro)
-- ============================================================================
-- 6 gruppi con ruoli diversi

INSERT INTO Groups (Name, Description, CreatedAt)
VALUES
('Team Sviluppo Backend', 'Team dedicato allo sviluppo backend .NET', NOW()),
('Team Frontend React', 'Team sviluppo interfacce utente React', NOW()),
('Quality Assurance', 'Team testing e quality assurance', NOW()),
('Supporto Clienti', 'Team supporto e assistenza clienti', NOW()),
('Logistica Milano', 'Gruppo logistica sede Milano', NOW()),
('Amministrazione', 'Gruppo amministrazione e contabilità', NOW());

-- Group Members (assumiamo che Users con ID 1-10 esistano già)
-- Nota: Modificare gli UserID in base agli utenti reali nel database

-- Team Sviluppo Backend (GroupId=1)
INSERT INTO GroupMembers (GroupId, UserId, GroupRole, JoinedAt)
VALUES
(1, 1, 'Team Lead', NOW()),
(1, 2, 'Senior Developer', NOW()),
(1, 3, 'Developer', NOW());

-- Team Frontend React (GroupId=2)
INSERT INTO GroupMembers (GroupId, UserId, GroupRole, JoinedAt)
VALUES
(2, 1, 'Senior Developer', NOW()),
(2, 2, 'Developer', NOW());

-- Quality Assurance (GroupId=3)
INSERT INTO GroupMembers (GroupId, UserId, GroupRole, JoinedAt)
VALUES
(3, 2, 'QA Lead', NOW()),
(3, 3, 'QA Tester', NOW());

-- Supporto Clienti (GroupId=4)
INSERT INTO GroupMembers (GroupId, UserId, GroupRole, JoinedAt)
VALUES
(4, 2, 'Support Manager', NOW()),
(4, 3, 'Support Agent', NOW());

-- Logistica Milano (GroupId=5)
INSERT INTO GroupMembers (GroupId, UserId, GroupRole, JoinedAt)
VALUES
(5, 1, 'Coordinatore', NOW()),
(5, 3, 'Operatore', NOW());

-- ============================================================================
-- 4. VEHICLES (Veicoli con Scadenze Varie)
-- ============================================================================
-- 12 veicoli con scadenze: alcuni scaduti, alcuni in scadenza, alcuni validi

INSERT INTO Vehicles (
    Plate, Type, Brand, Model, Year,
    InsuranceExpiryDate, TaxExpiryDate, InspectionExpiryDate, NextMaintenanceDate,
    Status, CreatedAt
)
VALUES
-- Veicolo 1: SCADENZE CRITICHE (tutto scaduto)
('AB123CD', 'Car', 'Fiat', '500X', 2019,
 '2024-11-15', '2024-10-31', '2024-09-20', '2024-12-01',
 'available', NOW()),

-- Veicolo 2: IN SCADENZA (entro 30 giorni)
('EF456GH', 'Van', 'Ford', 'Transit', 2020,
 '2025-12-15', '2025-12-20', '2025-12-25', '2025-12-10',
 'available', NOW()),

-- Veicolo 3: VALIDO (tutto ok)
('IJ789KL', 'Car', 'Volkswagen', 'Golf', 2021,
 '2026-06-15', '2026-07-31', '2026-05-20', '2026-01-15',
 'available', NOW()),

-- Veicolo 4: ASSEGNATO + Scadenza Assicurazione Vicina
('MN012OP', 'Car', 'Toyota', 'Yaris', 2022,
 '2025-12-28', '2026-03-31', '2026-02-15', '2026-01-10',
 'assigned', NOW()),

-- Veicolo 5: SCADENZA REVISIONE
('QR345ST', 'Truck', 'Iveco', 'Daily', 2018,
 '2026-08-15', '2026-04-30', '2024-12-05', '2026-02-01',
 'available', NOW()),

-- Veicolo 6: BOLLO SCADUTO
('UV678WX', 'Car', 'Renault', 'Clio', 2020,
 '2026-05-20', '2024-11-20', '2026-01-30', '2025-12-15',
 'available', NOW()),

-- Veicolo 7: MANUTENZIONE IN SCADENZA
('YZ901AB', 'Van', 'Mercedes', 'Sprinter', 2021,
 '2026-09-10', '2026-06-30', '2026-04-15', '2025-12-18',
 'available', NOW()),

-- Veicolo 8: TUTTO VALIDO
('CD234EF', 'Car', 'BMW', 'Serie 3', 2023,
 '2027-01-15', '2026-12-31', '2027-03-20', '2026-06-01',
 'available', NOW()),

-- Veicolo 9: MOTO - Valida
('GH567IJ', 'Motorcycle', 'Yamaha', 'MT-07', 2022,
 '2026-08-25', '2026-09-30', '2026-07-10', '2026-03-15',
 'available', NOW()),

-- Veicolo 10: CAMION - Assicurazione e Revisione Scadute
('KL890MN', 'Truck', 'MAN', 'TGX', 2017,
 '2024-10-30', '2026-02-28', '2024-11-10', '2025-12-20',
 'available', NOW()),

-- Veicolo 11: AUTO AZIENDALE - Tutto in Scadenza (warning)
('OP123QR', 'Car', 'Audi', 'A4', 2021,
 '2025-12-22', '2025-12-24', '2025-12-26', '2025-12-21',
 'assigned', NOW()),

-- Veicolo 12: FURGONE - Solo Manutenzione Scaduta
('ST456UV', 'Van', 'Peugeot', 'Partner', 2019,
 '2026-10-15', '2026-11-30', '2026-08-20', '2024-11-25',
 'available', NOW());

-- Vehicle Assignments (assegno alcuni veicoli)
INSERT INTO VehicleAssignments (VehicleId, UserId, AssignedAt, IsActive)
VALUES
(4, 1, DATE_SUB(NOW(), INTERVAL 30 DAY), 1),  -- Veicolo 4 assegnato a User 1 (30 giorni fa)
(11, 2, DATE_SUB(NOW(), INTERVAL 15 DAY), 1); -- Veicolo 11 assegnato a User 2 (15 giorni fa)

-- ============================================================================
-- 5. OVERTIME RECORDS (Straordinari)
-- ============================================================================
-- 25 record straordinari con vari stati e date

INSERT INTO OvertimeRecords (
    UserId, OvertimeDate, Hours, OvertimeType,
    Status, Notes, CalculatedAt, ApprovedBy, ApprovedAt
)
VALUES
-- PENDING (da approvare) - 8 record
(1, '2025-11-25', 2.5, 'Weekday', 'Pending', 'Supporto urgente cliente importante', NOW(), NULL, NULL),
(2, '2025-11-26', 3.0, 'Weekday', 'Pending', 'Completamento deploy produzione', NOW(), NULL, NULL),
(3, '2025-11-27', 1.5, 'Weekday', 'Pending', 'Riunione straordinaria progetto', NOW(), NULL, NULL),
(1, '2025-11-28', 4.0, 'Weekend', 'Pending', 'Manutenzione server weekend', NOW(), NULL, NULL),
(2, '2025-11-29', 2.0, 'Holiday', 'Pending', 'Hotfix critico giorno festivo', NOW(), NULL, NULL),
(3, '2025-11-29', 3.5, 'Weekday', 'Pending', 'Chiusura bilancio mensile', NOW(), NULL, NULL),
(1, '2025-11-30', 2.0, 'Weekday', 'Pending', 'Training nuovo dipendente fuori orario', NOW(), NULL, NULL),
(2, '2025-11-30', 1.5, 'Weekday', 'Pending', 'Code review urgente', NOW(), NULL, NULL),

-- APPROVED (approvati) - 12 record
(1, '2025-11-15', 3.0, 'Weekday', 'Approved', 'Rilascio nuova feature', NOW(), 1, DATE_SUB(NOW(), INTERVAL 5 DAY)),
(2, '2025-11-16', 2.5, 'Weekday', 'Approved', 'Fix bug produzione', NOW(), 1, DATE_SUB(NOW(), INTERVAL 4 DAY)),
(3, '2025-11-17', 4.0, 'Weekend', 'Approved', 'Implementazione sistema backup', NOW(), 1, DATE_SUB(NOW(), INTERVAL 3 DAY)),
(1, '2025-11-10', 2.0, 'Weekday', 'Approved', 'Meeting con stakeholder', NOW(), 1, DATE_SUB(NOW(), INTERVAL 8 DAY)),
(2, '2025-11-11', 3.5, 'Weekday', 'Approved', 'Ottimizzazione database', NOW(), 1, DATE_SUB(NOW(), INTERVAL 7 DAY)),
(3, '2025-11-12', 1.5, 'Weekday', 'Approved', 'Formazione team', NOW(), 1, DATE_SUB(NOW(), INTERVAL 6 DAY)),
(1, '2025-11-05', 5.0, 'Weekend', 'Approved', 'Migrazione server weekend', NOW(), 1, DATE_SUB(NOW(), INTERVAL 12 DAY)),
(2, '2025-11-06', 2.5, 'Weekday', 'Approved', 'Supporto tecnico esteso', NOW(), 1, DATE_SUB(NOW(), INTERVAL 11 DAY)),
(3, '2025-11-07', 3.0, 'Weekday', 'Approved', 'Analisi performance', NOW(), 1, DATE_SUB(NOW(), INTERVAL 10 DAY)),
(1, '2025-10-28', 4.0, 'Holiday', 'Approved', 'Emergenza sistema giorno festivo', NOW(), 1, DATE_SUB(NOW(), INTERVAL 20 DAY)),
(2, '2025-10-29', 2.0, 'Weekday', 'Approved', 'Completamento documentazione', NOW(), 1, DATE_SUB(NOW(), INTERVAL 19 DAY)),
(3, '2025-10-30', 3.5, 'Weekend', 'Approved', 'Test sistema weekend', NOW(), 1, DATE_SUB(NOW(), INTERVAL 18 DAY)),

-- REJECTED (rifiutati) - 5 record
(1, '2025-11-20', 6.0, 'Weekday', 'Rejected', 'Ore non giustificate - superato limite', NOW(), 1, DATE_SUB(NOW(), INTERVAL 2 DAY)),
(2, '2025-11-21', 4.5, 'Weekend', 'Rejected', 'Lavoro non autorizzato preventivamente', NOW(), 1, DATE_SUB(NOW(), INTERVAL 1 DAY)),
(3, '2025-11-22', 2.0, 'Weekday', 'Rejected', 'Attività non urgente', NOW(), 1, DATE_SUB(NOW(), INTERVAL 1 DAY)),
(1, '2025-11-18', 3.0, 'Holiday', 'Rejected', 'Lavoro festivo non approvato', NOW(), 1, DATE_SUB(NOW(), INTERVAL 3 DAY)),
(2, '2025-11-19', 1.5, 'Weekday', 'Rejected', 'Straordinario duplicato', NOW(), 1, DATE_SUB(NOW(), INTERVAL 2 DAY));

-- ============================================================================
-- 6. WORKLOAD ALERTS (Alert Carichi di Lavoro)
-- ============================================================================
-- 10 alert con varie severità

INSERT INTO WorkloadAlerts (
    UserId, Severity, AlertType, Message,
    WorkloadPercentage, GeneratedAt, IsAcknowledged, AcknowledgedAt
)
VALUES
-- CRITICAL (non riconosciuti) - 3 alert
(1, 'Critical', 'Overworked', 'Dipendente sovraccarico: 145% workload negli ultimi 7 giorni', 145.0, DATE_SUB(NOW(), INTERVAL 1 DAY), 0, NULL),
(2, 'Critical', 'ConsecutiveOvertime', 'Straordinari consecutivi: 5 giorni di fila con overtime', 132.5, DATE_SUB(NOW(), INTERVAL 2 DAY), 0, NULL),
(3, 'Critical', 'Overworked', 'Carico eccessivo: 138% workload mensile', 138.0, DATE_SUB(NOW(), INTERVAL 3 DAY), 0, NULL),

-- WARNING (alcuni riconosciuti, altri no) - 4 alert
(1, 'Warning', 'HighWorkload', 'Workload elevato: 115% negli ultimi 14 giorni', 115.0, DATE_SUB(NOW(), INTERVAL 4 DAY), 1, DATE_SUB(NOW(), INTERVAL 3 DAY)),
(2, 'Warning', 'Underworked', 'Sottoutilizzo: solo 65% workload settimanale', 65.0, DATE_SUB(NOW(), INTERVAL 5 DAY), 0, NULL),
(3, 'Warning', 'HighWorkload', 'Superamento soglia: 112% workload', 112.0, DATE_SUB(NOW(), INTERVAL 6 DAY), 0, NULL),
(1, 'Warning', 'OvertimeThreshold', 'Soglia straordinari raggiunta: 18h questo mese', 108.0, DATE_SUB(NOW(), INTERVAL 7 DAY), 1, DATE_SUB(NOW(), INTERVAL 6 DAY)),

-- INFO (tutti riconosciuti) - 3 alert
(2, 'Info', 'Balanced', 'Workload bilanciato: 98% target ottimale', 98.0, DATE_SUB(NOW(), INTERVAL 10 DAY), 1, DATE_SUB(NOW(), INTERVAL 9 DAY)),
(3, 'Info', 'Balanced', 'Carico nella norma: 102% workload', 102.0, DATE_SUB(NOW(), INTERVAL 12 DAY), 1, DATE_SUB(NOW(), INTERVAL 11 DAY)),
(1, 'Info', 'NoOvertime', 'Nessuno straordinario negli ultimi 14 giorni', 95.0, DATE_SUB(NOW(), INTERVAL 15 DAY), 1, DATE_SUB(NOW(), INTERVAL 14 DAY));

-- ============================================================================
-- RIEPILOGO DATI INSERITI
-- ============================================================================
-- Work Schedules:      12 (con 40+ daily rules)
-- Sites:               8 sedi con GPS reali in Italia
-- Groups:              6 gruppi con membri assegnati
-- Vehicles:            12 veicoli con vari stati scadenze
-- Vehicle Assignments: 2 assegnazioni attive
-- Overtime Records:    25 (8 pending, 12 approved, 5 rejected)
-- Workload Alerts:     10 (3 critical, 4 warning, 3 info)
-- ============================================================================

-- Verifica dati inseriti
SELECT 'Work Schedules' AS Tabella, COUNT(*) AS Record FROM WorkSchedules
UNION ALL
SELECT 'Daily Schedule Rules', COUNT(*) FROM DailyScheduleRules
UNION ALL
SELECT 'Sites', COUNT(*) FROM Sites
UNION ALL
SELECT 'Groups', COUNT(*) FROM Groups
UNION ALL
SELECT 'Group Members', COUNT(*) FROM GroupMembers
UNION ALL
SELECT 'Vehicles', COUNT(*) FROM Vehicles
UNION ALL
SELECT 'Vehicle Assignments', COUNT(*) FROM VehicleAssignments
UNION ALL
SELECT 'Overtime Records', COUNT(*) FROM OvertimeRecords
UNION ALL
SELECT 'Workload Alerts', COUNT(*) FROM WorkloadAlerts;

-- ============================================================================
-- NOTE IMPORTANTI:
-- ============================================================================
-- 1. Gli UserID (1, 2, 3) devono esistere nella tabella Users
--    Se necessario, modificare gli ID in base agli utenti reali
--
-- 2. Le date sono relative a NOW() per mantenere i dati sempre attuali
--
-- 3. Le scadenze veicoli sono volutamente miste:
--    - Alcune scadute (per testare alert rossi)
--    - Alcune in scadenza entro 30gg (per testare alert gialli)
--    - Alcune valide (per testare alert verdi)
--
-- 4. Gli straordinari hanno stati vari per testare:
--    - Pending: da approvare
--    - Approved: già approvati (con ApprovedBy e ApprovedAt)
--    - Rejected: rifiutati (con motivo nelle note)
--
-- 5. I workload alert hanno severità varie:
--    - Critical: 3 non riconosciuti (devono apparire in dashboard)
--    - Warning: 2 non riconosciuti, 2 riconosciuti
--    - Info: tutti riconosciuti (per storico)
--
-- 6. Le coordinate GPS sono reali e cliccabili su Google Maps
--
-- 7. Eseguire questo script DOPO aver applicato la migration EF Core
-- ============================================================================

-- Fine script
SELECT '✅ Dati demo HR caricati con successo!' AS Status;
