using System;

public class Program
{
    public static void Main()
    {
        Console.WriteLine("Starting SchoolManagement...");

        using (var context = new SchoolDbContext())
        {
            context.Database.EnsureCreated();
            DataSeeder.Seed(context);

            Console.WriteLine("Database created successfully!");

            // Run interactive student management console
            StudentApp.Run();
        }
    }
}
