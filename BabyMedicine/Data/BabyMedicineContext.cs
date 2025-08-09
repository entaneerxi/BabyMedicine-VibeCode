using BabyMedicine.Models;
using Microsoft.EntityFrameworkCore;

namespace BabyMedicine.Data
{
    public class BabyMedicineContext : DbContext
    {
        public BabyMedicineContext(DbContextOptions<BabyMedicineContext> options)
            : base(options)
        {
        }

        public DbSet<TemperatureRecord> TemperatureRecords { get; set; } = null!;
        public DbSet<MedicineRecord> MedicineRecords { get; set; } = null!;
        
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Configure default values or additional properties
            modelBuilder.Entity<TemperatureRecord>()
                .Property(t => t.RecordedAt)
                .HasDefaultValueSql("GETDATE()");

            modelBuilder.Entity<MedicineRecord>()
                .Property(m => m.AdministeredAt)
                .HasDefaultValueSql("GETDATE()");
                
            // Ignore the computed property when creating the database schema
            modelBuilder.Entity<MedicineRecord>()
                .Ignore(m => m.EffectiveUntil);
        }
    }
}