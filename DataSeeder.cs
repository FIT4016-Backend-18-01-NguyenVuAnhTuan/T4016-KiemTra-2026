public static class DataSeeder_Old
{
    public static void Seed(SchoolDbContext context)
    {
        if (!context.Schools.Any())
        {
            context.Schools.Add(new School
            {
                Name = "IT School",
                Principal = "Mr Smith",
                Address = "Hanoi"
            });
            context.SaveChanges();
        }
    }
}
