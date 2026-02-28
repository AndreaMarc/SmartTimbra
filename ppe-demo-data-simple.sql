-- PPE Demo Data for SmartTimbra - Simplified version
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

-- Insert PPE Inventory records (using hardcoded IDs from 1-8)
INSERT INTO PPEInventory (PPETypeId, Size, QuantityInStock, QuantityOnOrder, QuantityAssigned, MinimumStockLevel, LastStockCheck, CreatedAt, UpdatedAt)
VALUES
-- Caschi (ID=1)
(1, 'Unica', 45, 20, 35, 30, NOW(), NOW(), NOW()),

-- Occhiali (ID=2)
(2, 'Unica', 120, 50, 80, 50, NOW(), NOW(), NOW()),

-- Guanti (ID=3)
(3, 'S', 30, 0, 15, 20, NOW(), NOW(), NOW()),
(3, 'M', 50, 30, 40, 30, NOW(), NOW(), NOW()),
(3, 'L', 45, 20, 35, 30, NOW(), NOW(), NOW()),
(3, 'XL', 25, 10, 20, 20, NOW(), NOW(), NOW()),

-- Scarpe (ID=4)
(4, '38', 8, 5, 4, 5, NOW(), NOW(), NOW()),
(4, '39', 12, 0, 8, 8, NOW(), NOW(), NOW()),
(4, '40', 15, 0, 10, 10, NOW(), NOW(), NOW()),
(4, '41', 18, 10, 12, 12, NOW(), NOW(), NOW()),
(4, '42', 20, 0, 15, 15, NOW(), NOW(), NOW()),
(4, '43', 18, 5, 12, 12, NOW(), NOW(), NOW()),
(4, '44', 15, 0, 10, 10, NOW(), NOW(), NOW()),
(4, '45', 10, 8, 6, 8, NOW(), NOW(), NOW()),
(4, '46', 8, 5, 5, 5, NOW(), NOW(), NOW()),

-- Gilet (ID=5)
(5, 'S', 15, 0, 10, 10, NOW(), NOW(), NOW()),
(5, 'M', 25, 15, 20, 15, NOW(), NOW(), NOW()),
(5, 'L', 22, 10, 18, 15, NOW(), NOW(), NOW()),
(5, 'XL', 18, 5, 12, 10, NOW(), NOW(), NOW()),

-- Mascherine (ID=6)
(6, 'Unica', 500, 1000, 150, 300, NOW(), NOW(), NOW()),

-- Tappi (ID=7)
(7, 'Unica', 300, 500, 80, 200, NOW(), NOW(), NOW()),

-- Cinture (ID=8)
(8, 'S', 5, 3, 3, 5, NOW(), NOW(), NOW()),
(8, 'M', 8, 5, 5, 8, NOW(), NOW(), NOW()),
(8, 'L', 7, 5, 4, 8, NOW(), NOW(), NOW()),
(8, 'XL', 5, 3, 3, 5, NOW(), NOW(), NOW());

-- Insert some PPE Items (individual tracked items)
INSERT INTO PPEItems (PPETypeId, SerialNumber, Size, PurchaseDate, ExpiryDate, Status, Condition, AssignedToUserId, Location, Notes, CreatedAt, UpdatedAt)
VALUES
-- Caschi with serial numbers
(1, 'CSC-2024-001', 'Unica', '2024-01-15', '2027-01-15', 'Assigned', 'Good', 1, 'Magazzino A', NULL, NOW(), NOW()),
(1, 'CSC-2024-002', 'Unica', '2024-01-15', '2027-01-15', 'Available', 'Good', NULL, 'Magazzino A', NULL, NOW(), NOW()),
(1, 'CSC-2024-003', 'Unica', '2024-02-10', '2027-02-10', 'Assigned', 'Excellent', 2, 'Magazzino A', NULL, NOW(), NOW()),
(1, 'CSC-2023-045', 'Unica', '2023-06-20', '2026-06-20', 'Available', 'Fair', NULL, 'Magazzino B', 'Da ispezionare', NOW(), NOW()),

