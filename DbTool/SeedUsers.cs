using MySqlConnector;

public class SeedUsers
{
    public static async Task Main(string[] args)
    {
        var connectionString = "Server=192.168.200.187;Port=3306;Database=BadgeSystemDB;User ID=sviluppo;Password=pic16f84-X;AllowPublicKeyRetrieval=True;SslMode=None;";

        try
        {
            await using var connection = new MySqlConnection(connectionString);
            await connection.OpenAsync();

            Console.WriteLine("✓ Connesso a BadgeSystemDB!");

            // Genera badge codes
            var adminBadge = Guid.NewGuid().ToString().Substring(0, 8).ToUpper();
            var managerBadge = Guid.NewGuid().ToString().Substring(0, 8).ToUpper();
            var employeeBadge = Guid.NewGuid().ToString().Substring(0, 8).ToUpper();

            var now = DateTime.UtcNow;

            // Hash passwords con BCrypt
            var adminPasswordHash = BCrypt.Net.BCrypt.HashPassword("admin123");
            var managerPasswordHash = BCrypt.Net.BCrypt.HashPassword("manager123");
            var employeePasswordHash = BCrypt.Net.BCrypt.HashPassword("employee123");

            // Crea dipartimento IT
            await using (var cmd = new MySqlCommand(@"
                INSERT INTO Departments (Name, Description, ManagerId, CreatedAt, UpdatedAt)
                VALUES (@Name, @Description, NULL, @CreatedAt, @UpdatedAt);
                SELECT LAST_INSERT_ID();", connection))
            {
                cmd.Parameters.AddWithValue("@Name", "IT Department");
                cmd.Parameters.AddWithValue("@Description", "Information Technology");
                cmd.Parameters.AddWithValue("@CreatedAt", now);
                cmd.Parameters.AddWithValue("@UpdatedAt", now);

                var deptId = Convert.ToInt32(await cmd.ExecuteScalarAsync());
                Console.WriteLine($"✓ Creato reparto IT (ID: {deptId})");

                // Crea admin
                await using (var cmdAdmin = new MySqlCommand(@"
                    INSERT INTO Users (Username, PasswordHash, Email, FirstName, LastName, BadgeCode, Role, DepartmentId, IsActive, CreatedAt, UpdatedAt)
                    VALUES (@Username, @PasswordHash, @Email, @FirstName, @LastName, @BadgeCode, @Role, NULL, @IsActive, @CreatedAt, @UpdatedAt);
                    SELECT LAST_INSERT_ID();", connection))
                {
                    cmdAdmin.Parameters.AddWithValue("@Username", "admin");
                    cmdAdmin.Parameters.AddWithValue("@PasswordHash", adminPasswordHash);
                    cmdAdmin.Parameters.AddWithValue("@Email", "admin@badgesystem.com");
                    cmdAdmin.Parameters.AddWithValue("@FirstName", "Admin");
                    cmdAdmin.Parameters.AddWithValue("@LastName", "System");
                    cmdAdmin.Parameters.AddWithValue("@BadgeCode", adminBadge);
                    cmdAdmin.Parameters.AddWithValue("@Role", "Admin");
                    cmdAdmin.Parameters.AddWithValue("@IsActive", true);
                    cmdAdmin.Parameters.AddWithValue("@CreatedAt", now);
                    cmdAdmin.Parameters.AddWithValue("@UpdatedAt", now);

                    var adminId = await cmdAdmin.ExecuteScalarAsync();
                    Console.WriteLine($"✓ Creato utente admin (ID: {adminId}, Badge: {adminBadge})");
                }

                // Crea manager
                await using (var cmdManager = new MySqlCommand(@"
                    INSERT INTO Users (Username, PasswordHash, Email, FirstName, LastName, BadgeCode, Role, DepartmentId, IsActive, CreatedAt, UpdatedAt)
                    VALUES (@Username, @PasswordHash, @Email, @FirstName, @LastName, @BadgeCode, @Role, @DepartmentId, @IsActive, @CreatedAt, @UpdatedAt);
                    SELECT LAST_INSERT_ID();", connection))
                {
                    cmdManager.Parameters.AddWithValue("@Username", "manager");
                    cmdManager.Parameters.AddWithValue("@PasswordHash", managerPasswordHash);
                    cmdManager.Parameters.AddWithValue("@Email", "manager@badgesystem.com");
                    cmdManager.Parameters.AddWithValue("@FirstName", "Mario");
                    cmdManager.Parameters.AddWithValue("@LastName", "Rossi");
                    cmdManager.Parameters.AddWithValue("@BadgeCode", managerBadge);
                    cmdManager.Parameters.AddWithValue("@Role", "Manager");
                    cmdManager.Parameters.AddWithValue("@DepartmentId", deptId);
                    cmdManager.Parameters.AddWithValue("@IsActive", true);
                    cmdManager.Parameters.AddWithValue("@CreatedAt", now);
                    cmdManager.Parameters.AddWithValue("@UpdatedAt", now);

                    var managerId = Convert.ToInt32(await cmdManager.ExecuteScalarAsync());
                    Console.WriteLine($"✓ Creato utente manager (ID: {managerId}, Badge: {managerBadge})");

                    // Aggiorna il ManagerId del dipartimento
                    await using (var cmdUpdate = new MySqlCommand(@"
                        UPDATE Departments SET ManagerId = @ManagerId WHERE Id = @DeptId", connection))
                    {
                        cmdUpdate.Parameters.AddWithValue("@ManagerId", managerId);
                        cmdUpdate.Parameters.AddWithValue("@DeptId", deptId);
                        await cmdUpdate.ExecuteNonQueryAsync();
                    }
                }

                // Crea employee
                await using (var cmdEmployee = new MySqlCommand(@"
                    INSERT INTO Users (Username, PasswordHash, Email, FirstName, LastName, BadgeCode, Role, DepartmentId, IsActive, CreatedAt, UpdatedAt)
                    VALUES (@Username, @PasswordHash, @Email, @FirstName, @LastName, @BadgeCode, @Role, @DepartmentId, @IsActive, @CreatedAt, @UpdatedAt);
                    SELECT LAST_INSERT_ID();", connection))
                {
                    cmdEmployee.Parameters.AddWithValue("@Username", "employee");
                    cmdEmployee.Parameters.AddWithValue("@PasswordHash", employeePasswordHash);
                    cmdEmployee.Parameters.AddWithValue("@Email", "employee@badgesystem.com");
                    cmdEmployee.Parameters.AddWithValue("@FirstName", "Luca");
                    cmdEmployee.Parameters.AddWithValue("@LastName", "Bianchi");
                    cmdEmployee.Parameters.AddWithValue("@BadgeCode", employeeBadge);
                    cmdEmployee.Parameters.AddWithValue("@Role", "Employee");
                    cmdEmployee.Parameters.AddWithValue("@DepartmentId", deptId);
                    cmdEmployee.Parameters.AddWithValue("@IsActive", true);
                    cmdEmployee.Parameters.AddWithValue("@CreatedAt", now);
                    cmdEmployee.Parameters.AddWithValue("@UpdatedAt", now);

                    var employeeId = await cmdEmployee.ExecuteScalarAsync();
                    Console.WriteLine($"✓ Creato utente employee (ID: {employeeId}, Badge: {employeeBadge})");
                }
            }

            Console.WriteLine("\n✓ Utenti creati con successo!");
            Console.WriteLine("\nCredenziali di accesso:");
            Console.WriteLine("─────────────────────────────────");
            Console.WriteLine("Admin:    username: admin    password: admin123");
            Console.WriteLine("Manager:  username: manager  password: manager123");
            Console.WriteLine("Employee: username: employee password: employee123");
            Console.WriteLine("─────────────────────────────────");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"✗ Errore: {ex.Message}");
            Console.WriteLine($"Stack trace: {ex.StackTrace}");
        }
    }
}
