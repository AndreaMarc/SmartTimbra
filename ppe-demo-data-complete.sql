-- =====================================================
-- DATI DEMO COMPLETI SISTEMA DPI - SmartTimbra
-- =====================================================
-- Questo script inserisce dati demo per testare tutte le funzionalità DPI
-- Data: 2025-01-30
-- =====================================================

USE BadgeSystemDB;

-- Pulisci dati esistenti (solo per demo)
DELETE FROM PPENotifications;
DELETE FROM PPERequests;
DELETE FROM UserSizes;
DELETE FROM PPEInventories;
DELETE FROM PPEAssignments;
DELETE FROM PPEItems;
DELETE FROM PPETypes;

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

INSERT INTO PPETypes (Name, Description, Category, IsMandatory, RequiresSize, IsActive, MinimumStockLevel, ReorderPoint, CreatedAt) VALUES
-- DPI Obbligatori
('Casco di Sicurezza', 'Casco protettivo per cantiere EN 397', 'Head', 1, 0, 1, 10, 20, NOW()),
('Scarpe Antinfortunistiche', 'Calzature di sicurezza S3 con puntale acciaio', 'Feet', 1, 1, 1, 20, 30, NOW()),
('Guanti da Lavoro', 'Guanti protettivi EN 388 categoria II', 'Hands', 1, 1, 1, 50, 100, NOW()),
('Occhiali Protettivi', 'Occhiali di protezione EN 166', 'Eyes', 1, 0, 1, 15, 25, NOW()),
('Gilet Alta Visibilità', 'Gilet catarifrangente classe 2', 'Body', 1, 1, 1, 30, 50, NOW()),

-- DPI Opzionali
('Tappi Auricolari', 'Tappi per protezione udito SNR 33dB', 'Ears', 0, 0, 1, 100, 200, NOW()),
('Mascherina FFP2', 'Mascherina protettiva FFP2 EN 149', 'Respiratory', 0, 0, 1, 200, 300, NOW()),
('Imbracatura Anticaduta', 'Imbracatura completa EN 361', 'Fall Protection', 0, 1, 1, 5, 10, NOW()),
('Guanti Antitaglio', 'Guanti livello protezione 5 EN 388', 'Hands', 0, 1, 1, 25, 40, NOW()),
('Tuta da Lavoro', 'Tuta da lavoro resistente EN 13688', 'Body', 0, 1, 1, 15, 25, NOW());

-- =====================================================
-- 2. INVENTARIO (quantità in stock e in ordine)
-- =====================================================

-- Caschi (taglia unica)
INSERT INTO PPEInventories (PPETypeId, Size, QuantityInStock, QuantityOnOrder, QuantityAssigned, LastStockCheck, Notes)
VALUES (1, NULL, 25, 10, 0, NOW(), 'Fornitura regolare');

-- Scarpe (varie taglie)
INSERT INTO PPEInventories (PPETypeId, Size, QuantityInStock, QuantityOnOrder, QuantityAssigned, LastStockCheck, Notes) VALUES
(2, '38', 8, 0, 0, NOW(), NULL),
(2, '39', 12, 0, 0, NOW(), NULL),
(2, '40', 15, 5, 0, NOW(), NULL),
(2, '41', 18, 0, 0, NOW(), NULL),
(2, '42', 22, 0, 0, NOW(), NULL),
(2, '43', 20, 0, 0, NOW(), NULL),
(2, '44', 16, 10, 0, NOW(), 'In riordino'),
(2, '45', 10, 0, 0, NOW(), NULL),
(2, '46', 7, 15, 0, NOW(), 'Scorte basse - ordinato');

-- Guanti da Lavoro (taglie)
INSERT INTO PPEInventories (PPETypeId, Size, QuantityInStock, QuantityOnOrder, QuantityAssigned, LastStockCheck, Notes) VALUES
(3, 'S', 40, 0, 0, NOW(), NULL),
(3, 'M', 60, 0, 0, NOW(), NULL),
(3, 'L', 55, 0, 0, NOW(), NULL),
(3, 'XL', 35, 20, 0, NOW(), NULL),
(3, 'XXL', 8, 30, 0, NOW(), 'Scorte basse - ordinato');

