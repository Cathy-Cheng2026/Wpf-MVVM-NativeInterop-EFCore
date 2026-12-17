using System;
using System.Collections.Generic;
using System.Text;
using System.IO;
using Microsoft.EntityFrameworkCore;
using WpfApp_CSharp.Desktop.Interop;

namespace WpfApp_CSharp.Desktop.Data
{
    // 1. Entity class (maps to the "SimulationRecords" database table)
    public class SimulationRecord
    {
        public int Id { get; set; }
        public DateTime RunDate { get; set; }
        public int Iterations { get; set; }
        public double PeakStress { get; set; }
        public double FinalTemperature { get; set; }
    }

    // 2. EF Core DbContext (Unit of Work / Database Session)
    public class SimulationDbContext : DbContext
    {
        public DbSet<SimulationRecord> SimulationRecords => Set<SimulationRecord>();

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            // Creates a local SQLite database file right in your app folder
            string dbPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "simulations.db");
            optionsBuilder.UseSqlite($"Data Source={dbPath}");
        }

        // Delete a single simulation record by its ID
        public static async Task DeleteRecordAsync(int id)
        {
            using var db = new SimulationDbContext();
            await db.SimulationRecords
                .Where(r => r.Id == id)
                .ExecuteDeleteAsync();
            // Reset SQLite's autoincrement counter to the highest remaining ID
            await db.Database.ExecuteSqlRawAsync(
                "UPDATE sqlite_sequence SET seq = COALESCE((SELECT MAX(Id) FROM SimulationRecords), 0) WHERE name = 'SimulationRecords';");

        }

        // Bulk delete records up to a given ID (e.g., IDs 1 through 6)
        public static async Task DeleteRecordsUpToIdAsync(int maxId)
        {
            using var db = new SimulationDbContext();
            await db.SimulationRecords
                .Where(r => r.Id <= maxId)
                .ExecuteDeleteAsync();
        }
    }

}
