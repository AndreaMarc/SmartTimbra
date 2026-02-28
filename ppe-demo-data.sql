-- PPE Demo Data for SmartTimbra
-- Generated data for testing PPE inventory management system

-- Insert PPE Types
INSERT INTO PPETypes (Name, Category, Description, AverageLifespanMonths, IsMandatory, CertificationStandard, CreatedAt, UpdatedAt)
VALUES
('Casco di sicurezza', 'Protezione Testa', 'Casco protettivo per cantiere EN 397', 36, 1, 'EN 397', NOW(), NOW()),
('Occhiali protettivi', 'Protezione Occhi', 'Occhiali di protezione antigraffio', 12, 1, 'EN 166', NOW(), NOW()),
('Guanti da lavoro', 'Protezione Mani', 'Guanti anticollisione e antitaglio', 6, 1, 'EN 388', NOW(), NOW()),
('Scarpe antinfortunistiche', 'Protezione Piedi', 'Scarpe S3 con puntale in acciaio', 12, 1, 'EN ISO 20345', NOW(), NOW()),
('Gilet alta visibilità', 'Visibilità', 'Gilet rifrangente classe 2', 24, 1, 'EN ISO 20471', NOW(), NOW()),
('Mascherina FFP2', 'Protezione Vie Respiratorie', 'Mascherina filtrante FFP2', 1, 0, 'EN 149', NOW(), NOW()),
('Tappi auricolari', 'Protezione Udito', 'Tappi monouso con cordino', 1, 0, 'EN 352-2', NOW(), NOW()),
('Cintura di sicurezza', 'Anticaduta', 'Imbracatura completa per lavori in quota', 60, 0, 'EN 361', NOW(), NOW());

