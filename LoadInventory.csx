#!/usr/bin/env dotnet-script
#r "nuget: MySqlConnector, 2.3.7"

using MySqlConnector;
using System;
using System.IO;
using System.Threading.Tasks;

return await LoadData();

async Task<int> LoadData()
{
    var connectionString = "Server=192.168.200.187;Port=3306;Database=BadgeSystemDB;User=sviluppo;Password=pic16f84-X;AllowPublicKeyRetrieval=True;SslMode=None;";
    var sqlFilePath = @"C:\Projects\SmartTimbra\insert-inventory.sql";

    Console.WriteLine("Reading SQL file...");
    var sqlScript = File.ReadAllText(sqlFilePath);

    Console.WriteLine("Connecting to MySQL server...");
    var connection = new MySqlConnection(connectionString);
    await connection.OpenAsync();

    Console.WriteLine("Executing SQL script...");

    // Split by semicolon and execute each statement
    var statements = sqlScript.Split(';', StringSplitOptions.RemoveEmptyEntries);

    int successCount = 0;
    int errorCount = 0;

    foreach (var statement in statements)
    {
        var trimmed = statement.Trim();
        if (string.IsNullOrWhiteSpace(trimmed) || trimmed.StartsWith("--"))
            continue;

        try
        {
            var command = new MySqlCommand(trimmed, connection);
            command.CommandTimeout = 120;
            await command.ExecuteNonQueryAsync();
            successCount++;

            if (trimmed.Length > 80)
                Console.WriteLine($"✓ Executed: {trimmed.Substring(0, 80)}...");
            else
                Console.WriteLine($"✓ Executed: {trimmed}");
        }
        catch (Exception ex)
        {
            errorCount++;
            Console.WriteLine($"✗ Error: {ex.Message}");
            if (trimmed.Length > 100)
                Console.WriteLine($"  Statement: {trimmed.Substring(0, 100)}...");
            else
                Console.WriteLine($"  Statement: {trimmed}");
        }
    }

    Console.WriteLine();
    Console.WriteLine($"PPE Inventory data loading completed!");
    Console.WriteLine($"Success: {successCount} statements");
    Console.WriteLine($"Errors: {errorCount} statements");

    await connection.CloseAsync();

    return 0;
}
