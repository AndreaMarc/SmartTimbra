string password = "admin123";
string hash = BCrypt.Net.BCrypt.HashPassword(password, 11);

Console.WriteLine($"Password: {password}");
Console.WriteLine($"BCrypt Hash: {hash}");
Console.WriteLine();
Console.WriteLine("Verification:");
Console.WriteLine($"Verify result: {BCrypt.Net.BCrypt.Verify(password, hash)}");
