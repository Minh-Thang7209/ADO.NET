using System;
using Microsoft.Data.Sqlite;

namespace ConsoleApp1
{
    class Program
    {
        private const string dbPath = "myDatabase.db";
        private const string connectionString = $"Data Source={dbPath}";

        static void Main(string[] args)
        {
            SetupDatabase();
            Console.Write("Введи username: ");
            string input = Console.ReadLine();
            SafeSearch(input);
        }

        private static void SetupDatabase()
        {
            using (var connection = new SqliteConnection(connectionString))
            {
                connection.Open();

                var createTableCmd = @"
                    CREATE TABLE IF NOT EXISTS Users (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        Username TEXT NOT NULL,
                        Salary REAL
                    );
                ";

                var insertCmd = @"
                    INSERT INTO Users (Username, Salary)
                    SELECT 'Admin', 9999.00
                    WHERE NOT EXISTS (SELECT 1 FROM Users WHERE Username = 'Admin');

                    INSERT INTO Users (Username, Salary)
                    SELECT 'Student', 500.00
                    WHERE NOT EXISTS (SELECT 1 FROM Users WHERE Username = 'Student');

                    INSERT INTO Users (Username, Salary)
                    SELECT 'Teacher', 2000.00
                    WHERE NOT EXISTS (SELECT 1 FROM Users WHERE Username = 'Teacher');
                ";

                using (var cmd = new SqliteCommand(createTableCmd, connection))
                {
                    cmd.ExecuteNonQuery();
                }

                using (var cmd = new SqliteCommand(insertCmd, connection))
                {
                    cmd.ExecuteNonQuery();
                }

                Console.WriteLine("База даних готова");
            }
        }

        private static void SafeSearch(string input)
        {
            using (var connection = new SqliteConnection(connectionString))
            {
                connection.Open();

                string sqlite = "SELECT Id, Username, Salary FROM Users WHERE Username = @nameParam";

                using (var command = new SqliteCommand(sqlite, connection))
                {
                    command.Parameters.Add(new SqliteParameter("@nameParam", input));

                    using (SqliteDataReader reader = command.ExecuteReader())
                    {
                        if(reader.HasRows)
                        {
                            while (reader.Read())
                            {
                                int id = reader.GetInt32(0);
                                string name = reader.GetString(1);
                                double salary = reader.GetDouble(2);

                                Console.WriteLine($"User: {id} | {name} | Salary: {salary}$");
                            }
                        }
                        else
                        {
                            Console.WriteLine("User not found.");
                        }
                    }
                }
            }
        }
    }
}
