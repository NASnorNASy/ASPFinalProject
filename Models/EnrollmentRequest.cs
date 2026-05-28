using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ASPFinalProject.Models
{
    /// <summary>
    /// Specifies the processing and review state of a student's enrollment request.
    /// </summary>
    public enum RequestStatus
    {
        /// <summary>The submission has been received and is awaiting evaluation by the instructor.</summary>
        Pending,
        /// <summary>The application was accepted, granting the student active access to the course material.</summary>
        Approved,
        /// <summary>The request was declined by the instructor or system administrator.</summary>
        Rejected
    }

    /// <summary>
    /// Represents a student's application submission to join a specific educational course.
    /// Maps relational linkages and preserves tracking metadata such as submission timelines, status values, and custom feedback.
    /// </summary>
    public class EnrollmentRequest
    {
        /// <summary>
        /// Gets or sets the primary tracking unique identifier for the enrollment request (Guid).
        /// </summary>
        [Key]
        public Guid Id { get; set; }

        /// <summary>
        /// Gets or sets the foreign key identifier referencing the applicant student's account profile index.
        /// </summary>
        [Required]
        public Guid StudentId { get; set; }

        /// <summary>
        /// Gets or sets the virtual navigation properties pointing back to the designated student entity context.
        /// </summary>
        [ForeignKey("StudentId")]
        public virtual ApplicationUser Student { get; set; } = null!;

        /// <summary>
        /// Gets or sets the foreign key identifier mapping directly to the targeted educational course curriculum.
        /// </summary>
        [Required]
        public Guid CourseId { get; set; }

        /// <summary>
        /// Gets or sets the virtual navigation properties linking directly to the selected target course module data.
        /// </summary>
        [ForeignKey("CourseId")]
        public virtual Course Course { get; set; } = null!;

        /// <summary>
        /// Gets or sets the exact timestamp indicating when the student submitted this course registration request.
        /// </summary>
        [Required]
        public DateTime RequestDate { get; set; } = DateTime.UtcNow;

        /// <summary>
        /// Gets or sets the current authorization processing status assigned to this specific application request entry.
        /// </summary>
        [Required]
        public RequestStatus Status { get; set; } = RequestStatus.Pending;

        /// <summary>
        /// Gets or sets the optional administrative comment or explanatory review feedback provided by the course instructor.
        /// </summary>
        [StringLength(250, ErrorMessage = "Коментар не може бути довшим за 250 символів")]
        public string AdminComment { get; set; } = string.Empty;
    }
}