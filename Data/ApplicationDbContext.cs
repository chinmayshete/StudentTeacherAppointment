using Microsoft.EntityFrameworkCore;
using StudentTeacherAppointment.Models;

namespace StudentTeacherAppointment.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

        // Data-first: if you scaffold from an existing DB, the scaffolder will generate these classes and this context.
        // For development, you may use migrations.

        public DbSet<User> Users { get; set; }
        public DbSet<Teacher> Teachers { get; set; }
        public DbSet<Student> Students { get; set; }
        public DbSet<TeacherAvailability> TeacherAvailabilities { get; set; }
        public DbSet<Appointment> Appointments { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<User>().HasIndex(u => u.Email).IsUnique();

            modelBuilder.Entity<Teacher>().HasOne(t => t.User).WithOne().HasForeignKey<Teacher>(t => t.UserId);
            modelBuilder.Entity<Student>().HasOne(s => s.User).WithOne().HasForeignKey<Student>(s => s.UserId);

            // small seed for roles (optional)
            //modelBuilder.Entity<User>().HasData(
            //    new User { UserId = 1, Email = "admin@example.com", PasswordHash = BCrypt.Net.BCrypt.HashPassword("Admin@123"), Role = "Admin" }
            //);

            modelBuilder.Entity<User>().HasData(new User{
                UserId = 1,
                Email = "admin@example.com",
                PasswordHash = "$2a$11$XMbtvXmzG8NqUEPAqmSAL.T8Y.tIZwsyTs005hSSuNRJkswvMwHYa",
                Role = "Admin"
            });

        }
    }
}