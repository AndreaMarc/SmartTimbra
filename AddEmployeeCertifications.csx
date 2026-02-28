#!/usr/bin/env dotnet-script
#r "nuget: MySqlConnector, 2.3.5"

using MySqlConnector;
using System;
using System.Threading.Tasks;

var connectionString = "Server=192.168.200.187;Port=3306;Database=BadgeSystemDB;User=sviluppo;Password=pic16f84-X;AllowPublicKeyRetrieval=True;SslMode=None;";

Console.WriteLine("===========================================");
Console.WriteLine("Inserimento EmployeeCertifications");
Console.WriteLine("===========================================\n");

try
{
    await using var connection = new MySqlConnection(connectionString);
    await connection.OpenAsync();
    Console.WriteLine("✓ Connesso al database\n");

    // Inserisco certificazioni per vari dipendenti
    // Nota: UserId e CertificationTypeId devono esistere nel database
    var certificationsQuery = @"
INSERT INTO EmployeeCertifications (UserId, CertificationTypeId, IssueDate, ExpiryDate, CertificateNumber, IssuedBy, Status, DocumentPath, Notes, SendRenewalReminder, CreatedById, CreatedAt, UpdatedAt)
VALUES
-- Certificazioni per User ID 2 (esempio: operaio produzione)
(2, 1, '2024-01-15', '2029-01-15', 'MUL-2024-001', 'INAIL', 'Valid', NULL, 'Patentino muletto rilasciato dopo corso e esame pratico', 1, 1, NOW(), NOW()),
(2, 2, '2024-02-10', '2029-02-10', 'SEC-2024-045', 'Azienda USL', 'Valid', NULL, 'Corso sicurezza base obbligatorio', 1, 1, NOW(), NOW()),
(2, 3, '2024-03-05', '2029-03-05', 'SEC-ALTO-2024-012', 'Organismo Paritetico', 'Valid', NULL, 'Formazione specifica rischio alto settore manifatturiero', 1, 1, NOW(), NOW()),

-- Certificazioni per User ID 3 (esempio: tecnico manutenzione)
(3, 2, '2023-11-20', '2028-11-20', 'SEC-2023-089', 'Azienda USL', 'Valid', NULL, 'Corso sicurezza base', 1, 1, NOW(), NOW()),
(3, 3, '2023-12-10', '2028-12-10', 'SEC-ALTO-2023-078', 'Organismo Paritetico', 'Valid', NULL, 'Formazione specifica rischio alto', 1, 1, NOW(), NOW()),
(3, 6, '2024-04-15', '2029-04-15', 'PES-PAV-2024-023', 'CEI 11-27', 'Valid', NULL, 'Abilitazione lavori elettrici PES-PAV', 1, 1, NOW(), NOW()),

-- Certificazioni per User ID 4 (esempio: saldatore)
(4, 2, '2023-09-05', '2028-09-05', 'SEC-2023-034', 'Azienda USL', 'Valid', NULL, 'Corso sicurezza base', 1, 1, NOW(), NOW()),
(4, 3, '2023-10-12', '2028-10-12', 'SEC-ALTO-2023-056', 'Organismo Paritetico', 'Valid', NULL, 'Formazione specifica rischio alto', 1, 1, NOW(), NOW()),
(4, 7, '2024-05-20', '2027-05-20', 'SALD-2024-087', 'Istituto Italiano Saldatura', 'Valid', NULL, 'Certificazione saldatura TIG e MIG-MAG secondo UNI EN 287-1', 1, 1, NOW(), NOW()),

-- Certificazioni per User ID 5 (esempio: addetto primo soccorso)
(5, 2, '2024-01-08', '2029-01-08', 'SEC-2024-012', 'Azienda USL', 'Valid', NULL, 'Corso sicurezza base', 1, 1, NOW(), NOW()),
(5, 4, '2024-06-10', '2027-06-10', 'PS-2024-045', 'Croce Rossa Italiana', 'Valid', NULL, 'Abilitazione addetto primo soccorso aziendale', 1, 1, NOW(), NOW()),

-- Certificazioni per User ID 6 (esempio: addetto antincendio)
(6, 2, '2023-08-15', '2028-08-15', 'SEC-2023-067', 'Azienda USL', 'Valid', NULL, 'Corso sicurezza base', 1, 1, NOW(), NOW()),
(6, 5, '2024-03-20', '2029-03-20', 'ANTI-2024-034', 'Vigili del Fuoco', 'Valid', NULL, 'Corso antincendio rischio medio', 1, 1, NOW(), NOW()),

-- Certificazioni per User ID 7 (esempio: responsabile qualità)
(7, 2, '2023-07-10', '2028-07-10', 'SEC-2023-098', 'Azienda USL', 'Valid', NULL, 'Corso sicurezza base', 1, 1, NOW(), NOW()),
(7, 8, '2024-02-15', '2027-02-15', 'ISO9001-LA-2024-012', 'CEPAS', 'Valid', NULL, 'Certificazione ISO 9001 Lead Auditor', 1, 1, NOW(), NOW()),

-- Certificazioni per User ID 8 (esempio: project manager)
(8, 2, '2024-04-05', '2029-04-05', 'SEC-2024-078', 'Azienda USL', 'Valid', NULL, 'Corso sicurezza base', 1, 1, NOW(), NOW()),
(8, 9, '2023-11-10', '2026-11-10', 'PMP-2023-456', 'PMI', 'Valid', NULL, 'Certificazione Project Management Professional', 1, 1, NOW(), NOW()),

-- Certificazioni mediche per vari dipendenti (ID 10)
(2, 10, '2024-07-15', '2025-07-15', 'VM-2024-0234', 'Medico Competente Aziendale', 'Valid', NULL, 'Visita medica periodica - Idoneità confermata', 1, 1, NOW(), NOW()),
(3, 10, '2024-06-20', '2025-06-20', 'VM-2024-0189', 'Medico Competente Aziendale', 'Valid', NULL, 'Visita medica periodica - Idoneità confermata', 1, 1, NOW(), NOW()),
(4, 10, '2024-05-10', '2025-05-10', 'VM-2024-0123', 'Medico Competente Aziendale', 'Valid', NULL, 'Visita medica periodica - Idoneità confermata', 1, 1, NOW(), NOW()),
(5, 10, '2024-08-05', '2025-08-05', 'VM-2024-0267', 'Medico Competente Aziendale', 'Valid', NULL, 'Visita medica periodica - Idoneità confermata', 1, 1, NOW(), NOW()),

-- Certificazione in scadenza (per testing alert)
(9, 2, '2019-12-01', '2024-12-01', 'SEC-2019-234', 'Azienda USL', 'Expiring', NULL, 'Corso sicurezza base - IN SCADENZA', 1, 1, NOW(), NOW()),

-- Certificazione scaduta (per testing)
(10, 3, '2018-06-15', '2023-06-15', 'SEC-ALTO-2018-045', 'Organismo Paritetico', 'Expired', NULL, 'Formazione specifica rischio alto - SCADUTA - DA RINNOVARE', 1, 1, NOW(), NOW());";

    await using (var cmd = new MySqlCommand(certificationsQuery, connection))
    {
        var affected = await cmd.ExecuteNonQueryAsync();
        Console.WriteLine($"✓ Inserite {affected} certificazioni!\n");
    }

    // Verifica finale
    await using (var cmdCount = new MySqlCommand("SELECT COUNT(*) FROM EmployeeCertifications", connection))
    {
        var total = await cmdCount.ExecuteScalarAsync();
        Console.WriteLine($"Totale certificazioni nel database: {total}\n");
    }

    // Breakdown per status
    Console.WriteLine("Breakdown per Status:");
    await using (var cmdStatus = new MySqlCommand(
        "SELECT Status, COUNT(*) as Count FROM EmployeeCertifications GROUP BY Status ORDER BY Count DESC",
        connection))
    await using (var reader = await cmdStatus.ExecuteReaderAsync())
    {
        while (await reader.ReadAsync())
        {
            Console.WriteLine($"  {reader.GetString(0)}: {reader.GetInt32(1)} certificazioni");
        }
    }

    Console.WriteLine("\n===========================================");
    Console.WriteLine("✓ Operazione completata con successo!");
    Console.WriteLine("===========================================\n");

    return 0;
}
catch (Exception ex)
{
    Console.WriteLine($"\n✗ ERRORE: {ex.Message}");
    Console.WriteLine($"Stack trace: {ex.StackTrace}");
    return 1;
}
