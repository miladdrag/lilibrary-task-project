using System.Data.Entity;
using library_project.Models;
using System.Data.Entity.ModelConfiguration.Conventions;

namespace library_project.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext() : base("DefaultConnection")
        {
            // Optionally: Database.SetInitializer(new CreateDatabaseIfNotExists<AppDbContext>());
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Project> Projects { get; set; }
        public DbSet<TaskItem> Tasks { get; set; }
        public DbSet<Tag> Tags { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            // prevent pluralizing table names (optional)
            modelBuilder.Conventions.Remove<PluralizingTableNameConvention>();

            // Project <-> Tag many-to-many table
            modelBuilder.Entity<Project>()
                .HasMany(p => p.Tags)
                .WithMany(t => t.Projects)
                .Map(m =>
                {
                    m.ToTable("ProjectTag");
                    m.MapLeftKey("ProjectId");
                    m.MapRightKey("TagId");
                });

            // User -> Projects (one-to-many)
            modelBuilder.Entity<Project>()
                .HasRequired(p => p.Owner)
                .WithMany(u => u.Projects)
                .HasForeignKey(p => p.OwnerId)
                .WillCascadeOnDelete(true);

            // Project -> Tasks (one-to-many)
            modelBuilder.Entity<TaskItem>()
                .HasRequired(t => t.Project)
                .WithMany(p => p.Tasks)
                .HasForeignKey(t => t.ProjectId)
                .WillCascadeOnDelete(true);
        }
    }
}
