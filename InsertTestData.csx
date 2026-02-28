#!/usr/bin/env dotnet-script
#r "nuget: MySqlConnector, 2.3.5"

using MySqlConnector;
using System;
using System.Threading.Tasks;

var connectionString = "Server=192.168.200.187;Port=3306;Database=BadgeSystemDB;User=sviluppo;Password=pic16f84-X;AllowPublicKeyRetrieval=True;SslMode=None;";

Console.WriteLine("===========================================");
Console.WriteLine("SmartTimbra - Inserimento Dati Test");
Console.WriteLine("===========================================");
Console.WriteLine($"Server: 192.168.200.187:3306");
Console.WriteLine($"Database: BadgeSystemDB");
Console.WriteLine("===========================================\n");

try
{
    await using var connection = new MySqlConnection(connectionString);
    Console.WriteLine("Connessione al database...");
    await connection.OpenAsync();
    Console.WriteLine("✓ Connesso!\n");

    // 1. CERTIFICATION TYPES
    Console.WriteLine("1. Inserimento CertificationTypes...");
    var certTypesQuery = @"
INSERT INTO CertificationTypes (Name, Description, Category, RequiresRenewal, ValidityMonths, AlertDaysBeforeExpiry, IsMandatory, IssuingAuthority, RequiresDocument, IsActive, CreatedAt, UpdatedAt)
VALUES
('Patentino Muletto', 'Abilitazione alla conduzione di carrelli elevatori e muletti', 'Safety', 1, 60, 30, 1, 'INAIL', 1, 1, NOW(), NOW()),
('Corso Sicurezza Base', 'Formazione generale sulla sicurezza nei luoghi di lavoro (D.Lgs. 81/2008)', 'Safety', 1, 60, 45, 1, 'Azienda USL', 1, 1, NOW(), NOW()),
('Corso Sicurezza Specifica Rischio Alto', 'Formazione specifica per lavoratori esposti a rischio alto', 'Safety', 1, 60, 45, 1, 'Organismo Paritetico', 1, 1, NOW(), NOW()),
('Primo Soccorso Aziendale', 'Abilitazione addetto primo soccorso aziendale', 'Safety', 1, 36, 60, 0, 'Croce Rossa Italiana', 1, 1, NOW(), NOW()),
('Antincendio Rischio Medio', 'Corso antincendio per attività a rischio medio', 'Safety', 1, 60, 45, 1, 'Vigili del Fuoco', 1, 1, NOW(), NOW()),
('Abilitazione PES-PAV', 'Persona Esperta (PES) e Persona Avvertita (PAV) per lavori elettrici', 'Technical', 1, 60, 30, 0, 'CEI 11-27', 1, 1, NOW(), NOW()),
('Saldatore Certificato', 'Certificazione saldatura secondo normativa UNI EN 287-1', 'Technical', 1, 36, 60, 0, 'Istituto Italiano Saldatura', 1, 1, NOW(), NOW()),
('Certificazione ISO 9001 Lead Auditor', 'Qualifica per condurre audit di sistemi qualità ISO 9001', 'Professional', 1, 36, 90, 0, 'CEPAS', 1, 1, NOW(), NOW()),
('Project Management Professional (PMP)', 'Certificazione internazionale project management', 'Professional', 1, 36, 90, 0, 'PMI', 1, 1, NOW(), NOW()),
('Visita Medica Idoneità Lavoro', 'Controllo medico periodico per idoneità mansione', 'Medical', 1, 12, 30, 1, 'Medico Competente Aziendale', 1, 1, NOW(), NOW());";

    await using (var cmd = new MySqlCommand(certTypesQuery, connection))
    {
        var affected = await cmd.ExecuteNonQueryAsync();
        Console.WriteLine($"   ✓ Inserite {affected} CertificationTypes\n");
    }

    // 2. COURSES
    Console.WriteLine("2. Inserimento Courses...");
    var coursesQuery = @"
INSERT INTO Courses (Code, Name, Description, Category, Provider, DeliveryMethod, DurationHours, MaxParticipants, IsRecurring, RecurrenceMonths, CostPerParticipant, Currency, IsMandatory, TargetAudience, ProvidesCertification, CertificateValidityMonths, IsActive, CreatedAt, UpdatedAt, CreatedByUserId)
VALUES
('SAFE-001', 'Sicurezza sui Luoghi di Lavoro - Formazione Generale', 'Corso base obbligatorio D.Lgs. 81/2008', 'Safety', 'Azienda USL Locale', 'Classroom', 4.0, 25, 1, 60, 80.00, 'EUR', 1, 'Tutti i dipendenti neo-assunti', 1, 60, 1, NOW(), NOW(), 1),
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
        Console.WriteLine($"   ✓ Inseriti {affected} Courses\n");
    }

    // 3. SKILLS
    Console.WriteLine("3. Inserimento Skills...");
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
('Problem Solving', 'Analisi problemi e soluzioni creative', 'Soft Skills', '#8B5CF6', '💡', 0, 0, NOW(), NOW()),
('Lavoro di Squadra', 'Collaborazione efficace in team', 'Soft Skills', '#4CAF50', '🤝', 0, 0, NOW(), NOW()),
('Gestione del Tempo', 'Prioritizzazione e organizzazione attività', 'Soft Skills', '#F59E0B', '⏰', 0, 0, NOW(), NOW()),
('Leadership', 'Guida e motivazione team', 'Leadership', '#667EEA', '👔', 0, 0, NOW(), NOW()),
('Project Management', 'Gestione progetti con metodologie PMI/Agile', 'Leadership', '#8B5CF6', '📋', 1, 1, NOW(), NOW()),
('Audit ISO 9001', 'Conduzione audit sistemi qualità', 'Quality', '#4CAF50', '✓', 1, 1, NOW(), NOW()),
('Controllo Qualità', 'Tecniche controllo qualità e SPC', 'Quality', '#3B82F6', '🔍', 0, 1, NOW(), NOW()),
('Primo Soccorso', 'Gestione emergenze sanitarie aziendali', 'Safety', '#E63946', '🚑', 1, 1, NOW(), NOW());";

    await using (var cmd = new MySqlCommand(skillsQuery, connection))
    {
        var affected = await cmd.ExecuteNonQueryAsync();
        Console.WriteLine($"   ✓ Inserite {affected} Skills\n");
    }

    Console.WriteLine("===========================================");
    Console.WriteLine("✓ Tutti i dati di test sono stati inseriti!");
    Console.WriteLine("===========================================\n");

    // Verifica finale
    Console.WriteLine("Verifica dati inseriti:\n");

    var queries = new Dictionary<string, string>
    {
        { "CertificationTypes", "SELECT COUNT(*) FROM CertificationTypes" },
        { "Courses", "SELECT COUNT(*) FROM Courses" },
        { "Skills", "SELECT COUNT(*) FROM Skills" }
    };

    foreach (var query in queries)
    {
        await using var cmd = new MySqlCommand(query.Value, connection);
        var count = await cmd.ExecuteScalarAsync();
        Console.WriteLine($"  {query.Key}: {count} record");
    }

    Console.WriteLine();
    return 0;
}
catch (Exception ex)
{
    Console.WriteLine($"\n✗ ERRORE: {ex.Message}");
    Console.WriteLine($"Stack trace: {ex.StackTrace}");
    return 1;
}
