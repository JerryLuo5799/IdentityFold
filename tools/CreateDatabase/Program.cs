using MySqlConnector;

var connectionString = "Server=127.0.0.1;Uid=root;Pwd=1@yicall.com";
using var connection = new MySqlConnection(connectionString);
connection.Open();

using var command = connection.CreateCommand();
command.CommandText = "CREATE DATABASE IF NOT EXISTS identityfold CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci";
command.ExecuteNonQuery();

Console.WriteLine("Database 'identityfold' created successfully!");
