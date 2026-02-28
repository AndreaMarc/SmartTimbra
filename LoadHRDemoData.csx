#!/usr/bin/env dotnet-script
// ============================================================================
// SmartTimbra - Load HR Demo Data Script (C# Script)
// ============================================================================
// Questo script carica i dati demo HR nel database MySQL
// Uso: dotnet script LoadHRDemoData.csx
// ============================================================================

#r "nuget: MySqlConnector, 2.3.5"

using MySqlConnector;
using System;
using System.IO;
using System.Threading.Tasks;

Console.WriteLine("🚀 SmartTimbra - HR Demo Data Loader");
Console.WriteLine("=====================================\n");

// Connection string (modificare se necessario)
var connectionString = "Server=192.168.200.187;Port=3306;Database=BadgeSystemDB;User=sviluppo;Password=pic16f84-X;AllowPublicKeyRetrieval=True;SslMode=None;";

// Percorso file SQL
var sqlFilePath = Path.Combine(Directory.GetCurrentDirectory(), "demo-data-hr-complete.sql");

if (!File.Exists(sqlFilePath))
{
    Console.WriteLine($"❌ File non trovato: {sqlFilePath}");
    Console.WriteLine("Assicurati che demo-data-hr-complete.sql sia nella directory corrente.");
    return 1;
}

Console.WriteLine($"📄 File SQL trovato: {sqlFilePath}");
Console.WriteLine($"🔗 Connessione a: 192.168.200.187");
Console.WriteLine();

try
{
    await using var connection = new MySqlConnection(connectionString);
    await connection.OpenAsync();

    Console.WriteLine("✅ Connessione database stabilita");

    // Leggi il file SQL
    var sqlContent = await File.ReadAllTextAsync(sqlFilePath);

    // Dividi in statement (split per punto e virgola)
    var statements = sqlContent.Split(new[] { ';' }, StringSplitOptions.RemoveEmptyEntries);

    Console.WriteLine($"📊 Trovati {statements.Length} statement SQL da eseguire\n");

    int executed = 0;
    int skipped = 0;

    foreach (var statement in statements)
    {
        var trimmed = statement.Trim();

        // Skip commenti e linee vuote
        if (string.IsNullOrWhiteSpace(trimmed) ||
            trimmed.StartsWith("--") ||
            trimmed.StartsWith("/*") ||
            trimmed.StartsWith("*/") ||
            trimmed.Equals("USE BadgeSystemDB", StringComparison.OrdinalIgnoreCase))
        {
            skipped++;
            continue;
        }

        try
        {
            await using var command = new MySqlCommand(trimmed, connection);
            command.CommandTimeout = 60;

            var result = await command.ExecuteNonQueryAsync();
            executed++;

            // Stampa progress ogni 10 statement
            if (executed % 10 == 0)
            {
                Console.WriteLine($"⏳ Eseguiti {executed} statement...");
            }
        }
        catch (Exception ex)
        {
            // Non fermare l'esecuzione per errori non critici (es. dati duplicati)
            if (!ex.Message.Contains("Duplicate entry"))
            {
                Console.WriteLine($"⚠️  Errore (non critico): {ex.Message}");
            }
        }
    }

    Console.WriteLine();
    Console.WriteLine("=====================================");
    Console.WriteLine($"✅ Caricamento completato!");
    Console.WriteLine($"   - Statement eseguiti: {executed}");
    Console.WriteLine($"   - Statement skipped: {skipped}");
    Console.WriteLine("=====================================\n");

    // Verifica dati caricati
    Console.WriteLine("📊 Verifica dati caricati:\n");

    var verifyQueries = new Dictionary<string, string>
    {
        { "Work Schedules", "SELECT COUNT(*) FROM WorkSchedules" },
        { "Daily Rules", "SELECT COUNT(*) FROM DailyScheduleRules" },
        { "Sites", "SELECT COUNT(*) FROM Sites" },
        { "Groups", "SELECT COUNT(*) FROM Groups" },
        { "Group Members", "SELECT COUNT(*) FROM GroupMembers" },
        { "Vehicles", "SELECT COUNT(*) FROM Vehicles" },
        { "Vehicle Assignments", "SELECT COUNT(*) FROM VehicleAssignments" },
        { "Overtime Records", "SELECT COUNT(*) FROM OvertimeRecords" },
        { "Workload Alerts", "SELECT COUNT(*) FROM WorkloadAlerts" }
    };

    foreach (var (table, query) in verifyQueries)
    {
        try
        {
            await using var cmd = new MySqlCommand(query, connection);
            var count = await cmd.ExecuteScalarAsync();
            Console.WriteLine($"   {table,-25} {count,5} record");
        }
        catch
        {
            Console.WriteLine($"   {table,-25} ERROR");
        }
    }

    Console.WriteLine();
    Console.WriteLine("🎉 Dati demo HR caricati con successo!");
    Console.WriteLine();
    Console.WriteLine("Puoi ora avviare backend e frontend per testare:");
    Console.WriteLine("  Backend:  cd BadgeSystem.API && dotnet run");
    Console.WriteLine("  Frontend: cd badge-system-frontend && npm run dev");

    return 0;
}
catch (Exception ex)
{
    Console.WriteLine($"❌ ERRORE: {ex.Message}");
    Console.WriteLine();
    Console.WriteLine("Stack trace:");
    Console.WriteLine(ex.StackTrace);
    return 1;
}
