using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ASPFinalProject.Models
{
    /// <summary>
    /// Represents an educational course entity within the system.
    /// Stores core course details, structural status flags, and relational navigation parameters.
    /// </summary>
    public class Course
    {
        /// <summary>
        /// Gets or sets the unique tracking identifier for the course.
        /// </summary>
        [Key]
        public Guid Id { get; set; }

        /// <summary>
        /// Gets or sets the name or title of the educational course.
        /// </summary>
        [Required(ErrorMessage = "Назва курсу є обов'язковою")]
        [StringLength(100, ErrorMessage = "Назва не повинна перевищувати 100 символів")]
        public string Title { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the detailed curriculum description or syllabus summary.
        /// </summary>
        [Required(ErrorMessage = "Опис курсу є обов'язковим")]
        [StringLength(1000, ErrorMessage = "Опис не повинен перевищувати 1000 символів")]
        public string Description { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the exact timestamp indicating when this module was initialized.
        /// </summary>
        [Required]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        /// <summary>
        /// Gets or sets a value indicating whether the course is open for student enrollment discovery.
        /// </summary>
        public bool IsActive { get; set; } = true;

        /// <summary>
        /// Gets or sets the foreign key identifier mapping to the assigned instructor account.
        /// </summary>
        [Required]
        public Guid TeacherId { get; set; }

        /// <summary>
        /// Gets or sets the virtual navigation properties linking back to the designated teacher entity.
        /// </summary>
        [ForeignKey("TeacherId")]
        public virtual ApplicationUser Teacher { get; set; } = null!;

        /// <summary>
        /// Gets or sets the virtual tracking collection of enrollment application submissions compiled for this curriculum.
        /// </summary>
        public virtual ICollection<EnrollmentRequest> EnrollmentRequests { get; set; } = new List<EnrollmentRequest>();
    }
}