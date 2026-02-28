-- =====================================================
-- DATI DEMO COMPLETI SISTEMA DPI - SmartTimbra (SAFE VERSION)
-- =====================================================
-- Versione che gestisce correttamente foreign keys
-- =====================================================

USE BadgeSystemDB;

-- Disabilita temporaneamente i controlli foreign key
SET FOREIGN_KEY_CHECKS = 0;

-- Pulisci dati DPI esistenti in ordine corretto
DELETE FROM PPENotifications WHERE Type IN ('ExpiryWarning', 'RequestPending', 'RequestApproved', 'RequestRejected', 'RequestFulfilled', 'LowStock', 'ReorderNeeded', 'NewSizeEntry', 'SizeFormCompleted');
DELETE FROM PPERequests;
DELETE FROM UserSizes;
DELETE FROM PPEAssignments;
DELETE FROM PPEInventories;
DELETE FROM PPEItems;
DELETE FROM PPETypes;

-- Riabilita controlli foreign key
SET FOREIGN_KEY_CHECKS = 1;

-- Reset auto-increment
ALTER TABLE PPETypes AUTO_INCREMENT = 1;
ALTER TABLE PPEItems AUTO_INCREMENT = 1;
ALTER TABLE PPEAssignments AUTO_INCREMENT = 1;
ALTER TABLE PPEInventories AUTO_INCREMENT = 1;
ALTER TABLE UserSizes AUTO_INCREMENT = 1;
ALTER TABLE PPERequests AUTO_INCREMENT = 1;
ALTER TABLE PPENotifications AUTO_INCREMENT = 1;

-- =====================================================
-- 1. TIPI DPI (con MinimumStockLevel e ReorderPoint)
-- =====================================================

INSERT INTO PPETypes (Name, Description, Category, IsMandatory, IsActive, MinimumStockLevel, ReorderPoint, CreatedAt, UpdatedAt) VALUES
-- DPI Obbligatori
('Casco di Sicurezza', 'Casco protettivo per cantiere EN 397', 'Head', 1, 1, 10, 20, NOW(), NOW()),
('Scarpe Antinfortunistiche', 'Calzature di sicurezza S3 con puntale acciaio', 'Feet', 1, 1, 20, 30, NOW(), NOW()),
('Guanti da Lavoro', 'Guanti protettivi EN 388 categoria II', 'Hands', 1, 1, 50, 100, NOW(), NOW()),
('Occhiali Protettivi', 'Occhiali di protezione EN 166', 'Eyes', 1, 1, 15, 25, NOW(), NOW()),
('Gilet Alta Visibilità', 'Gilet catarifrangente classe 2', 'Body', 1, 1, 30, 50, NOW(), NOW()),

-- DPI Opzionali
('Tappi Auricolari', 'Tappi per protezione udito SNR 33dB', 'Ears', 0, 1, 100, 200, NOW(), NOW()),
('Mascherina FFP2', 'Mascherina protettiva FFP2 EN 149', 'Respiratory', 0, 1, 200, 300, NOW(), NOW()),
('Imbracatura Anticaduta', 'Imbracatura completa EN 361', 'Fall Protection', 0, 1, 5, 10, NOW(), NOW()),
('Guanti Antitaglio', 'Guanti livello protezione 5 EN 388', 'Hands', 0, 1, 25, 40, NOW(), NOW()),
('Tuta da Lavoro', 'Tuta da lavoro resistente EN 13688', 'Body', 0, 1, 15, 25, NOW(), NOW());

-- =====================================================
-- 2. INVENTARIO
-- =====================================================

-- Caschi (taglia unica)
INSERT INTO PPEInventories (PPETypeId, Size, QuantityInStock, QuantityOnOrder, QuantityAssigned, LastStockCheck, CreatedAt, UpdatedAt, Notes)
VALUES (1, NULL, 25, 10, 0, NOW(), NOW(), NOW(), 'Fornitura regolare');