-- Occhiali (taglia unica)
INSERT INTO PPEInventories (PPETypeId, Size, QuantityInStock, QuantityOnOrder, QuantityAssigned, LastStockCheck, Notes)
VALUES (4, NULL, 30, 0, 0, NOW(), 'Stock buono');

-- Gilet (taglie)
INSERT INTO PPEInventories (PPETypeId, Size, QuantityInStock, QuantityOnOrder, QuantityAssigned, LastStockCheck, Notes) VALUES
(5, 'S', 12, 0, 0, NOW(), NULL),
(5, 'M', 25, 0, 0, NOW(), NULL),
(5, 'L', 28, 0, 0, NOW(), NULL),
(5, 'XL', 18, 0, 0, NOW(), NULL),
(5, 'XXL', 6, 15, 0, NOW(), 'In riordino');

-- Tappi auricolari (taglia unica)
INSERT INTO PPEInventories (PPETypeId, Size, QuantityInStock, QuantityOnOrder, QuantityAssigned, LastStockCheck, Notes)
VALUES (6, NULL, 250, 0, 0, NOW(), 'Monouso - stock alto');

-- Mascherine FFP2 (taglia unica)
INSERT INTO PPEInventories (PPETypeId, Size, QuantityInStock, QuantityOnOrder, QuantityAssigned, LastStockCheck, Notes)
VALUES (7, NULL, 350, 100, 0, NOW(), 'Monouso - consumo elevato');

-- Imbracatura (taglie)
INSERT INTO PPEInventories (PPETypeId, Size, QuantityInStock, QuantityOnOrder, QuantityAssigned, LastStockCheck, Notes) VALUES
(8, 'M/L', 8, 0, 0, NOW(), NULL),
(8, 'XL', 4, 5, 0, NOW(), 'Scorte basse');

-- Guanti antitaglio (taglie)
INSERT INTO PPEInventories (PPETypeId, Size, QuantityInStock, QuantityOnOrder, QuantityAssigned, LastStockCheck, Notes) VALUES
(9, 'M', 30, 0, 0, NOW(), NULL),
(9, 'L', 35, 0, 0, NOW(), NULL),
(9, 'XL', 25, 0, 0, NOW(), NULL);

-- Tuta da lavoro (taglie)
INSERT INTO PPEInventories (PPETypeId, Size, QuantityInStock, QuantityOnOrder, QuantityAssigned, LastStockCheck, Notes) VALUES
(10, 'M', 18, 0, 0, NOW(), NULL),
(10, 'L', 22, 0, 0, NOW(), NULL),
(10, 'XL', 15, 0, 0, NOW(), NULL),
(10, 'XXL', 9, 10, 0, NOW(), NULL);

-- =====================================================
-- 3. ARTICOLI DPI (items fisici)
-- =====================================================

-- Caschi
INSERT INTO PPEItems (PPETypeId, SerialNumber, Status, Condition, PurchaseDate, ExpiryDate, Manufacturer, Model, Size, Notes)
VALUES
(1, 'HELM-001', 'InStock', 'New', '2024-01-15', '2029-01-15', 'MSA Safety', 'V-Gard', NULL, 'Casco bianco'),
(1, 'HELM-002', 'InStock', 'New', '2024-01-15', '2029-01-15', 'MSA Safety', 'V-Gard', NULL, 'Casco bianco'),
(1, 'HELM-003', 'InStock', 'New', '2024-02-10', '2029-02-10', 'MSA Safety', 'V-Gard', NULL, 'Casco giallo'),
(1, 'HELM-004', 'InStock', 'New', '2024-02-10', '2029-02-10', 'MSA Safety', 'V-Gard', NULL, 'Casco giallo'),
(1, 'HELM-005', 'InStock', 'New', '2024-03-05', '2025-02-15', 'MSA Safety', 'V-Gard', NULL, 'Casco rosso - IN SCADENZA'),
(1, 'HELM-006', 'InStock', 'New', '2024-11-20', '2029-11-20', 'MSA Safety', 'V-Gard', NULL, 'Nuovo arrivo');

