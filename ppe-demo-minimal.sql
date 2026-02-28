-- =====================================================
-- DATI DEMO MINIMI PER SISTEMA DPI - SmartTimbra
-- =====================================================

USE BadgeSystemDB;

SET FOREIGN_KEY_CHECKS = 0;

-- Pulisci dati DPI esistenti
DELETE FROM PPENotifications WHERE Type IN ('ExpiryWarning', 'RequestPending', 'RequestApproved', 'RequestRejected', 'RequestFulfilled', 'LowStock', 'ReorderNeeded', 'NewSizeEntry', 'SizeFormCompleted');
DELETE FROM PPERequests;
DELETE FROM UserSizes;
DELETE FROM PPEAssignments;
DELETE FROM PPEInventories;
DELETE FROM PPEItems;
DELETE FROM PPETypes;

SET FOREIGN_KEY_CHECKS = 1;

-- Reset auto-increment
ALTER TABLE PPETypes AUTO_INCREMENT = 1;
ALTER TABLE PPEItems AUTO_INCREMENT = 1;
ALTER TABLE PPEInventories AUTO_INCREMENT = 1;
ALTER TABLE UserSizes AUTO_INCREMENT = 1;
ALTER TABLE PPERequests AUTO_INCREMENT = 1;

-- =====================================================
-- 1. TIPI DPI
-- =====================================================

INSERT INTO PPETypes (Name, Description, Category, IsMandatory, IsActive, MinimumStockLevel, ReorderPoint, CreatedAt, UpdatedAt) VALUES
('Casco di Sicurezza', 'Casco protettivo per cantiere', 'Head', 1, 1, 10, 20, NOW(), NOW()),
('Scarpe Antinfortunistiche', 'Calzature di sicurezza S3', 'Feet', 1, 1, 20, 30, NOW(), NOW()),
('Guanti da Lavoro', 'Guanti protettivi EN 388', 'Hands', 1, 1, 50, 100, NOW(), NOW()),
('Occhiali Protettivi', 'Occhiali di protezione', 'Eyes', 1, 1, 15, 25, NOW(), NOW()),
('Gilet Alta Visibilit\u00e0', 'Gilet catarifrangente', 'Body', 1, 1, 30, 50, NOW(), NOW());

-- =====================================================
-- 2. INVENTARIO
-- =====================================================

INSERT INTO PPEInventories (PPETypeId, Size, QuantityInStock, QuantityOnOrder, QuantityAssigned, LastStockCheck, CreatedAt, UpdatedAt, Notes) VALUES
(1, NULL, 25, 10, 0, NOW(), NOW(), NOW(), 'Fornitura regolare'),
(2, '42', 22, 0, 0, NOW(), NOW(), NOW(), NULL),
(2, '43', 20, 0, 0, NOW(), NOW(), NOW(), NULL),
(2, '44', 16, 10, 0, NOW(), NOW(), NOW(), 'In riordino'),
(2, '46', 7, 15, 0, NOW(), NOW(), NOW(), 'Scorte basse'),
(3, 'M', 60, 0, 0, NOW(), NOW(), NOW(), NULL),
(3, 'L', 55, 0, 0, NOW(), NOW(), NOW(), NULL),
(3, 'XL', 35, 20, 0, NOW(), NOW(), NOW(), NULL),
(3, 'XXL', 8, 30, 0, NOW(), NOW(), NOW(), 'Scorte basse'),
(4, NULL, 30, 0, 0, NOW(), NOW(), NOW(), 'Stock buono'),
(5, 'L', 28, 0, 0, NOW(), NOW(), NOW(), NULL),
(5, 'XL', 18, 0, 0, NOW(), NOW(), NOW(), NULL);

-- =====================================================
-- 3. ARTICOLI DPI
-- =====================================================

INSERT INTO PPEItems (PPETypeId, SerialNumber, Status, PurchaseDate, ExpiryDate, Brand, Model, Size, CreatedAt, UpdatedAt, Notes) VALUES
(1, 'HELM-001', 'InStock', '2024-01-15', '2029-01-15', 'MSA Safety', 'V-Gard', NULL, NOW(), NOW(), 'Casco bianco'),
(1, 'HELM-002', 'InStock', '2024-01-15', '2029-01-15', 'MSA Safety', 'V-Gard', NULL, NOW(), NOW(), 'Casco bianco'),
(1, 'HELM-005', 'InStock', '2024-03-05', '2025-02-15', 'MSA Safety', 'V-Gard', NULL, NOW(), NOW(), 'IN SCADENZA'),
(2, 'SHOE-001', 'InStock', '2024-06-01', '2026-06-01', 'Diadora', 'Glove Tech', '42', NOW(), NOW(), NULL),
(2, 'SHOE-002', 'InStock', '2024-06-01', '2026-06-01', 'Diadora', 'Glove Tech', '43', NOW(), NOW(), NULL),
(2, 'SHOE-007', 'InStock', '2024-08-20', '2025-02-20', 'U-Power', 'Red Lion', '42', NOW(), NOW(), 'IN SCADENZA'),
(3, 'GLOVE-001', 'InStock', '2024-09-01', '2026-09-01', 'Ansell', 'HyFlex', 'M', NOW(), NOW(), 'Confezione 12 paia'),
(3, 'GLOVE-002', 'InStock', '2024-09-01', '2026-09-01', 'Ansell', 'HyFlex', 'L', NOW(), NOW(), 'Confezione 12 paia'),
(4, 'GLASS-001', 'InStock', '2024-05-10', NULL, '3M', 'Virtua', NULL, NOW(), NOW(), 'Lenti trasparenti'),
(4, 'GLASS-002', 'InStock', '2024-05-10', NULL, '3M', 'Virtua', NULL, NOW(), NOW(), 'Lenti trasparenti'),
(5, 'VEST-001', 'InStock', '2024-04-01', '2027-04-01', 'Portwest', 'C470', 'L', NOW(), NOW(), 'Giallo'),
(5, 'VEST-002', 'InStock', '2024-04-01', '2027-04-01', 'Portwest', 'C470', 'XL', NOW(), NOW(), 'Giallo');

