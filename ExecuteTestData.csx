#!/usr/bin/env dotnet-script
#r "nuget: MySqlConnector, 2.3.5"

using MySqlConnector;
using System;
using System.IO;
using System.Threading.Tasks;

var connectionString = "Server=192.168.200.187;Port=3306;Database=BadgeSystemDB;User=sviluppo;Password=pic16f84-X;AllowPublicKeyRetrieval=True;SslMode=None;";
var sqlFile = Path.Combine(Environment.CurrentDirectory, "training-certification-test-data.sql");

Console.WriteLine("===========================================");
Console.WriteLine("SmartTimbra - Inserimento Dati Test");
Console.WriteLine("===========================================");
Console.WriteLine($"Server: 192.168.200.187:3306");
Console.WriteLine($"Database: BadgeSystemDB");
Console.WriteLine($"File SQL: {sqlFile}");
Console.WriteLine("===========================================\n");

if (!File.Exists(sqlFile))
{
    Console.WriteLine($"ERRORE: File non trovato: {sqlFile}");
    return 1;
}

try
{
    await using var connection = new MySqlConnection(connectionString);
    Console.WriteLine("Connessione al database...");
    await connection.OpenAsync();
    Console.WriteLine("✓ Connesso!\n");

    var sqlContent = await File.ReadAllTextAsync(sqlFile);

    // Rimuovi USE database statement e dividi in statement separati
    sqlContent = sqlContent.Replace("USE BadgeSystemDB;", "");

    var statements = sqlContent.Split(new[] { ";\r\n", ";\n" }, StringSplitOptions.RemoveEmptyEntries);

    int executed = 0;
    int errors = 0;

    Console.WriteLine($"Esecuzione di {statements.Length} statement SQL...\n");

    foreach (var statement in statements)
    {
        var trimmed = statement.Trim();

        // Salta commenti e righe vuote
        if (string.IsNullOrWhiteSpace(trimmed) ||
            trimmed.StartsWith("--") ||
            trimmed.StartsWith("/*") ||
            trimmed.StartsWith("*"))
            continue;

        try
        {
            await using var cmd = new MySqlCommand(trimmed, connection);
            var affected = await cmd.ExecuteNonQueryAsync();
            executed++;

            if (trimmed.StartsWith("INSERT", StringComparison.OrdinalIgnoreCase))
            {
                var tableName = ExtractTableName(trimmed);
                Console.WriteLine($"✓ [{executed}] Inseriti dati in {tableName} ({affected} righe)");
            }
        }
        catch (Exception ex)
        {
            errors++;
            Console.WriteLine($"✗ Errore: {ex.Message}");
            if (trimmed.Length > 100)
                Console.WriteLine($"  Query: {trimmed.Substring(0, 100)}...");
            else
                Console.WriteLine($"  Query: {trimmed}");
        }
    }

    Console.WriteLine($"\n===========================================");
    Console.WriteLine($"Esecuzione completata:");
    Console.WriteLine($"  - Statement eseguiti: {executed}");
    Console.WriteLine($"  - Errori: {errors}");
    Console.WriteLine($"===========================================\n");

    // Verifica dati inseriti
    Console.WriteLine("Verifica dati inseriti:\n");

    var queries = new Dictionary<string, string>
    {
        { "CertificationTypes", "SELECT COUNT(*) FROM CertificationTypes" },
        { "Courses", "SELECT COUNT(*) FROM Courses" },
        { "Skills", "SELECT COUNT(*) FROM Skills" },
        { "EmployeeCertifications", "SELECT COUNT(*) FROM EmployeeCertifications" },
        { "EmployeeSkills", "SELECT COUNT(*) FROM EmployeeSkills" }
    };

    foreach (var query in queries)
    {
        try
        {
            await using var cmd = new MySqlCommand(query.Value, connection);
            var count = await cmd.ExecuteScalarAsync();
            Console.WriteLine($"  {query.Key}: {count} record");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"  {query.Key}: Errore - {ex.Message}");
        }
    }

    Console.WriteLine("\n✓ Dati di test inseriti correttamente!");
    return 0;
}
catch (Exception ex)
{
    Console.WriteLine($"\n✗ ERRORE: {ex.Message}");
    Console.WriteLine($"Stack trace: {ex.StackTrace}");
    return 1;
}

string ExtractTableName(string insertStatement)
{
    var match = System.Text.RegularExpressions.Regex.Match(
        insertStatement,
        @"INSERT\s+INTO\s+(\w+)",
        System.Text.RegularExpressions.RegexOptions.IgnoreCase
    );
    return match.Success ? match.Groups[1].Value : "Unknown";
}