-- Cinture anticaduta (tracked individually)
(8, 'CNT-2024-001', 'M', '2024-01-10', '2029-01-10', 'Assigned', 'Excellent', 3, 'Cantiere 1', NULL, NOW(), NOW()),
(8, 'CNT-2024-002', 'L', '2024-01-10', '2029-01-10', 'Available', 'Good', NULL, 'Magazzino A', NULL, NOW(), NOW()),
(8, 'CNT-2023-012', 'M', '2023-08-15', '2028-08-15', 'Maintenance', 'Fair', NULL, 'Officina', 'In revisione annuale', NOW(), NOW()),
(8, 'CNT-2022-005', 'L', '2022-12-01', '2027-12-01', 'Available', 'Good', NULL, 'Magazzino A', NULL, NOW(), NOW());

-- Insert some employee sizes
INSERT INTO PPESizes (UserId, Height, Weight, ShoeSize, PantSize, ShirtSize, GloveSize, HelmetSize, Notes, SubmittedAt, CreatedAt, UpdatedAt)
VALUES
(1, 175, 75, '42', 'M', 'M', 'L', 'Unica', NULL, NOW(), NOW(), NOW()),
(2, 182, 85, '44', 'L', 'L', 'XL', 'Unica', NULL, NOW(), NOW(), NOW()),
(3, 168, 65, '40', 'S', 'M', 'M', 'Unica', NULL, NOW(), NOW(), NOW()),
(4, 178, 80, '43', 'M', 'L', 'L', 'Unica', NULL, NOW(), NOW(), NOW()),
(5, 185, 90, '45', 'L', 'XL', 'XL', 'Unica', NULL, NOW(), NOW(), NOW());

-- Insert some PPE Requests
INSERT INTO PPERequests (UserId, PPETypeId, Size, Quantity, Reason, Status, RequestedDate, Notes, CreatedAt, UpdatedAt)
VALUES
(4, 3, 'L', 2, 'Replacement', 'Pending', NOW(), 'Guanti usurati da sostituire', NOW(), NOW()),
(5, 4, '42', 1, 'New', 'Pending', NOW(), 'Nuovo assunto necessita DPI', NOW(), NOW()),
(6, 6, 'Unica', 20, 'Replacement', 'Approved', DATE_SUB(NOW(), INTERVAL 2 DAY), 'Approvato in attesa di consegna', NOW(), NOW()),
(2, 8, 'M', 1, 'New', 'Pending', NOW(), 'Necessaria per nuovo progetto in quota', NOW(), NOW());

-- Insert some notifications
INSERT INTO PPENotifications (UserId, Title, Message, Type, IsRead, CreatedAt, UpdatedAt)
VALUES
(4, 'Richiesta DPI Ricevuta', 'La tua richiesta per Guanti da lavoro (L) x2 è stata ricevuta ed è in attesa di approvazione', 'Info', 0, NOW(), NOW()),
(5, 'Richiesta DPI Ricevuta', 'La tua richiesta per Scarpe antinfortunistiche (42) x1 è stata ricevuta ed è in attesa di approvazione', 'Info', 0, NOW(), NOW()),
(6, 'Richiesta Approvata', 'La tua richiesta per Mascherina FFP2 x20 è stata approvata', 'Success', 0, DATE_SUB(NOW(), INTERVAL 2 DAY), NOW()),
(1, 'Scorte in Esaurimento', 'Guanti da lavoro taglia M: stock attuale 50, soglia minima 30. Considerare nuovo ordine', 'Warning', 1, DATE_SUB(NOW(), INTERVAL 5 DAY), NOW()),
(1, 'Scorte Critiche', 'Scarpe antinfortunistiche taglia 38: stock attuale 8, soglia minima 5. URGENTE', 'Warning', 0, NOW(), NOW());