-- Scarpe Antinfortunistiche
INSERT INTO PPEItems (PPETypeId, SerialNumber, Status, Condition, PurchaseDate, ExpiryDate, Manufacturer, Model, Size, Notes)
VALUES
(2, 'SHOE-001', 'InStock', 'New', '2024-06-01', '2026-06-01', 'Diadora', 'Glove Tech Pro', '42', NULL),
(2, 'SHOE-002', 'InStock', 'New', '2024-06-01', '2026-06-01', 'Diadora', 'Glove Tech Pro', '43', NULL),
(2, 'SHOE-003', 'InStock', 'New', '2024-06-01', '2026-06-01', 'Diadora', 'Glove Tech Pro', '44', NULL),
(2, 'SHOE-004', 'InStock', 'New', '2024-07-15', '2026-07-15', 'U-Power', 'Red Lion', '41', NULL),
(2, 'SHOE-005', 'InStock', 'New', '2024-07-15', '2026-07-15', 'U-Power', 'Red Lion', '42', NULL),
(2, 'SHOE-006', 'InStock', 'New', '2024-07-15', '2026-07-15', 'U-Power', 'Red Lion', '43', NULL),
(2, 'SHOE-007', 'InStock', 'New', '2024-08-20', '2025-02-20', 'U-Power', 'Red Lion', '42', 'IN SCADENZA'),
(2, 'SHOE-008', 'InStock', 'New', '2024-10-10', '2026-10-10', 'Diadora', 'Glove Tech Pro', '40', NULL);

-- Guanti da Lavoro
INSERT INTO PPEItems (PPETypeId, SerialNumber, Status, Condition, PurchaseDate, ExpiryDate, Manufacturer, Model, Size, Notes)
VALUES
(3, 'GLOVE-001', 'InStock', 'New', '2024-09-01', '2026-09-01', 'Ansell', 'HyFlex 11-801', 'M', 'Confezione 12 paia'),
(3, 'GLOVE-002', 'InStock', 'New', '2024-09-01', '2026-09-01', 'Ansell', 'HyFlex 11-801', 'L', 'Confezione 12 paia'),
(3, 'GLOVE-003', 'InStock', 'New', '2024-09-15', '2026-09-15', 'Cofra', 'Mechanics', 'M', 'Confezione 12 paia'),
(3, 'GLOVE-004', 'InStock', 'New', '2024-09-15', '2026-09-15', 'Cofra', 'Mechanics', 'L', 'Confezione 12 paia'),
(3, 'GLOVE-005', 'InStock', 'New', '2024-10-01', '2026-10-01', 'Ansell', 'HyFlex 11-801', 'XL', 'Confezione 12 paia');

-- Occhiali Protettivi
INSERT INTO PPEItems (PPETypeId, SerialNumber, Status, Condition, PurchaseDate, ExpiryDate, Manufacturer, Model, Size, Notes)
VALUES
(4, 'GLASS-001', 'InStock', 'New', '2024-05-10', NULL, '3M', 'Virtua AP', NULL, 'Lenti trasparenti'),
(4, 'GLASS-002', 'InStock', 'New', '2024-05-10', NULL, '3M', 'Virtua AP', NULL, 'Lenti trasparenti'),
(4, 'GLASS-003', 'InStock', 'New', '2024-06-20', NULL, '3M', 'Virtua AP', NULL, 'Lenti scure'),
(4, 'GLASS-004', 'InStock', 'New', '2024-07-10', NULL, 'Uvex', 'Sportstyle', NULL, 'Con cordino'),
(4, 'GLASS-005', 'InStock', 'New', '2024-08-15', NULL, 'Uvex', 'Sportstyle', NULL, 'Con cordino');

-- Gilet Alta Visibilità
INSERT INTO PPEItems (PPETypeId, SerialNumber, Status, Condition, PurchaseDate, ExpiryDate, Manufacturer, Model, Size, Notes)
VALUES
(5, 'VEST-001', 'InStock', 'New', '2024-04-01', '2027-04-01', 'Portwest', 'C470', 'L', 'Giallo fluo'),
(5, 'VEST-002', 'InStock', 'New', '2024-04-01', '2027-04-01', 'Portwest', 'C470', 'XL', 'Giallo fluo'),
(5, 'VEST-003', 'InStock', 'New', '2024-05-15', '2027-05-15', 'Portwest', 'C470', 'M', 'Arancione'),
(5, 'VEST-004', 'InStock', 'New', '2024-06-10', '2027-06-10', 'U-Power', 'Vision', 'L', 'Giallo fluo'),
(5, 'VEST-005', 'InStock', 'New', '2024-07-20', '2027-07-20', 'U-Power', 'Vision', 'XL', 'Arancione');

