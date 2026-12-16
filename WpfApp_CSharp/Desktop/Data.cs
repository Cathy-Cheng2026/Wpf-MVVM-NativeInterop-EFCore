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
    }
}
