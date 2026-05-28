using System.ComponentModel.DataAnnotations;

namespace ASPFinalProject.Models
{
    /// <summary>
    /// Specifies the systemic authorization role definitions clearance assigned to a user account profile.
    /// </summary>
    public enum UserRole
    {
        /// <summary>System administrator possessing full systemic operations CRUD clearances.</summary>
        Admin,
        /// <summary>Instructor credentials clearance with authority to compile, host, and manage educational courses.</summary>
        Teacher,
        /// <summary>Learner profile map permitted to explore active courses and deploy enrollment applications.</summary>
        Student
    }

    /// <summary>
    /// Represents the custom database domain user profile entity schema built using structural POCO tracking guidelines.
    /// Manages core identity markers, authorization boundaries, and tracking relation collections.
    /// </summary>
    public class ApplicationUser
    {
        /// <summary>
        /// Gets or sets the primary tracking unique identification baseline index key (Guid).
        /// </summary>
        [Key]
        public Guid Id { get; set; }

        /// <summary>
        /// Gets or sets the primary first name text parameter assigned to the user profile mapping context.
        /// </summary>
        [Required(ErrorMessage = "Ім'я є обов'язковим")]
        [StringLength(50, ErrorMessage = "Ім'я не може бути довшим за 50 символів")]
        public string FirstName { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the last name text string parameter assigned to the user profile mapping context.
        /// </summary>
        [Required(ErrorMessage = "Прізвище є обов'язковим")]
        [StringLength(50, ErrorMessage = "Прізвище не може бути довшим за 50 символів")]
        public string LastName { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the unique electronic message routing mail marker index used as systemic credential log keys.
        /// </summary>
        [Required(ErrorMessage = "Email є обов'язковим")]
        [EmailAddress(ErrorMessage = "Некоректний формат Email")]
        [StringLength(100, ErrorMessage = "Email не може бути довшим за 100 символів")]
        public string Email { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the cryptographic password verification signature string generated via SHA-256 formatting.
        /// </summary>
        [Required]
        public string PasswordHash { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the systemic user permissions configuration role assigned to this profile context.
        /// </summary>
        [Required]
        public UserRole Role { get; set; } = UserRole.Student;

        /// <summary>
        /// Gets or sets the explicit baseline timestamp tracing exactly when the profile account index was created.
        /// </summary>
        public DateTime RegistrationDate { get; set; } = DateTime.UtcNow;

        /// <summary>
        /// Gets or sets the virtual reference tracking collection containing educational courses led by this user.
        /// </summary>
        public virtual ICollection<Course> TaughtCourses { get; set; } = new List<Course>();

        /// <summary>
        /// Gets or sets the virtual reference tracking collection containing course enrollment request logs initiated by this student.
        /// </summary>
        public virtual ICollection<EnrollmentRequest> EnrollmentRequests { get; set; } = new List<EnrollmentRequest>();
    }
}