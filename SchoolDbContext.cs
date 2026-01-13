using Microsoft.EntityFrameworkCore;

public class SchoolDbContext : DbContext
{
    public DbSet<School> Schools { get; set; }
    public DbSet<Student> Students { get; set; }
    protected override void OnConfiguring(DbContextOptionsBuilder options)
    {
        // Use SQLite file database by default for easier setup during development
        options.UseSqlite("Data Source=SchoolManagement.db");
    }

    // Configure table names, column names and constraints (unique, required, relations)
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<School>(entity =>
        {
            entity.ToTable("schools");
            entity.HasKey(e => e.Id);
            entity.HasIndex(e => e.Name).IsUnique();
            entity.Property(e => e.Name).IsRequired().HasColumnName("name");
            entity.Property(e => e.Principal).IsRequired().HasColumnName("principal");
            entity.Property(e => e.Address).IsRequired().HasColumnName("address");
            entity.Property(e => e.CreatedAt).HasColumnName("created_at");
            entity.Property(e => e.UpdatedAt).HasColumnName("updated_at");
        });

        modelBuilder.Entity<Student>(entity =>
        {
            entity.ToTable("students");
            entity.HasKey(e => e.Id);
            entity.HasIndex(e => e.StudentCode).IsUnique();
            entity.HasIndex(e => e.Email).IsUnique();
            entity.Property(e => e.SchoolId).HasColumnName("school_id").IsRequired();
            entity.HasOne(e => e.School).WithMany().HasForeignKey(e => e.SchoolId).OnDelete(DeleteBehavior.Cascade);
            entity.Property(e => e.FullName).HasColumnName("full_name").IsRequired().HasMaxLength(100);
            entity.Property(e => e.StudentCode).HasColumnName("student_id").IsRequired().HasMaxLength(20);
            entity.Property(e => e.Email).HasColumnName("email").IsRequired();
            entity.Property(e => e.Phone).HasColumnName("phone");
            entity.Property(e => e.CreatedAt).HasColumnName("created_at");
            entity.Property(e => e.UpdatedAt).HasColumnName("updated_at");
        });
    }
}