-- =====================================================
-- 4. TAGLIE UTENTI (alcuni utenti hanno già compilato)
-- =====================================================

-- Assume che abbiamo almeno 5 utenti nel sistema
-- User 1 (Admin) - Ha compilato tutte le taglie
INSERT INTO UserSizes (UserId, PPETypeId, Size, RecordedAt, Notes) VALUES
(1, 1, 'Unica', NOW(), NULL),
(1, 2, '42', NOW(), NULL),
(1, 3, 'L', NOW(), NULL),
(1, 4, 'Unica', NOW(), NULL),
(1, 5, 'L', NOW(), NULL);

-- User 2 (Manager) - Ha compilato solo parzialmente
INSERT INTO UserSizes (UserId, PPETypeId, Size, RecordedAt, Notes) VALUES
(2, 2, '44', NOW(), NULL),
(2, 3, 'XL', NOW(), NULL),
(2, 5, 'XL', NOW(), NULL);

-- Marca utenti come completato form taglie
UPDATE Users SET HasCompletedSizeForm = 1, SizeFormCompletedAt = NOW() WHERE Id IN (1);

-- =====================================================
-- 5. RICHIESTE DPI (vari stati)
-- =====================================================

-- Richiesta Pending (in attesa di approvazione)
INSERT INTO PPERequests (UserId, PPETypeId, Size, Reason, Status, TicketNumber, RequestDate, Notes)
VALUES
(2, 1, NULL, 'Primo utilizzo - nuovo assunto', 'Pending', 'PPE-20250130-00001', DATE_SUB(NOW(), INTERVAL 2 DAY), 'Urgente per inizio lavori'),
(3, 2, '41', 'Sostituzione - Usurato', 'Pending', 'PPE-20250130-00002', DATE_SUB(NOW(), INTERVAL 1 DAY), 'Scarpe vecchie consumate'),
(4, 3, 'M', 'Sostituzione - Danneggiato', 'Pending', 'PPE-20250130-00003', NOW(), 'Guanti strappati durante lavoro');

-- Richiesta Approved (approvata ma non ancora evasa)
INSERT INTO PPERequests (UserId, PPETypeId, Size, Reason, Status, TicketNumber, RequestDate, ApprovedDate, ApprovedByUserId, Notes)
VALUES
(5, 5, 'L', 'Primo utilizzo', 'Approved', 'PPE-20250128-00001', DATE_SUB(NOW(), INTERVAL 5 DAY), DATE_SUB(NOW(), INTERVAL 4 DAY), 1, 'Approvato - in attesa articolo'),
(3, 4, NULL, 'Sostituzione - Smarrito', 'Approved', 'PPE-20250129-00001', DATE_SUB(NOW(), INTERVAL 3 DAY), DATE_SUB(NOW(), INTERVAL 2 DAY), 1, NULL);

-- Richiesta Rejected (rifiutata)
INSERT INTO PPERequests (UserId, PPETypeId, Size, Reason, Status, TicketNumber, RequestDate, ApprovedDate, ApprovedByUserId, RejectionReason, Notes)
VALUES
(4, 8, 'XL', 'Richiesta imbracatura', 'Rejected', 'PPE-20250125-00001', DATE_SUB(NOW(), INTERVAL 10 DAY), DATE_SUB(NOW(), INTERVAL 9 DAY), 1, 'Non necessaria per la tua mansione. Richiedere autorizzazione RSPP prima.', NULL);

-- Richiesta Fulfilled (evasa - articolo assegnato)
-- Nota: queste verranno collegate ad assegnazioni dopo

-- =====================================================
-- 6. ASSEGNAZIONI DPI
-- =====================================================

