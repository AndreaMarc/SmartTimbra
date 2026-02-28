#!/usr/bin/env dotnet-script
#r "nuget: MySqlConnector, 2.3.7"

using MySqlConnector;
using System;

var connectionString = "Server=192.168.200.187;Port=3306;Database=BadgeSystemDB;User=sviluppo;Password=pic16f84-X;AllowPublicKeyRetrieval=True;SslMode=None;";

Console.WriteLine("Connecting to database...");
var connection = new MySqlConnection(connectionString);
await connection.OpenAsync();

// Check PPEInventory count
var countCmd = new MySqlCommand("SELECT COUNT(*) FROM PPEInventory", connection);
var count = Convert.ToInt32(await countCmd.ExecuteScalarAsync());
Console.WriteLine($"PPEInventory records: {count}");

// Get first 5 records with PPEType name
var query = @"
SELECT i.Id, i.PPETypeId, t.Name as PPETypeName, i.Size, i.QuantityInStock, i.QuantityOnOrder, i.QuantityAssigned
FROM PPEInventory i
INNER JOIN PPETypes t ON i.PPETypeId = t.Id
LIMIT 5";

var cmd = new MySqlCommand(query, connection);
var reader = await cmd.ExecuteReaderAsync();

Console.WriteLine("\nFirst 5 inventory records:");
Console.WriteLine("ID | PPETypeId | PPETypeName | Size | InStock | OnOrder | Assigned");
Console.WriteLine("-------------------------------------------------------------------");

while (await reader.ReadAsync())
{
    var id = reader.GetInt32(0);
    var ppeTypeId = reader.GetInt32(1);
    var ppeTypeName = reader.GetString(2);
    var size = reader.IsDBNull(3) ? "NULL" : reader.GetString(3);
    var inStock = reader.GetInt32(4);
    var onOrder = reader.GetInt32(5);
    var assigned = reader.GetInt32(6);

    Console.WriteLine($"{id} | {ppeTypeId} | {ppeTypeName} | {size} | {inStock} | {onOrder} | {assigned}");
}

await connection.CloseAsync();
Console.WriteLine("\nQuery completed!");
