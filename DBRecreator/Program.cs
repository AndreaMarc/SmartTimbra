using MySqlConnector;

var connectionString = "Server=192.168.200.187;Port=3306;User=sviluppo;Password=pic16f84-X;AllowPublicKeyRetrieval=True;SslMode=None;";

Console.WriteLine("Ricreazione database BadgeSystemDB...");

try
{
    await using var connection = new MySqlConnection(connectionString);
    await connection.OpenAsync();

    Console.WriteLine("✓ Connesso al server MySQL remoto (192.168.200.187)");

    // Drop database
    await using (var cmd = new MySqlCommand("DROP DATABASE IF EXISTS BadgeSystemDB;", connection))
    {
        await cmd.ExecuteNonQueryAsync();
        Console.WriteLine("✓ Database BadgeSystemDB eliminato (se esisteva)");
    }

    // Create database
    await using (var cmd = new MySqlCommand("CREATE DATABASE BadgeSystemDB CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;", connection))
    {
        await cmd.ExecuteNonQueryAsync();
        Console.WriteLine("✓ Database BadgeSystemDB creato con successo!");
    }

    Console.WriteLine("\n✓ Operazione completata! Il database è pronto per le migration.");
    return 0;
}
catch (Exception ex)
{
    Console.WriteLine($"\n✗ Errore: {ex.Message}");
    return 1;
}
