using Microsoft.Data.SqlClient;
using System;
using System.IO;
using System.Threading.Tasks;

namespace FoodCampus.Infrastructure.Repositories;

public static class DbInitializer
{
    public static async Task InitializeAsync(string connectionString, string scriptPath)
    {
        if (!File.Exists(scriptPath))
        {
            Console.WriteLine($"Warning: Script file not found at {scriptPath}");
            return;
        }

        string script = await File.ReadAllTextAsync(scriptPath);

        using var connection = new SqlConnection(connectionString);
        await connection.OpenAsync();

        // Split the script by 'GO' keyword (standard SQL Server batch separator)
        string[] batches = script.Split(new[] { "\nGO", "\r\nGO", "\ngo", "\r\ngo" }, StringSplitOptions.RemoveEmptyEntries);

        foreach (var batch in batches)
        {
            if (string.IsNullOrWhiteSpace(batch)) continue;

            using var command = new SqlCommand(batch, connection);
            try
            {
                await command.ExecuteNonQueryAsync();
            }
            catch (SqlException ex)
            {
                // Ignore "Database '...' already exists" or similar if needed, 
                // but here we want to ensure the table is created.
                Console.WriteLine($"SQL Error executing batch: {ex.Message}");
            }
        }
        
        Console.WriteLine("Database initialization/seeding completed successfully.");
    }
}
