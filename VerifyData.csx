#!/usr/bin/env dotnet-script
#r "nuget: MySqlConnector, 2.3.5"

using MySqlConnector;
using System;
using System.Threading.Tasks;

var connectionString = "Server=192.168.200.187;Port=3306;Database=BadgeSystemDB;User=sviluppo;Password=pic16f84-X;AllowPublicKeyRetrieval=True;SslMode=None;";

Console.WriteLine("===========================================");
Console.WriteLine("Verifica Dati Training/Certification");
Console.WriteLine("===========================================\n");

try
{
    await using var connection = new MySqlConnection(connectionString);
    await connection.OpenAsync();

    // CertificationTypes
    Console.WriteLine("1. CERTIFICATION TYPES:");
    await using (var cmd = new MySqlCommand("SELECT Name, Category, ValidityMonths FROM CertificationTypes ORDER BY Category, Name", connection))
    await using (var reader = await cmd.ExecuteReaderAsync())
    {
        int count = 0;
        while (await reader.ReadAsync())
        {
            count++;
            Console.WriteLine($"   {count}. {reader.GetString(0)} ({reader.GetString(1)}) - {reader.GetInt32(2)} mesi");
        }
        Console.WriteLine($"   TOTALE: {count} tipi certificazione\n");
    }

    // Courses
    Console.WriteLine("2. COURSES:");
    await using (var cmd = new MySqlCommand("SELECT Code, Name, Category, DurationHours FROM Courses ORDER BY Category, Code", connection))
    await using (var reader = await cmd.ExecuteReaderAsync())
    {
        int count = 0;
        while (await reader.ReadAsync())
        {
            count++;
            Console.WriteLine($"   {count}. [{reader.GetString(0)}] {reader.GetString(1)} ({reader.GetString(2)}) - {reader.GetDouble(3)}h");
        }
        Console.WriteLine($"   TOTALE: {count} corsi\n");
    }

    // Skills
    Console.WriteLine("3. SKILLS:");
    await using (var cmd = new MySqlCommand("SELECT Name, Category FROM Skills ORDER BY Category, Name", connection))
    await using (var reader = await cmd.ExecuteReaderAsync())
    {
        int count = 0;
        while (await reader.ReadAsync())
        {
            count++;
            Console.WriteLine($"   {count}. {reader.GetString(0)} ({reader.GetString(1)})");
        }
        Console.WriteLine($"   TOTALE: {count} skills\n");
    }

    // EmployeeCertifications
    Console.WriteLine("4. EMPLOYEE CERTIFICATIONS:");
    await using (var cmd = new MySqlCommand("SELECT COUNT(*) FROM EmployeeCertifications", connection))
    {
        var count = await cmd.ExecuteScalarAsync();
        Console.WriteLine($"   TOTALE: {count} certificazioni assegnate\n");
    }

    // EmployeeSkills
    Console.WriteLine("5. EMPLOYEE SKILLS:");
    await using (var cmd = new MySqlCommand("SELECT COUNT(*) FROM EmployeeSkills", connection))
    {
        var count = await cmd.ExecuteScalarAsync();
        Console.WriteLine($"   TOTALE: {count} skills assegnate\n");
    }

    Console.WriteLine("===========================================");
    return 0;
}
catch (Exception ex)
{
    Console.WriteLine($"\n✗ ERRORE: {ex.Message}");
    return 1;
}