-- Get PPEType IDs (we'll use variables for readability)
SET @casco_id = (SELECT Id FROM PPETypes WHERE Name = 'Casco di sicurezza' LIMIT 1);
SET @occhiali_id = (SELECT Id FROM PPETypes WHERE Name = 'Occhiali protettivi' LIMIT 1);
SET @guanti_id = (SELECT Id FROM PPETypes WHERE Name = 'Guanti da lavoro' LIMIT 1);
SET @scarpe_id = (SELECT Id FROM PPETypes WHERE Name = 'Scarpe antinfortunistiche' LIMIT 1);
SET @gilet_id = (SELECT Id FROM PPETypes WHERE Name = 'Gilet alta visibilità' LIMIT 1);
SET @mascherina_id = (SELECT Id FROM PPETypes WHERE Name = 'Mascherina FFP2' LIMIT 1);
SET @tappi_id = (SELECT Id FROM PPETypes WHERE Name = 'Tappi auricolari' LIMIT 1);
SET @cintura_id = (SELECT Id FROM PPETypes WHERE Name = 'Cintura di sicurezza' LIMIT 1);

-- Insert PPE Inventory records
INSERT INTO PPEInventory (PPETypeId, Size, QuantityInStock, QuantityOnOrder, QuantityAssigned, MinimumStockLevel, LastStockCheck, CreatedAt, UpdatedAt)
VALUES
-- Caschi
(@casco_id, 'Unica', 45, 20, 35, 30, NOW(), NOW(), NOW()),

-- Occhiali
(@occhiali_id, 'Unica', 120, 50, 80, 50, NOW(), NOW(), NOW()),

-- Guanti
(@guanti_id, 'S', 30, 0, 15, 20, NOW(), NOW(), NOW()),
(@guanti_id, 'M', 50, 30, 40, 30, NOW(), NOW(), NOW()),
(@guanti_id, 'L', 45, 20, 35, 30, NOW(), NOW(), NOW()),
(@guanti_id, 'XL', 25, 10, 20, 20, NOW(), NOW(), NOW()),

-- Scarpe
(@scarpe_id, '38', 8, 5, 4, 5, NOW(), NOW(), NOW()),
(@scarpe_id, '39', 12, 0, 8, 8, NOW(), NOW(), NOW()),
(@scarpe_id, '40', 15, 0, 10, 10, NOW(), NOW(), NOW()),
(@scarpe_id, '41', 18, 10, 12, 12, NOW(), NOW(), NOW()),
(@scarpe_id, '42', 20, 0, 15, 15, NOW(), NOW(), NOW()),
(@scarpe_id, '43', 18, 5, 12, 12, NOW(), NOW(), NOW()),
(@scarpe_id, '44', 15, 0, 10, 10, NOW(), NOW(), NOW()),
(@scarpe_id, '45', 10, 8, 6, 8, NOW(), NOW(), NOW()),
(@scarpe_id, '46', 8, 5, 5, 5, NOW(), NOW(), NOW()),

-- Gilet
(@gilet_id, 'S', 15, 0, 10, 10, NOW(), NOW(), NOW()),
(@gilet_id, 'M', 25, 15, 20, 15, NOW(), NOW(), NOW()),
(@gilet_id, 'L', 22, 10, 18, 15, NOW(), NOW(), NOW()),
(@gilet_id, 'XL', 18, 5, 12, 10, NOW(), NOW(), NOW()),

-- Mascherine
(@mascherina_id, 'Unica', 500, 1000, 150, 300, NOW(), NOW(), NOW()),

-- Tappi
(@tappi_id, 'Unica', 300, 500, 80, 200, NOW(), NOW(), NOW()),

-- Cinture
(@cintura_id, 'S', 5, 3, 3, 5, NOW(), NOW(), NOW()),
(@cintura_id, 'M', 8, 5, 5, 8, NOW(), NOW(), NOW()),
(@cintura_id, 'L', 7, 5, 4, 8, NOW(), NOW(), NOW()),
(@cintura_id, 'XL', 5, 3, 3, 5, NOW(), NOW(), NOW());

-- Insert some PPE Items (individual tracked items)
INSERT INTO PPEItems (PPETypeId, SerialNumber, Size, PurchaseDate, ExpiryDate, Status, Condition, AssignedToUserId, Location, Notes, CreatedAt, UpdatedAt)
VALUES
-- Caschi with serial numbers
(@casco_id, 'CSC-2024-001', 'Unica', '2024-01-15', '2027-01-15', 'Assigned', 'Good', 1, 'Magazzino A', NULL, NOW(), NOW()),
(@casco_id, 'CSC-2024-002', 'Unica', '2024-01-15', '2027-01-15', 'Available', 'Good', NULL, 'Magazzino A', NULL, NOW(), NOW()),
(@casco_id, 'CSC-2024-003', 'Unica', '2024-02-10', '2027-02-10', 'Assigned', 'Excellent', 2, 'Magazzino A', NULL, NOW(), NOW()),
(@casco_id, 'CSC-2023-045', 'Unica', '2023-06-20', '2026-06-20', 'Available', 'Fair', NULL, 'Magazzino B', 'Da ispezionare', NOW(), NOW()),

-- Cinture anticaduta (tracked individually)
(@cintura_id, 'CNT-2024-001', 'M', '2024-01-10', '2029-01-10', 'Assigned', 'Excellent', 3, 'Cantiere 1', NULL, NOW(), NOW()),
(@cintura_id, 'CNT-2024-002', 'L', '2024-01-10', '2029-01-10', 'Available', 'Good', NULL, 'Magazzino A', NULL, NOW(), NOW()),
(@cintura_id, 'CNT-2023-012', 'M', '2023-08-15', '2028-08-15', 'Maintenance', 'Fair', NULL, 'Officina', 'In revisione annuale', NOW(), NOW()),
(@cintura_id, 'CNT-2022-005', 'L', '2022-12-01', '2027-12-01', 'Available', 'Good', NULL, 'Magazzino A', NULL, NOW(), NOW());

-- Insert some PPE Assignments (assignment history)
INSERT INTO PPEAssignments (UserId, PPEItemId, AssignedDate, ReturnedDate, Notes, CreatedAt, UpdatedAt)
VALUES
(1, (SELECT Id FROM PPEItems WHERE SerialNumber = 'CSC-2024-001' LIMIT 1), '2024-01-20', NULL, 'Assegnato per lavori in cantiere', NOW(), NOW()),
(2, (SELECT Id FROM PPEItems WHERE SerialNumber = 'CSC-2024-003' LIMIT 1), '2024-02-15', NULL, 'Assegnato per lavori in quota', NOW(), NOW()),
(3, (SELECT Id FROM PPEItems WHERE SerialNumber = 'CNT-2024-001' LIMIT 1), '2024-01-25', NULL, 'Assegnato per lavori su ponteggi', NOW(), NOW()),
(1, (SELECT Id FROM PPEItems WHERE SerialNumber = 'CSC-2023-045' LIMIT 1), '2023-07-01', '2024-01-10', 'Restituito per usura', NOW(), NOW());

-- Insert some pending PPE Requests
INSERT INTO PPERequests (UserId, PPETypeId, Size, Quantity, Reason, Status, RequestedDate, Notes, CreatedAt, UpdatedAt)
VALUES
(4, @guanti_id, 'L', 2, 'Replacement', 'Pending', NOW(), 'Guanti usurati da sostituire', NOW(), NOW()),
(5, @scarpe_id, '42', 1, 'New', 'Pending', NOW(), 'Nuovo assunto necessita DPI', NOW(), NOW()),
(6, @mascherina_id, 'Unica', 20, 'Replacement', 'Approved', DATE_SUB(NOW(), INTERVAL 2 DAY), 'Approvato in attesa di consegna', NOW(), NOW()),
(2, @cintura_id, 'M', 1, 'New', 'Pending', NOW(), 'Necessaria per nuovo progetto in quota', NOW(), NOW());

-- Insert some employee sizes
INSERT INTO PPESizes (UserId, Height, Weight, ShoeSize, PantSize, ShirtSize, GloveSize, HelmetSize, Notes, SubmittedAt, CreatedAt, UpdatedAt)
VALUES
(1, 175, 75, '42', 'M', 'M', 'L', 'Unica', NULL, NOW(), NOW(), NOW()),
(2, 182, 85, '44', 'L', 'L', 'XL', 'Unica', NULL, NOW(), NOW(), NOW()),
(3, 168, 65, '40', 'S', 'M', 'M', 'Unica', NULL, NOW(), NOW(), NOW()),
(4, 178, 80, '43', 'M', 'L', 'L', 'Unica', NULL, NOW(), NOW(), NOW()),
(5, 185, 90, '45', 'L', 'XL', 'XL', 'Unica', NULL, NOW(), NOW(), NOW());

-- Insert some notifications
INSERT INTO PPENotifications (UserId, Title, Message, Type, IsRead, CreatedAt, UpdatedAt)
VALUES
(4, 'Richiesta DPI Ricevuta', 'La tua richiesta per Guanti da lavoro (L) x2 è stata ricevuta ed è in attesa di approvazione', 'Info', 0, NOW(), NOW()),
(5, 'Richiesta DPI Ricevuta', 'La tua richiesta per Scarpe antinfortunistiche (42) x1 è stata ricevuta ed è in attesa di approvazione', 'Info', 0, NOW(), NOW()),
(6, 'Richiesta Approvata', 'La tua richiesta per Mascherina FFP2 x20 è stata approvata', 'Success', 0, DATE_SUB(NOW(), INTERVAL 2 DAY), NOW()),
(1, 'Scorte in Esaurimento', 'Guanti da lavoro taglia M: stock attuale 50, soglia minima 30. Considerare nuovo ordine', 'Warning', 1, DATE_SUB(NOW(), INTERVAL 5 DAY), NOW()),
(1, 'Scorte Critiche', 'Scarpe antinfortunistiche taglia 38: stock attuale 8, soglia minima 5. URGENTE', 'Warning', 0, NOW(), NOW());
