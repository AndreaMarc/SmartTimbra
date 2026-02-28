#!/usr/bin/env dotnet-script
#r "nuget: MySqlConnector, 2.3.5"

using MySqlConnector;
using System;
using System.Threading.Tasks;

var connectionString = "Server=192.168.200.187;Port=3306;Database=BadgeSystemDB;User=sviluppo;Password=pic16f84-X;AllowPublicKeyRetrieval=True;SslMode=None;";

try
{
    await using var connection = new MySqlConnection(connectionString);
    await connection.OpenAsync();

    Console.WriteLine("Schema tabella EmployeeCertifications:\n");

    await using var cmd = new MySqlCommand("DESCRIBE EmployeeCertifications", connection);
    await using var reader = await cmd.ExecuteReaderAsync();

    while (await reader.ReadAsync())
    {
        Console.WriteLine($"  {reader.GetString(0),-30} {reader.GetString(1),-20} {reader.GetString(2),-10}");
    }

    return 0;
}
catch (Exception ex)
{
    Console.WriteLine($"ERRORE: {ex.Message}");
    return 1;
}