-- Scarpe (varie taglie)
INSERT INTO PPEInventories (PPETypeId, Size, QuantityInStock, QuantityOnOrder, QuantityAssigned, LastStockCheck, CreatedAt, UpdatedAt, Notes) VALUES
(2, '38', 8, 0, 0, NOW(), NOW(), NOW(), NULL),
(2, '39', 12, 0, 0, NOW(), NOW(), NOW(), NULL),
(2, '40', 15, 5, 0, NOW(), NOW(), NOW(), NULL),
(2, '41', 18, 0, 0, NOW(), NOW(), NOW(), NULL),
(2, '42', 22, 0, 0, NOW(), NOW(), NOW(), NULL),
(2, '43', 20, 0, 0, NOW(), NOW(), NOW(), NULL),
(2, '44', 16, 10, 0, NOW(), NOW(), NOW(), 'In riordino'),
(2, '45', 10, 0, 0, NOW(), NOW(), NOW(), NULL),
(2, '46', 7, 15, 0, NOW(), NOW(), NOW(), 'Scorte basse - ordinato');

-- Guanti da Lavoro (taglie)
INSERT INTO PPEInventories (PPETypeId, Size, QuantityInStock, QuantityOnOrder, QuantityAssigned, LastStockCheck, CreatedAt, UpdatedAt, Notes) VALUES
(3, 'S', 40, 0, 0, NOW(), NOW(), NOW(), NULL),
(3, 'M', 60, 0, 0, NOW(), NOW(), NOW(), NULL),
(3, 'L', 55, 0, 0, NOW(), NOW(), NOW(), NULL),
(3, 'XL', 35, 20, 0, NOW(), NOW(), NOW(), NULL),
(3, 'XXL', 8, 30, 0, NOW(), NOW(), NOW(), 'Scorte basse - ordinato');

-- Occhiali (taglia unica)
INSERT INTO PPEInventories (PPETypeId, Size, QuantityInStock, QuantityOnOrder, QuantityAssigned, LastStockCheck, CreatedAt, UpdatedAt, Notes)
VALUES (4, NULL, 30, 0, 0, NOW(), NOW(), NOW(), 'Stock buono');

-- Gilet (taglie)
INSERT INTO PPEInventories (PPETypeId, Size, QuantityInStock, QuantityOnOrder, QuantityAssigned, LastStockCheck, CreatedAt, UpdatedAt, Notes) VALUES
(5, 'S', 12, 0, 0, NOW(), NOW(), NOW(), NULL),
(5, 'M', 25, 0, 0, NOW(), NOW(), NOW(), NULL),
(5, 'L', 28, 0, 0, NOW(), NOW(), NOW(), NULL),
(5, 'XL', 18, 0, 0, NOW(), NOW(), NOW(), NULL),
(5, 'XXL', 6, 15, 0, NOW(), NOW(), NOW(), 'In riordino');

-- Altri DPI
INSERT INTO PPEInventories (PPETypeId, Size, QuantityInStock, QuantityOnOrder, QuantityAssigned, LastStockCheck, CreatedAt, UpdatedAt, Notes) VALUES
(6, NULL, 250, 0, 0, NOW(), NOW(), NOW(), 'Monouso - stock alto'),
(7, NULL, 350, 100, 0, NOW(), NOW(), NOW(), 'Monouso - consumo elevato'),
(8, 'M/L', 8, 0, 0, NOW(), NOW(), NOW(), NULL),
(8, 'XL', 4, 5, 0, NOW(), NOW(), NOW(), 'Scorte basse'),
(9, 'M', 30, 0, 0, NOW(), NOW(), NOW(), NULL),
(9, 'L', 35, 0, 0, NOW(), NOW(), NOW(), NULL),
(9, 'XL', 25, 0, 0, NOW(), NOW(), NOW(), NULL),
(10, 'M', 18, 0, 0, NOW(), NOW(), NOW(), NULL),
(10, 'L', 22, 0, 0, NOW(), NOW(), NOW(), NULL),
(10, 'XL', 15, 0, 0, NOW(), NOW(), NOW(), NULL),
(10, 'XXL', 9, 10, 0, NOW(), NOW(), NOW(), NULL);

