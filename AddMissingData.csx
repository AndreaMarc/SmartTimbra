#!/usr/bin/env dotnet-script
#r "nuget: MySqlConnector, 2.3.5"

using MySqlConnector;
using System;
using System.Threading.Tasks;

var connectionString = "Server=192.168.200.187;Port=3306;Database=BadgeSystemDB;User=sviluppo;Password=pic16f84-X;AllowPublicKeyRetrieval=True;SslMode=None;";

Console.WriteLine("===========================================");
Console.WriteLine("Aggiunta Dati Mancanti");
Console.WriteLine("===========================================\n");

try
{
    await using var connection = new MySqlConnection(connectionString);
    await connection.OpenAsync();

    // COURSES AGGIUNTIVI (evito SAFE-001 che esiste già)
    Console.WriteLine("1. Aggiunta Courses mancanti...");
    var coursesQuery = @"
INSERT INTO Courses (Code, Name, Description, Category, Provider, DeliveryMethod, DurationHours, MaxParticipants, IsRecurring, RecurrenceMonths, CostPerParticipant, Currency, IsMandatory, TargetAudience, ProvidesCertification, CertificateValidityMonths, IsActive, CreatedAt, UpdatedAt, CreatedByUserId)
VALUES
('SAFE-002', 'Sicurezza Specifica Rischio Alto', 'Formazione specifica 12 ore per lavoratori settore manifatturiero', 'Safety', 'Organismo Paritetico', 'Blended', 12.0, 20, 1, 60, 200.00, 'EUR', 1, 'Operai produzione', 1, 60, 1, NOW(), NOW(), 1),
('SAFE-003', 'Corso Mulettista', 'Abilitazione conduzione carrelli elevatori con patentino', 'Safety', 'Centro Formazione', 'Classroom', 12.0, 12, 0, NULL, 350.00, 'EUR', 0, 'Operatori magazzino', 1, 60, 1, NOW(), NOW(), 1),
('SAFE-004', 'Primo Soccorso Aziendale', 'Corso per addetti primo soccorso - 12 ore', 'Safety', 'Croce Rossa', 'Classroom', 12.0, 15, 1, 36, 180.00, 'EUR', 0, 'Addetti emergenza', 1, 36, 1, NOW(), NOW(), 1),
('SAFE-005', 'Antincendio Rischio Medio', 'Formazione addetti antincendio - 8 ore', 'Safety', 'Vigili del Fuoco', 'Classroom', 8.0, 18, 1, 60, 150.00, 'EUR', 0, 'Addetti antincendio', 1, 60, 1, NOW(), NOW(), 1),
('TECH-001', 'Manutenzione Predittiva Industria 4.0', 'Tecniche manutenzione predittiva con IoT', 'Technical', 'Politecnico', 'Blended', 16.0, 15, 0, NULL, 600.00, 'EUR', 0, 'Manutentori', 0, NULL, 1, NOW(), NOW(), 1),
('TECH-002', 'Programmazione PLC Siemens S7', 'Corso programmazione PLC base e avanzato', 'Technical', 'Siemens Training', 'Classroom', 24.0, 12, 0, NULL, 800.00, 'EUR', 0, 'Elettricisti, automazione', 1, 36, 1, NOW(), NOW(), 1),
('TECH-003', 'Saldatura TIG e MIG-MAG', 'Tecniche saldatura TIG e MIG-MAG', 'Technical', 'Ist. Italiano Saldatura', 'On-the-job', 40.0, 8, 0, NULL, 1200.00, 'EUR', 0, 'Saldatori', 1, 36, 1, NOW(), NOW(), 1),
('TECH-004', 'Lettura Disegno Meccanico', 'Interpretazione disegni tecnici meccanici', 'Technical', 'Centro Formazione', 'Classroom', 16.0, 20, 0, NULL, 300.00, 'EUR', 0, 'Operatori produzione', 0, NULL, 1, NOW(), NOW(), 1),
('IT-001', 'Excel Avanzato per Analisi Dati', 'Formule, pivot, macro VBA', 'IT', 'Microsoft Partner', 'Online', 8.0, 30, 0, NULL, 150.00, 'EUR', 0, 'Impiegati amministrativi', 0, NULL, 1, NOW(), NOW(), 1),
('IT-002', 'Power BI - Business Intelligence', 'Creazione dashboard e report con Power BI', 'IT', 'Microsoft Partner', 'Online', 16.0, 25, 0, NULL, 400.00, 'EUR', 0, 'Controller, analisti', 1, 24, 1, NOW(), NOW(), 1),
('MGMT-001', 'Leadership e Gestione Team', 'Sviluppo competenze leadership', 'Management', 'Business School', 'Classroom', 16.0, 15, 0, NULL, 500.00, 'EUR', 0, 'Manager, capi reparto', 0, NULL, 1, NOW(), NOW(), 1),
('SOFT-001', 'Comunicazione Efficace e Problem Solving', 'Soft skills per migliorare collaborazione', 'Soft Skills', 'Consulente Esterno', 'Classroom', 8.0, 20, 0, NULL, 200.00, 'EUR', 0, 'Tutti i dipendenti', 0, NULL, 1, NOW(), NOW(), 1),
('QUAL-001', 'Sistema Gestione Qualità ISO 9001', 'Implementazione e audit ISO 9001', 'Quality', 'Ente Certificazione', 'Blended', 24.0, 12, 0, NULL, 700.00, 'EUR', 0, 'Responsabili qualità', 1, 36, 1, NOW(), NOW(), 1),
('QUAL-002', 'Controllo Statistico Processo (SPC)', 'Tecniche controllo statistico qualità', 'Quality', 'Consulente Qualità', 'Classroom', 12.0, 15, 0, NULL, 350.00, 'EUR', 0, 'Operatori CQ', 0, NULL, 1, NOW(), NOW(), 1);";

    await using (var cmd = new MySqlCommand(coursesQuery, connection))
    {
        var affected = await cmd.ExecuteNonQueryAsync();
        Console.WriteLine($"   ✓ Inseriti {affected} nuovi Courses\n");
    }

    // SKILLS AGGIUNTIVE
    Console.WriteLine("2. Aggiunta Skills mancanti...");
    var skillsQuery = @"
INSERT INTO Skills (Name, Description, Category, ColorCode, Icon, RequiresCertification, IsVerifiable, CreatedAt, UpdatedAt)
VALUES
('Saldatura TIG/MIG', 'Competenza saldatura arco, TIG e MIG-MAG', 'Technical', '#FF6B35', '🔥', 1, 1, NOW(), NOW()),
('Programmazione PLC', 'Programmazione controllori logici Siemens/Allen Bradley', 'Technical', '#3B82F6', '⚙️', 0, 1, NOW(), NOW()),
('Manutenzione Meccanica', 'Manutenzione ordinaria e straordinaria impianti', 'Technical', '#F59E0B', '🔧', 0, 1, NOW(), NOW()),
('Lettura Disegno Tecnico', 'Interpretazione disegni meccanici ed elettrici', 'Technical', '#8B5CF6', '📐', 0, 1, NOW(), NOW()),
('Conduzione Muletto', 'Guida carrelli elevatori e transpallet', 'Technical', '#E63946', '🚜', 1, 1, NOW(), NOW()),
('Impianti Elettrici', 'Installazione e manutenzione impianti elettrici civili/industriali', 'Technical', '#3B82F6', '⚡', 1, 1, NOW(), NOW()),
('Excel Avanzato', 'Formule complesse, pivot, macro VBA', 'IT', '#4CAF50', '📊', 0, 1, NOW(), NOW()),
('SAP ERP', 'Utilizzo moduli SAP (MM, PP, SD, FI)', 'IT', '#667EEA', '💼', 0, 0, NOW(), NOW()),
('AutoCAD 2D/3D', 'Disegno CAD 2D e modellazione 3D', 'IT', '#F59E0B', '🖊️', 0, 1, NOW(), NOW()),
('Power BI', 'Business Intelligence e data visualization', 'IT', '#F59E0B', '📈', 0, 1, NOW(), NOW()),
('Inglese Tecnico', 'Inglese tecnico scritto e parlato livello B2+', 'Language', '#3B82F6', '🌍', 0, 1, NOW(), NOW()),
('Tedesco Base', 'Tedesco base per comunicazione clienti/fornitori', 'Language', '#E63946', '🇩🇪', 0, 1, NOW(), NOW()),
('Gestione del Tempo', 'Prioritizzazione e organizzazione attività', 'Soft Skills', '#F59E0B', '⏰', 0, 0, NOW(), NOW()),
('Audit ISO 9001', 'Conduzione audit sistemi qualità', 'Quality', '#4CAF50', '✓', 1, 1, NOW(), NOW()),
('Controllo Qualità', 'Tecniche controllo qualità e SPC', 'Quality', '#3B82F6', '🔍', 0, 1, NOW(), NOW()),
('Primo Soccorso', 'Gestione emergenze sanitarie aziendali', 'Safety', '#E63946', '🚑', 1, 1, NOW(), NOW());";

    await using (var cmd = new MySqlCommand(skillsQuery, connection))
    {
        var affected = await cmd.ExecuteNonQueryAsync();
        Console.WriteLine($"   ✓ Inserite {affected} nuove Skills\n");
    }

    Console.WriteLine("===========================================");
    Console.WriteLine("✓ Dati aggiunti con successo!");
    Console.WriteLine("===========================================\n");

    return 0;
}
catch (Exception ex)
{
    Console.WriteLine($"\n✗ ERRORE: {ex.Message}");
    return 1;
}
