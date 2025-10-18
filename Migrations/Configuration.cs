using System.Data.Entity.Migrations;

namespace library_project.Migrations
{
    internal sealed class Configuration : DbMigrationsConfiguration<library_project.Data.AppDbContext>
    {
        public Configuration()
        {
            AutomaticMigrationsEnabled = false;
            // If you want automatic data loss during dev, set true (not recommended)
            // AutomaticMigrationDataLossAllowed = true;
        }

        protected override void Seed(library_project.Data.AppDbContext context)
        {
            // Seed is optional since we have DbInitializer. But you can add seed data here.
        }
    }
}
