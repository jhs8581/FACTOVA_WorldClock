using System;
using System.Collections.Generic;
using System.IO;
using FACTOVA_WorldClock.Models;
using Microsoft.Data.Sqlite;

namespace FACTOVA_WorldClock.Services
{
    public class DatabaseService
    {
        private static readonly string DbPath = Path.Combine(
            AppDomain.CurrentDomain.BaseDirectory,
            "FACTOVA_WorldClock.db");

        private static DatabaseService? _instance;
        public static DatabaseService Instance => _instance ??= new DatabaseService();

        private DatabaseService()
        {
            InitializeDatabase();
        }

        private void InitializeDatabase()
        {
            using var connection = new SqliteConnection($"Data Source={DbPath}");
            connection.Open();

            var command = connection.CreateCommand();
            command.CommandText = @"
                CREATE TABLE IF NOT EXISTS Locations (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    LocationName TEXT NOT NULL,
                    UtcOffset REAL NOT NULL,
                    TimeZoneId TEXT,
                    IsEnabled INTEGER NOT NULL DEFAULT 1,
                    Region TEXT NOT NULL DEFAULT 'Asia'
                )";
            command.ExecuteNonQuery();

            var alterCommand = connection.CreateCommand();
            alterCommand.CommandText = @"
                SELECT COUNT(*) FROM pragma_table_info('Locations') WHERE name='Region'";
            var hasRegion = (long)alterCommand.ExecuteScalar()! > 0;

            if (!hasRegion)
            {
                var addColumnCommand = connection.CreateCommand();
                addColumnCommand.CommandText = "ALTER TABLE Locations ADD COLUMN Region TEXT NOT NULL DEFAULT 'Asia'";
                addColumnCommand.ExecuteNonQuery();
            }
        }

        public List<WorldClockLocation> LoadLocations()
        {
            var locations = new List<WorldClockLocation>();

            using var connection = new SqliteConnection($"Data Source={DbPath}");
            connection.Open();

            var command = connection.CreateCommand();
            command.CommandText = "SELECT Id, LocationName, UtcOffset, TimeZoneId, IsEnabled, Region FROM Locations ORDER BY Region, Id";

            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                locations.Add(new WorldClockLocation
                {
                    Id = reader.GetInt32(0),
                    LocationName = reader.GetString(1),
                    UtcOffset = reader.GetDouble(2),
                    TimeZoneId = reader.IsDBNull(3) ? null : reader.GetString(3),
                    IsEnabled = reader.GetInt32(4) == 1,
                    Region = reader.IsDBNull(5) ? "Asia" : reader.GetString(5)
                });
            }

            return locations;
        }

        public void SaveLocations(IEnumerable<WorldClockLocation> locations)
        {
            using var connection = new SqliteConnection($"Data Source={DbPath}");
            connection.Open();

            using var transaction = connection.BeginTransaction();

            try
            {
                foreach (var location in locations)
                {
                    if (location.Id == 0)
                    {
                        var insertCommand = connection.CreateCommand();
                        insertCommand.CommandText = @"
                            INSERT INTO Locations (LocationName, UtcOffset, TimeZoneId, IsEnabled, Region)
                            VALUES (@locationName, @utcOffset, @timeZoneId, @isEnabled, @region);
                            SELECT last_insert_rowid()";

                        insertCommand.Parameters.AddWithValue("@locationName", location.LocationName);
                        insertCommand.Parameters.AddWithValue("@utcOffset", location.UtcOffset);
                        insertCommand.Parameters.AddWithValue("@timeZoneId", (object?)location.TimeZoneId ?? DBNull.Value);
                        insertCommand.Parameters.AddWithValue("@isEnabled", location.IsEnabled ? 1 : 0);
                        insertCommand.Parameters.AddWithValue("@region", location.Region);

                        var id = (long)insertCommand.ExecuteScalar()!;
                        location.Id = (int)id;
                    }
                    else
                    {
                        var updateCommand = connection.CreateCommand();
                        updateCommand.CommandText = @"
                            UPDATE Locations
                            SET LocationName = @locationName,
                                UtcOffset = @utcOffset,
                                TimeZoneId = @timeZoneId,
                                IsEnabled = @isEnabled,
                                Region = @region
                            WHERE Id = @id";

                        updateCommand.Parameters.AddWithValue("@id", location.Id);
                        updateCommand.Parameters.AddWithValue("@locationName", location.LocationName);
                        updateCommand.Parameters.AddWithValue("@utcOffset", location.UtcOffset);
                        updateCommand.Parameters.AddWithValue("@timeZoneId", (object?)location.TimeZoneId ?? DBNull.Value);
                        updateCommand.Parameters.AddWithValue("@isEnabled", location.IsEnabled ? 1 : 0);
                        updateCommand.Parameters.AddWithValue("@region", location.Region);

                        updateCommand.ExecuteNonQuery();
                    }
                }

                var existingIdsCommand = connection.CreateCommand();
                existingIdsCommand.CommandText = "SELECT Id FROM Locations";
                var existingIds = new HashSet<int>();
                using (var reader = existingIdsCommand.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        existingIds.Add(reader.GetInt32(0));
                    }
                }

                var currentIds = new HashSet<int>();
                foreach (var location in locations)
                {
                    if (location.Id > 0)
                    {
                        currentIds.Add(location.Id);
                    }
                }

                foreach (var id in existingIds)
                {
                    if (!currentIds.Contains(id))
                    {
                        var deleteCommand = connection.CreateCommand();
                        deleteCommand.CommandText = "DELETE FROM Locations WHERE Id = @id";
                        deleteCommand.Parameters.AddWithValue("@id", id);
                        deleteCommand.ExecuteNonQuery();
                    }
                }

                transaction.Commit();
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }

        public void DeleteLocation(int id)
        {
            using var connection = new SqliteConnection($"Data Source={DbPath}");
            connection.Open();

            var command = connection.CreateCommand();
            command.CommandText = "DELETE FROM Locations WHERE Id = @id";
            command.Parameters.AddWithValue("@id", id);

            command.ExecuteNonQuery();
        }
    }
}