-- =====================================================
-- 4. TAGLIE UTENTI
-- =====================================================

INSERT INTO UserSizes (UserId, PPETypeId, Size, RecordedAt, UpdatedAt, Notes)
SELECT 1, 1, 'Unica', NOW(), NOW(), NULL FROM Users WHERE Id = 1 LIMIT 1;

INSERT INTO UserSizes (UserId, PPETypeId, Size, RecordedAt, UpdatedAt, Notes)
SELECT 1, 2, '42', NOW(), NOW(), NULL FROM Users WHERE Id = 1 LIMIT 1;

INSERT INTO UserSizes (UserId, PPETypeId, Size, RecordedAt, UpdatedAt, Notes)
SELECT 1, 3, 'L', NOW(), NOW(), NULL FROM Users WHERE Id = 1 LIMIT 1;

UPDATE Users SET HasCompletedSizeForm = 1, SizeFormCompletedAt = NOW() WHERE Id = 1;

-- =====================================================
-- 5. RICHIESTE DPI
-- =====================================================

INSERT INTO PPERequests (UserId, PPETypeId, Size, Reason, Status, TicketNumber, RequestDate, CreatedAt, Notes)
SELECT 2, 1, NULL, 'Primo utilizzo - nuovo assunto', 'Pending', 'PPE-20250130-00001', DATE_SUB(NOW(), INTERVAL 2 DAY), DATE_SUB(NOW(), INTERVAL 2 DAY), 'Urgente'
FROM Users WHERE Id = 2 LIMIT 1;

INSERT INTO PPERequests (UserId, PPETypeId, Size, Reason, Status, TicketNumber, RequestDate, CreatedAt, Notes)
SELECT 3, 2, '41', 'Sostituzione - Usurato', 'Pending', 'PPE-20250130-00002', DATE_SUB(NOW(), INTERVAL 1 DAY), DATE_SUB(NOW(), INTERVAL 1 DAY), NULL
FROM Users WHERE Id = 3 LIMIT 1;

INSERT INTO PPERequests (UserId, PPETypeId, Size, Reason, Status, TicketNumber, RequestDate, ApprovedDate, ApprovedByUserId, CreatedAt, Notes)
SELECT 4, 5, 'L', 'Primo utilizzo', 'Approved', 'PPE-20250128-00001', DATE_SUB(NOW(), INTERVAL 5 DAY), DATE_SUB(NOW(), INTERVAL 4 DAY), 1, DATE_SUB(NOW(), INTERVAL 5 DAY), 'Approvato'
FROM Users WHERE Id = 4 LIMIT 1;

-- =====================================================
-- 6. NOTIFICHE
-- =====================================================

INSERT INTO PPENotifications (Type, UserId, Message, IsRead, CreatedAt, Priority, PPERequestId) VALUES
('RequestPending', NULL, 'Nuova richiesta DPI - Ticket PPE-20250130-00001', 0, DATE_SUB(NOW(), INTERVAL 2 DAY), 'Normal', 1),
('RequestPending', NULL, 'Nuova richiesta DPI - Ticket PPE-20250130-00002', 0, DATE_SUB(NOW(), INTERVAL 1 DAY), 'Normal', 2),
('LowStock', NULL, 'Scorte basse per Guanti (XXL) - Disponibili: 8 unità', 0, DATE_SUB(NOW(), INTERVAL 1 DAY), 'High', NULL),
('LowStock', NULL, 'Scorte basse per Scarpe (46) - Disponibili: 7 unità', 0, DATE_SUB(NOW(), INTERVAL 2 DAY), 'High', NULL);

-- =====================================================
-- RIEPILOGO
-- =====================================================

SELECT 'DATI DEMO CARICATI CON SUCCESSO!' as Result;

SELECT 'Tipi DPI' as Tabella, COUNT(*) as Record FROM PPETypes
UNION ALL
SELECT 'Inventario', COUNT(*) FROM PPEInventories
UNION ALL
SELECT 'Articoli', COUNT(*) FROM PPEItems
UNION ALL
SELECT 'Richieste', COUNT(*) FROM PPERequests
UNION ALL
SELECT 'Notifiche', COUNT(*) FROM PPENotifications;