-- =====================================================
-- 3. ARTICOLI DPI
-- =====================================================

-- Caschi
INSERT INTO PPEItems (PPETypeId, SerialNumber, Status, `Condition`, PurchaseDate, ExpiryDate, Manufacturer, Model, Size, Notes)
VALUES
(1, 'HELM-001', 'InStock', '2024-01-15', '2029-01-15', NOW(), NOW(), 'MSA Safety', 'V-Gard', NULL, 'Casco bianco'),
(1, 'HELM-002', 'InStock', '2024-01-15', '2029-01-15', NOW(), NOW(), 'MSA Safety', 'V-Gard', NULL, 'Casco bianco'),
(1, 'HELM-003', 'InStock', '2024-02-10', '2029-02-10', NOW(), NOW(), 'MSA Safety', 'V-Gard', NULL, 'Casco giallo'),
(1, 'HELM-004', 'InStock', '2024-02-10', '2029-02-10', NOW(), NOW(), 'MSA Safety', 'V-Gard', NULL, 'Casco giallo'),
(1, 'HELM-005', 'InStock', '2024-03-05', '2025-02-15', NOW(), NOW(), 'MSA Safety', 'V-Gard', NULL, 'IN SCADENZA'),
(1, 'HELM-006', 'InStock', '2024-11-20', '2029-11-20', NOW(), NOW(), 'MSA Safety', 'V-Gard', NULL, 'Nuovo arrivo');

-- Scarpe
INSERT INTO PPEItems (PPETypeId, SerialNumber, Status, `Condition`, PurchaseDate, ExpiryDate, Manufacturer, Model, Size, Notes)
VALUES
(2, 'SHOE-001', 'InStock', '2024-06-01', '2026-06-01', NOW(), NOW(), 'Diadora', 'Glove Tech Pro', '42', NULL),
(2, 'SHOE-002', 'InStock', '2024-06-01', '2026-06-01', NOW(), NOW(), 'Diadora', 'Glove Tech Pro', '43', NULL),
(2, 'SHOE-003', 'InStock', '2024-06-01', '2026-06-01', NOW(), NOW(), 'Diadora', 'Glove Tech Pro', '44', NULL),
(2, 'SHOE-004', 'InStock', '2024-07-15', '2026-07-15', NOW(), NOW(), 'U-Power', 'Red Lion', '41', NULL),
(2, 'SHOE-005', 'InStock', '2024-07-15', '2026-07-15', NOW(), NOW(), 'U-Power', 'Red Lion', '42', NULL),
(2, 'SHOE-006', 'InStock', '2024-07-15', '2026-07-15', NOW(), NOW(), 'U-Power', 'Red Lion', '43', NULL),
(2, 'SHOE-007', 'InStock', '2024-08-20', '2025-02-20', NOW(), NOW(), 'U-Power', 'Red Lion', '42', 'IN SCADENZA'),
(2, 'SHOE-008', 'InStock', '2024-10-10', '2026-10-10', NOW(), NOW(), 'Diadora', 'Glove Tech Pro', '40', NULL);

-- Guanti
INSERT INTO PPEItems (PPETypeId, SerialNumber, Status, `Condition`, PurchaseDate, ExpiryDate, Manufacturer, Model, Size, Notes)
VALUES
(3, 'GLOVE-001', 'InStock', '2024-09-01', '2026-09-01', NOW(), NOW(), 'Ansell', 'HyFlex 11-801', 'M', 'Confezione 12 paia'),
(3, 'GLOVE-002', 'InStock', '2024-09-01', '2026-09-01', NOW(), NOW(), 'Ansell', 'HyFlex 11-801', 'L', 'Confezione 12 paia'),
(3, 'GLOVE-003', 'InStock', '2024-09-15', '2026-09-15', NOW(), NOW(), 'Cofra', 'Mechanics', 'M', 'Confezione 12 paia'),
(3, 'GLOVE-004', 'InStock', '2024-09-15', '2026-09-15', NOW(), NOW(), 'Cofra', 'Mechanics', 'L', 'Confezione 12 paia'),
(3, 'GLOVE-005', 'InStock', '2024-10-01', '2026-10-01', NOW(), NOW(), 'Ansell', 'HyFlex 11-801', 'XL', 'Confezione 12 paia');

