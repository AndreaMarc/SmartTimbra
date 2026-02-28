#!/usr/bin/env dotnet-script
#r "nuget: MySqlConnector, 2.3.7"

using MySqlConnector;
using System.IO;

var connectionString = "Server=192.168.200.187;Port=3306;Database=BadgeSystemDB;User=sviluppo;Password=pic16f84-X;AllowPublicKeyRetrieval=True;SslMode=None;";
var sqlFilePath = @"C:\Projects\SmartTimbra\ppe-demo-data-simple.sql";

Console.WriteLine("Reading SQL file...");
var sqlScript = File.ReadAllText(sqlFilePath);

Console.WriteLine("Connecting to MySQL server...");
using var connection = new MySqlConnection(connectionString);
await connection.OpenAsync();

Console.WriteLine("Executing SQL script...");

// Split by GO or semicolon and execute each statement
var statements = sqlScript.Split(new[] { "\nGO\n", "\ngo\n" }, StringSplitOptions.RemoveEmptyEntries);

int successCount = 0;
int errorCount = 0;

foreach (var statement in statements)
{
    var trimmed = statement.Trim();
    if (string.IsNullOrWhiteSpace(trimmed) || trimmed.StartsWith("--"))
        continue;

    try
    {
        using var command = new MySqlCommand(trimmed, connection);
        command.CommandTimeout = 120;
        await command.ExecuteNonQueryAsync();
        successCount++;

        if (trimmed.Length > 50)
            Console.WriteLine($"✓ Executed: {trimmed.Substring(0, 50)}...");
        else
            Console.WriteLine($"✓ Executed: {trimmed}");
    }
    catch (Exception ex)
    {
        errorCount++;
        Console.WriteLine($"✗ Error: {ex.Message}");
        Console.WriteLine($"  Statement: {trimmed.Substring(0, Math.Min(100, trimmed.Length))}...");
    }
}

Console.WriteLine();
Console.WriteLine($"Demo data loading completed!");
Console.WriteLine($"Success: {successCount} statements");
Console.WriteLine($"Errors: {errorCount} statements");

await connection.CloseAsync();
