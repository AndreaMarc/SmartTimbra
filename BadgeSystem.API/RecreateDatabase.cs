using MySqlConnector;

public class RecreateDatabase
{
    public static async Task Main(string[] args)
    {
        var connectionString = "Server=192.168.200.187;Port=3306;User ID=sviluppo;Password=pic16f84-X;AllowPublicKeyRetrieval=True;SslMode=None;";

        try
        {
            await using var connection = new MySqlConnection(connectionString);
            await connection.OpenAsync();

            Console.WriteLine("Connesso a MySQL remoto (192.168.200.187)!");

            // Drop database se esiste
            await using (var cmd = new MySqlCommand("DROP DATABASE IF EXISTS BadgeSystemDB;", connection))
            {
                await cmd.ExecuteNonQueryAsync();
                Console.WriteLine("Database BadgeSystemDB eliminato (se esisteva)");
            }

            // Crea nuovo database
            await using (var cmd = new MySqlCommand("CREATE DATABASE BadgeSystemDB CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;", connection))
            {
                await cmd.ExecuteNonQueryAsync();
                Console.WriteLine("Database BadgeSystemDB creato con successo!");
            }

            Console.WriteLine("\nDatabase ricreato correttamente. Puoi ora avviare l'applicazione.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Errore: {ex.Message}");
            Console.WriteLine($"Stack trace: {ex.StackTrace}");
        }
    }
}
