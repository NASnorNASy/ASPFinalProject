using ASPFinalProject.Models;
using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography;
using System.Text;

namespace ASPFinalProject.Data
{
    /// <summary>
    /// The central database context for the application.
    /// Orchestrates connectivity, registers relational database tables, manages constraints, and populates baseline seed entries.
    /// </summary>
    public class ApplicationDbContext : DbContext
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ApplicationDbContext"/> class with the specified initialization options.
        /// </summary>
        /// <param name="options">The setup options utilized to configure provider tracking strings or operational behavior indicators.</param>
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

        /// <summary>
        /// Gets or sets the database set mapping profile entity structures for system users.
        /// </summary>
        public DbSet<ApplicationUser> Users { get; set; }

        /// <summary>
        /// Gets or sets the database set mapping physical record blocks for structural training courses.
        /// </summary>
        public DbSet<Course> Courses { get; set; }

        /// <summary>
        /// Gets or sets the database set managing persistent index data rows for student registration submissions.
        /// </summary>
        public DbSet<EnrollmentRequest> EnrollmentRequests { get; set; }

        /// <summary>
        /// Generates a hexadecimal string signature for account security parameters using a custom SHA-256 algorithm loop.
        /// </summary>
        /// <param name="pass">The cleartext input string requiring secure hashing transformations.</param>
        /// <returns>A securely formatted cryptographic hexadecimal text sequence.</returns>
        private string HashPassword(string pass)
        {
            using (SHA256 hasher = SHA256.Create())
            {
                byte[] bytes = hasher.ComputeHash(Encoding.UTF8.GetBytes(pass));
                StringBuilder builder = new StringBuilder();
                foreach (var elem in bytes)
                {
                    builder.Append(elem.ToString("x2"));
                }
                return builder.ToString();
            }
        }

        /// <summary>
        /// Configures database table relationships, enforces column uniqueness rules, and injects default identity metrics via Fluent API constraints.
        /// </summary>
        /// <param name="modelBuilder">The relational mapping architect component used to establish structural layout guidelines.</param>
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // =========================================================================
            // ApplicationUser Constraints Configuration
            // =========================================================================
            modelBuilder.Entity<ApplicationUser>(entity =>
            {
                entity.HasKey(u => u.Id);
                entity.HasIndex(u => u.Email).IsUnique();
            });

            // =========================================================================
            // Course Relations Configuration
            // =========================================================================
            modelBuilder.Entity<Course>(entity =>
            {
                entity.HasKey(c => c.Id);

                entity.HasOne(c => c.Teacher)
                      .WithMany(u => u.TaughtCourses)
                      .HasForeignKey(c => c.TeacherId)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            // =========================================================================
            // EnrollmentRequest Cascades and Links Configuration
            // =========================================================================
            modelBuilder.Entity<EnrollmentRequest>(entity =>
            {
                entity.HasKey(er => er.Id);

                entity.HasOne(er => er.Student)
                      .WithMany(u => u.EnrollmentRequests)
                      .HasForeignKey(er => er.StudentId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(er => er.Course)
                      .WithMany(c => c.EnrollmentRequests)
                      .HasForeignKey(er => er.CourseId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            // =========================================================================
            // Static Initial System Seed Profiles Configuration
            // =========================================================================
            var adminId = Guid.Parse("1a2b3c4d-5e6f-7a8b-9c0d-1e2f3a4b5c6d");
            var teacherId = Guid.Parse("2b3c4d5e-6f7a-8b9c-0d1e-2f3a4b5c6d7e");
            var studentId = Guid.Parse("3c4d5e6f-7a8b-9c0d-1e2f-3a4b5c6d7e8f");

            modelBuilder.Entity<ApplicationUser>().HasData(
                new ApplicationUser
                {
                    Id = adminId,
                    FirstName = "System",
                    LastName = "Admin",
                    Email = "admin@project.com",
                    PasswordHash = HashPassword("Admin123!"),
                    Role = UserRole.Admin,
                    RegistrationDate = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc)
                },
                new ApplicationUser
                {
                    Id = teacherId,
                    FirstName = "John",
                    LastName = "Doe",
                    Email = "teacher@project.com",
                    PasswordHash = HashPassword("Teacher123!"),
                    Role = UserRole.Teacher,
                    RegistrationDate = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc)
                },
                new ApplicationUser
                {
                    Id = studentId,
                    FirstName = "Alice",
                    LastName = "Smith",
                    Email = "student@project.com",
                    PasswordHash = HashPassword("Student123!"),
                    Role = UserRole.Student,
                    RegistrationDate = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc)
                }
            );
        }
    }
}

//dotnet add package Microsoft.EntityFrameworkCore.SqlServer
//dotnet add package Microsoft.EntityFrameworkCore.Tools
//dotnet add package Microsoft.EntityFrameworkCore.Design
//dotnet tool install --global dotnet-ef
//dotnet ef migrations add InitialCreate
//dotnet ef database update