-- Assegnazioni Active (DPI attualmente in uso)
INSERT INTO PPEAssignments (PPEItemId, UserId, AssignedById, AssignedDate, ExpectedReturnDate, Status, ConditionAtIssue, IsAcknowledged, AcknowledgedAt, Notes)
VALUES
-- User 1 (Admin) ha ricevuto DPI
(1, 1, 1, DATE_SUB(NOW(), INTERVAL 60 DAY), NULL, 'Active', 'New', 1, DATE_SUB(NOW(), INTERVAL 60 DAY), 'Consegnato e confermato'),
(4, 1, 1, DATE_SUB(NOW(), INTERVAL 50 DAY), NULL, 'Active', 'New', 1, DATE_SUB(NOW(), INTERVAL 50 DAY), NULL),
(1, 1, 1, DATE_SUB(NOW(), INTERVAL 45 DAY), NULL, 'Active', 'New', 1, DATE_SUB(NOW(), INTERVAL 45 DAY), NULL),

-- User 2 (Manager) - alcuni DPI non ancora confermati
(2, 2, 1, DATE_SUB(NOW(), INTERVAL 30 DAY), NULL, 'Active', 'New', 0, NULL, 'In attesa di conferma ricezione'),
(5, 2, 1, DATE_SUB(NOW(), INTERVAL 25 DAY), NULL, 'Active', 'New', 1, DATE_SUB(NOW(), INTERVAL 24 DAY), NULL),

-- User 3 - DPI in scadenza
(5, 3, 1, DATE_SUB(NOW(), INTERVAL 15 MONTH), NULL, 'Active', 'New', 1, DATE_SUB(NOW(), INTERVAL 15 MONTH), 'ITEM IN SCADENZA'),
(7, 3, 1, DATE_SUB(NOW(), INTERVAL 14 MONTH), NULL, 'Active', 'Good', 1, DATE_SUB(NOW(), INTERVAL 14 MONTH), 'ITEM IN SCADENZA');

-- Assegnazione Returned (restituito)
INSERT INTO PPEAssignments (PPEItemId, UserId, AssignedById, AssignedDate, ReturnedDate, Status, ConditionAtIssue, ConditionAtReturn, IsAcknowledged, AcknowledgedAt, Notes)
VALUES
(3, 4, 1, DATE_SUB(NOW(), INTERVAL 90 DAY), DATE_SUB(NOW(), INTERVAL 10 DAY), 'Returned', 'New', 'Fair', 1, DATE_SUB(NOW(), INTERVAL 90 DAY), 'Restituito per usura normale');

-- Aggiorna stato items assegnati
UPDATE PPEItems SET Status = 'Assigned' WHERE Id IN (1, 2, 4, 5, 7);
UPDATE PPEItems SET Status = 'InStock' WHERE Id = 3; -- restituito

-- Aggiorna QuantityAssigned in inventory
UPDATE PPEInventories SET QuantityAssigned = 2 WHERE PPETypeId = 1 AND Size IS NULL;
UPDATE PPEInventories SET QuantityAssigned = 1 WHERE PPETypeId = 2 AND Size = '42';
UPDATE PPEInventories SET QuantityAssigned = 1 WHERE PPETypeId = 2 AND Size = '41';
UPDATE PPEInventories SET QuantityAssigned = 1 WHERE PPETypeId = 3 AND Size = 'M';
UPDATE PPEInventories SET QuantityAssigned = 1 WHERE PPETypeId = 5 AND Size = 'L';

-- =====================================================
-- 7. NOTIFICHE
-- =====================================================

-- Notifiche per Manager/Admin (UserId = NULL = broadcast)
INSERT INTO PPENotifications (Type, UserId, Message, IsRead, CreatedAt, Priority, PPERequestId)
VALUES
('RequestPending', NULL, 'Nuova richiesta DPI in attesa di approvazione - Ticket PPE-20250130-00001', 0, DATE_SUB(NOW(), INTERVAL 2 DAY), 'Normal', 1),
('RequestPending', NULL, 'Nuova richiesta DPI in attesa di approvazione - Ticket PPE-20250130-00002', 0, DATE_SUB(NOW(), INTERVAL 1 DAY), 'Normal', 2),
('RequestPending', NULL, 'Nuova richiesta DPI in attesa di approvazione - Ticket PPE-20250130-00003', 0, NOW(), 'Normal', 3),
('SizeFormCompleted', NULL, 'Admin User ha completato il modulo taglie DPI', 1, DATE_SUB(NOW(), INTERVAL 60 DAY), 'Normal', NULL),
('LowStock', NULL, 'Scorte basse per Guanti da Lavoro (XXL) - Disponibili: 8/50', 0, DATE_SUB(NOW(), INTERVAL 1 DAY), 'High', NULL),
('LowStock', NULL, 'Scorte basse per Scarpe Antinfortunistiche (46) - Disponibili: 7/20', 0, DATE_SUB(NOW(), INTERVAL 2 DAY), 'High', NULL);