-- Occhiali
INSERT INTO PPEItems (PPETypeId, SerialNumber, Status, `Condition`, PurchaseDate, ExpiryDate, Manufacturer, Model, Size, Notes)
VALUES
(4, 'GLASS-001', 'InStock', '2024-05-10', NULL, NOW(), NOW(), '3M', 'Virtua AP', NULL, 'Lenti trasparenti'),
(4, 'GLASS-002', 'InStock', '2024-05-10', NULL, NOW(), NOW(), '3M', 'Virtua AP', NULL, 'Lenti trasparenti'),
(4, 'GLASS-003', 'InStock', '2024-06-20', NULL, NOW(), NOW(), '3M', 'Virtua AP', NULL, 'Lenti scure'),
(4, 'GLASS-004', 'InStock', '2024-07-10', NULL, NOW(), NOW(), 'Uvex', 'Sportstyle', NULL, 'Con cordino'),
(4, 'GLASS-005', 'InStock', '2024-08-15', NULL, NOW(), NOW(), 'Uvex', 'Sportstyle', NULL, 'Con cordino');

-- Gilet
INSERT INTO PPEItems (PPETypeId, SerialNumber, Status, `Condition`, PurchaseDate, ExpiryDate, Manufacturer, Model, Size, Notes)
VALUES
(5, 'VEST-001', 'InStock', '2024-04-01', '2027-04-01', NOW(), NOW(), 'Portwest', 'C470', 'L', 'Giallo fluo'),
(5, 'VEST-002', 'InStock', '2024-04-01', '2027-04-01', NOW(), NOW(), 'Portwest', 'C470', 'XL', 'Giallo fluo'),
(5, 'VEST-003', 'InStock', '2024-05-15', '2027-05-15', NOW(), NOW(), 'Portwest', 'C470', 'M', 'Arancione'),
(5, 'VEST-004', 'InStock', '2024-06-10', '2027-06-10', NOW(), NOW(), 'U-Power', 'Vision', 'L', 'Giallo fluo'),
(5, 'VEST-005', 'InStock', '2024-07-20', '2027-07-20', NOW(), NOW(), 'U-Power', 'Vision', 'XL', 'Arancione');

-- =====================================================
-- 4. TAGLIE UTENTI (per primi utenti nel sistema)
-- =====================================================

-- Verifica che esistano almeno 2 utenti e inserisci taglie
INSERT INTO UserSizes (UserId, PPETypeId, Size, RecordedAt, Notes)
SELECT 1, 1, 'Unica', NOW(), NULL FROM Users WHERE Id = 1 LIMIT 1;

INSERT INTO UserSizes (UserId, PPETypeId, Size, RecordedAt, Notes)
SELECT 1, 2, '42', NOW(), NULL FROM Users WHERE Id = 1 LIMIT 1;

INSERT INTO UserSizes (UserId, PPETypeId, Size, RecordedAt, Notes)
SELECT 1, 3, 'L', NOW(), NULL FROM Users WHERE Id = 1 LIMIT 1;

INSERT INTO UserSizes (UserId, PPETypeId, Size, RecordedAt, Notes)
SELECT 1, 4, 'Unica', NOW(), NULL FROM Users WHERE Id = 1 LIMIT 1;

INSERT INTO UserSizes (UserId, PPETypeId, Size, RecordedAt, Notes)
SELECT 1, 5, 'L', NOW(), NULL FROM Users WHERE Id = 1 LIMIT 1;

-- Marca primo utente come completato
UPDATE Users SET HasCompletedSizeForm = 1, SizeFormCompletedAt = NOW() WHERE Id = 1;

