using System;
using System.Linq;

namespace library_project
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Starting library-project...");

            // Ensure DB created and seed data
            using (var ctx = new Data.AppDbContext())
            {
                Data.DbInitializer.Initialize(ctx);

                var usersCount = ctx.Users.Count();
                var projectsCount = ctx.Projects.Count();
                var tasksCount = ctx.Tasks.Count();
                var tagsCount = ctx.Tags.Count();

                Console.WriteLine($"Users: {usersCount}, Projects: {projectsCount}, Tasks: {tasksCount}, Tags: {tagsCount}");

                // show one project with related data
                var p = ctx.Projects.Include("Owner").Include("Tasks").Include("Tags").FirstOrDefault();
                if (p != null)
                {
                    Console.WriteLine($"Project: {p.Title} (Owner: {p.Owner?.FullName})");
                    Console.WriteLine(" Tags: " + string.Join(", ", p.Tags.Select(t => t.Name)));
                    Console.WriteLine(" Tasks: " + string.Join(" | ", p.Tasks.Select(t => $"{t.Title} [{t.Priority}]")));
                }
            }

            Console.WriteLine("Done. Press Enter to exit.");
            Console.ReadLine();
        }
    }
}
