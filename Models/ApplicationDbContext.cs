using System.Data.Entity;
using System.Data.Entity.ModelConfiguration.Conventions;

namespace WebApplication1.Models
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext() : base("DefaultConnection")
        {
        }

        // DbSet properties represent database tables
        public DbSet<UniversityCampus> UniversityCampuses { get; set; }
        public DbSet<Student> Students { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            // Remove pluralizing table name convention
            modelBuilder.Conventions.Remove<PluralizingTableNameConvention>();

            // Configure the one-to-many relationship
            modelBuilder.Entity<Student>()
                .HasRequired(s => s.Campus)          // Student requires a Campus
                .WithMany(c => c.Students)           // Campus has many Students
                .HasForeignKey(s => s.CampusID)      // Foreign key is CampusID
                .WillCascadeOnDelete(true);          // Delete students when campus is deleted
        }
    }
}