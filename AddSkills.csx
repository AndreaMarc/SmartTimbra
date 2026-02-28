#!/usr/bin/env dotnet-script
#r "nuget: MySqlConnector, 2.3.5"

using MySqlConnector;
using System;
using System.Threading.Tasks;

var connectionString = "Server=192.168.200.187;Port=3306;Database=BadgeSystemDB;User=sviluppo;Password=pic16f84-X;AllowPublicKeyRetrieval=True;SslMode=None;";

Console.WriteLine("Inserimento Skills...\n");

try
{
    await using var connection = new MySqlConnection(connectionString);
    await connection.OpenAsync();

    var skillsQuery = @"
INSERT INTO Skills (Name, Description, Category, Color, Icon, RequiresCertification, IsVerifiable, IsActive, CreatedAt, UpdatedAt)
VALUES
('Saldatura TIG/MIG', 'Competenza saldatura arco, TIG e MIG-MAG', 'Technical', '#FF6B35', '🔥', 1, 1, 1, NOW(), NOW()),
('Programmazione PLC', 'Programmazione controllori logici Siemens/Allen Bradley', 'Technical', '#3B82F6', '⚙️', 0, 1, 1, NOW(), NOW()),
('Manutenzione Meccanica', 'Manutenzione ordinaria e straordinaria impianti', 'Technical', '#F59E0B', '🔧', 0, 1, 1, NOW(), NOW()),
('Lettura Disegno Tecnico', 'Interpretazione disegni meccanici ed elettrici', 'Technical', '#8B5CF6', '📐', 0, 1, 1, NOW(), NOW()),
('Conduzione Muletto', 'Guida carrelli elevatori e transpallet', 'Technical', '#E63946', '🚜', 1, 1, 1, NOW(), NOW()),
('Impianti Elettrici', 'Installazione e manutenzione impianti elettrici civili/industriali', 'Technical', '#3B82F6', '⚡', 1, 1, 1, NOW(), NOW()),
('Excel Avanzato', 'Formule complesse, pivot, macro VBA', 'IT', '#4CAF50', '📊', 0, 1, 1, NOW(), NOW()),
('SAP ERP', 'Utilizzo moduli SAP (MM, PP, SD, FI)', 'IT', '#667EEA', '💼', 0, 0, 1, NOW(), NOW()),
('AutoCAD 2D/3D', 'Disegno CAD 2D e modellazione 3D', 'IT', '#F59E0B', '🖊️', 0, 1, 1, NOW(), NOW()),
('Power BI', 'Business Intelligence e data visualization', 'IT', '#F59E0B', '📈', 0, 1, 1, NOW(), NOW()),
('Inglese Tecnico', 'Inglese tecnico scritto e parlato livello B2+', 'Language', '#3B82F6', '🌍', 0, 1, 1, NOW(), NOW()),
('Tedesco Base', 'Tedesco base per comunicazione clienti/fornitori', 'Language', '#E63946', '🇩🇪', 0, 1, 1, NOW(), NOW()),
('Gestione del Tempo', 'Prioritizzazione e organizzazione attività', 'Soft Skills', '#F59E0B', '⏰', 0, 0, 1, NOW(), NOW()),
('Audit ISO 9001', 'Conduzione audit sistemi qualità', 'Quality', '#4CAF50', '✓', 1, 1, 1, NOW(), NOW()),
('Controllo Qualità', 'Tecniche controllo qualità e SPC', 'Quality', '#3B82F6', '🔍', 0, 1, 1, NOW(), NOW()),
('Primo Soccorso', 'Gestione emergenze sanitarie aziendali', 'Safety', '#E63946', '🚑', 1, 1, 1, NOW(), NOW());";

    await using var cmd = new MySqlCommand(skillsQuery, connection);
    var affected = await cmd.ExecuteNonQueryAsync();
    Console.WriteLine($"✓ Inserite {affected} Skills!\n");

    // Verifica finale
    await using var cmdCount = new MySqlCommand("SELECT COUNT(*) FROM Skills", connection);
    var total = await cmdCount.ExecuteScalarAsync();
    Console.WriteLine($"Totale Skills nel database: {total}\n");

    return 0;
}
catch (Exception ex)
{
    Console.WriteLine($"✗ ERRORE: {ex.Message}");
    return 1;
}
