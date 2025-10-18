using System;
using System.Linq;
using library_project.Models;

namespace library_project.Data
{
    public static class DbInitializer
    {
        public static void Initialize(AppDbContext context)
        {
            // بررسی: آیا دیتابیس پره؟
            bool hasData = context.Users.Any();

            if (hasData)
            {
                Console.Write("Database already has data. Do you want to add new entries interactively? (y/n): ");
                string resp = Console.ReadLine()?.Trim().ToLower();
                if (resp != "y")
                {
                    Console.WriteLine("Skipping interactive entry.");
                    return;
                }
            }
            else
            {
                Console.WriteLine("=== First-time interactive data entry ===");
            }

            // --- USER ---
            Console.Write("\nEnter your full name: ");
            string fullName = Console.ReadLine();

            Console.Write("Enter your email: ");
            string email = Console.ReadLine();

            var user = new User
            {
                Id = Guid.NewGuid(),
                FullName = fullName,
                Email = email,
                Avatar = new byte[0],
                CreatedAt = DateTime.UtcNow,
                IsActive = true
            };

            // --- PROJECT ---
            Console.Write("\nProject title: ");
            string title = Console.ReadLine();

            Console.Write("Project description: ");
            string description = Console.ReadLine();

            Console.Write("Budget (decimal): ");
            decimal budget;
            while (!decimal.TryParse(Console.ReadLine(), out budget))
                Console.Write("Please enter a valid decimal: ");

            var project = new Project
            {
                Title = title,
                Description = description,
                Budget = budget,
                CreatedOn = DateTime.UtcNow,
                Owner = user
            };

            // --- TAGS ---
            Console.Write("Enter tags separated by commas: ");
            var tagsInput = Console.ReadLine();
            var tags = tagsInput.Split(',')
                                .Select(t => new Tag { Name = t.Trim() })
                                .Where(t => !string.IsNullOrEmpty(t.Name))
                                .ToList();
            foreach (var tag in tags)
                project.Tags.Add(tag);

            // --- TASKS ---
            Console.Write("How many tasks to add? ");
            int taskCount = int.Parse(Console.ReadLine() ?? "0");

            for (int i = 0; i < taskCount; i++)
            {
                Console.WriteLine($"--- Task {i + 1} ---");
                Console.Write("Title: ");
                string taskTitle = Console.ReadLine();

                Console.Write("Details: ");
                string details = Console.ReadLine();

                Console.Write("Estimated hours: ");
                decimal hours;
                while (!decimal.TryParse(Console.ReadLine(), out hours))
                    Console.Write("Please enter a valid decimal: ");

                Console.Write("Priority (Low, Medium, High): ");
                PriorityLevel priority;
                while (!Enum.TryParse(Console.ReadLine(), true, out priority))
                    Console.Write("Invalid. Enter Low, Medium, or High: ");

                var task = new TaskItem
                {
                    Title = taskTitle,
                    Details = details,
                    EstimatedHours = hours,
                    Priority = priority,
                    Done = false,
                    Project = project
                };

                context.Tasks.Add(task);
            }

            // ثبت همه در دیتابیس
            context.Users.Add(user);
            context.Projects.Add(project);
            foreach (var tag in tags)
                context.Tags.Add(tag);

            context.SaveChanges();

            // نمایش خلاصه بعد از ذخیره
            int usersCount = context.Users.Count();
            int projectsCount = context.Projects.Count();
            int tasksCount = context.Tasks.Count();
            int tagsCount = context.Tags.Count();

            Console.WriteLine($"\n✅ Data saved successfully!");
            Console.WriteLine($"Users: {usersCount}, Projects: {projectsCount}, Tasks: {tasksCount}, Tags: {tagsCount}");
        }
    }
}