-- Notifiche per User 2
INSERT INTO PPENotifications (Type, UserId, Message, IsRead, CreatedAt, Priority, PPEAssignmentId)
VALUES
(2, 'RequestApproved', 'La tua richiesta (Ticket #PPE-20250125-00002) è stata approvata', 1, DATE_SUB(NOW(), INTERVAL 8 DAY), 'Normal', NULL),
(2, 'ExpiryWarning', 'Ricorda di confermare la ricezione del DPI Casco di Sicurezza assegnato il ' + DATE_FORMAT(DATE_SUB(NOW(), INTERVAL 30 DAY), '%d/%m/%Y'), 0, DATE_SUB(NOW(), INTERVAL 5 DAY), 'Normal', 6);

-- Notifiche per User 3 - Scadenza imminente
INSERT INTO PPENotifications (Type, UserId, Message, IsRead, CreatedAt, Priority, PPEItemId, PPEAssignmentId)
VALUES
('ExpiryWarning', 3, 'Il tuo DPI Casco di Sicurezza (codice: HELM-005) scadrà tra 14 giorni (il 15/02/2025). Si prega di richiedere un nuovo DPI.', 0, DATE_SUB(NOW(), INTERVAL 1 DAY), 'High', 5, 7),
('ExpiryWarning', 3, 'Il tuo DPI Scarpe Antinfortunistiche (codice: SHOE-007) scadrà tra 20 giorni (il 20/02/2025). Si prega di richiedere un nuovo DPI.', 0, DATE_SUB(NOW(), INTERVAL 1 DAY), 'Normal', 7, 8);

-- Notifiche per User 4
INSERT INTO PPENotifications (Type, UserId, Message, IsRead, CreatedAt, Priority, PPERequestId)
VALUES
('RequestRejected', 4, 'La tua richiesta (Ticket #PPE-20250125-00001) è stata rifiutata. Motivo: Non necessaria per la tua mansione. Richiedere autorizzazione RSPP prima.', 0, DATE_SUB(NOW(), INTERVAL 9 DAY), 'Normal', 6);

-- Notifiche per User 5
INSERT INTO PPENotifications (Type, UserId, Message, IsRead, CreatedAt, Priority, PPERequestId)
VALUES
('RequestApproved', 5, 'La tua richiesta (Ticket #PPE-20250128-00001) è stata approvata', 0, DATE_SUB(NOW(), INTERVAL 4 DAY), 'Normal', 4);

-- =====================================================
-- RIEPILOGO DATI DEMO CREATI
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
SELECT 'Assegnazioni', COUNT(*) FROM PPEAssignments
UNION ALL
SELECT 'Notifiche', COUNT(*) FROM PPENotifications;

-- Verifica scorte basse (per dashboard)
SELECT
    pt.Name as 'Tipo DPI',
    pi.Size as 'Taglia',
    pi.QuantityInStock as 'In Stock',
    pi.QuantityAssigned as 'Assegnate',
    (pi.QuantityInStock - pi.QuantityAssigned) as 'Disponibili',
    pt.MinimumStockLevel as 'Soglia Minima',
    pt.ReorderPoint as 'Punto Riordino',
    CASE
        WHEN (pi.QuantityInStock - pi.QuantityAssigned) <= pt.MinimumStockLevel THEN '🔴 CRITICO'
        WHEN (pi.QuantityInStock - pi.QuantityAssigned) <= pt.ReorderPoint THEN '🟡 ATTENZIONE'
        ELSE '🟢 OK'
    END as 'Stato'
FROM PPEInventories pi
JOIN PPETypes pt ON pi.PPETypeId = pt.Id
WHERE (pi.QuantityInStock - pi.QuantityAssigned) <= pt.ReorderPoint
ORDER BY (pi.QuantityInStock - pi.QuantityAssigned) ASC;
