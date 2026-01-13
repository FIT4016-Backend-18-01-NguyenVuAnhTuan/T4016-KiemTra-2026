using System.Linq;
using System.Collections.Generic;

public static class DataSeeder
{
    // Seed 10 schools and 20 students if they do not exist
    public static void Seed(SchoolDbContext context)
    {
        if (!context.Schools.Any())
        {
            var schools = new List<School>();
            for (int i = 1; i <= 10; i++)
            {
                schools.Add(new School
                {
                    Name = $"School {i}",
                    Principal = $"Principal {i}",
                    Address = $"City {i}"
                });
            }
            context.Schools.AddRange(schools);
            context.SaveChanges();
        }

        if (!context.Students.Any())
        {
            var schoolsList = context.Schools.ToList();
            var students = new List<Student>();
            for (int i = 1; i <= 20; i++)
            {
                var school = schoolsList[(i - 1) % schoolsList.Count];
                students.Add(new Student
                {
                    SchoolId = school.Id,
                    FullName = $"Student {i}",
                    StudentCode = $"S{i:00000}",
                    Email = $"student{i}@example.com",
                    Phone = (i % 2 == 0) ? $"01234567{i % 10}" : null
                });
            }
            context.Students.AddRange(students);
            context.SaveChanges();
        }
    }
}