-- =====================================================
-- 5. RICHIESTE DPI (vari stati)
-- =====================================================

-- Richieste Pending (in attesa di approvazione)
INSERT INTO PPERequests (UserId, PPETypeId, Size, Reason, Status, TicketNumber, RequestDate, Notes)
SELECT 2, 1, NULL, 'Primo utilizzo - nuovo assunto', 'Pending', 'PPE-20250130-00001', DATE_SUB(NOW(), INTERVAL 2 DAY), 'Urgente per inizio lavori'
FROM Users WHERE Id = 2 LIMIT 1;

INSERT INTO PPERequests (UserId, PPETypeId, Size, Reason, Status, TicketNumber, RequestDate, Notes)
SELECT 3, 2, '41', 'Sostituzione - Usurato', 'Pending', 'PPE-20250130-00002', DATE_SUB(NOW(), INTERVAL 1 DAY), 'Scarpe vecchie consumate'
FROM Users WHERE Id = 3 LIMIT 1;

INSERT INTO PPERequests (UserId, PPETypeId, Size, Reason, Status, TicketNumber, RequestDate, Notes)
SELECT 4, 3, 'M', 'Sostituzione - Danneggiato', 'Pending', 'PPE-20250130-00003', NOW(), 'Guanti strappati durante lavoro'
FROM Users WHERE Id = 4 LIMIT 1;

-- Richiesta Approved
INSERT INTO PPERequests (UserId, PPETypeId, Size, Reason, Status, TicketNumber, RequestDate, ApprovedDate, ApprovedByUserId, Notes)
SELECT 5, 5, 'L', 'Primo utilizzo', 'Approved', 'PPE-20250128-00001', DATE_SUB(NOW(), INTERVAL 5 DAY), DATE_SUB(NOW(), INTERVAL 4 DAY), 1, 'Approvato - in attesa articolo'
FROM Users WHERE Id = 5 LIMIT 1;

-- =====================================================
-- 6. NOTIFICHE
-- =====================================================

-- Notifiche broadcast per Manager
INSERT INTO PPENotifications (Type, UserId, Message, IsRead, CreatedAt, Priority, PPERequestId)
VALUES
('RequestPending', NULL, 'Nuova richiesta DPI in attesa di approvazione - Ticket PPE-20250130-00001', 0, DATE_SUB(NOW(), INTERVAL 2 DAY), 'Normal', 1),
('RequestPending', NULL, 'Nuova richiesta DPI in attesa di approvazione - Ticket PPE-20250130-00002', 0, DATE_SUB(NOW(), INTERVAL 1 DAY), 'Normal', 2),
('RequestPending', NULL, 'Nuova richiesta DPI in attesa di approvazione - Ticket PPE-20250130-00003', 0, NOW(), 'Normal', 3),
('LowStock', NULL, 'Scorte basse per Guanti da Lavoro (XXL) - Disponibili: 8 unità', 0, DATE_SUB(NOW(), INTERVAL 1 DAY), 'High', NULL),
('LowStock', NULL, 'Scorte basse per Scarpe Antinfortunistiche (46) - Disponibili: 7 unità', 0, DATE_SUB(NOW(), INTERVAL 2 DAY), 'High', NULL);

-- =====================================================
-- RIEPILOGO
-- =====================================================

SELECT 'DATI DEMO INSERITI CON SUCCESSO!' as Result;

SELECT
    'Tipi DPI' as Tabella,
    COUNT(*) as Record
FROM PPETypes
UNION ALL
SELECT 'Inventario', COUNT(*) FROM PPEInventories
UNION ALL
SELECT 'Articoli DPI', COUNT(*) FROM PPEItems
UNION ALL
SELECT 'Taglie Utenti', COUNT(*) FROM UserSizes
UNION ALL
SELECT 'Richieste DPI', COUNT(*) FROM PPERequests
UNION ALL
SELECT 'Notifiche', COUNT(*) FROM PPENotifications;
