using System.ComponentModel.DataAnnotations;

namespace ASPFinalProject.DTOs
{
    /// <summary>
    /// Data Transfer Object used for capturing validation-bound data during course creation and editing workflows.
    /// Shields underlying data schemas and binds directly to management forms.
    /// </summary>
    public class CourseCreateEditDTO
    {
        /// <summary>
        /// Gets or sets the unique tracking identifier for the course. 
        /// Remains empty or unassigned during creation workflows.
        /// </summary>
        public Guid Id { get; set; }

        /// <summary>
        /// Gets or sets the specific title intended for the educational course module.
        /// </summary>
        [Required(ErrorMessage = "Course title is highly mandatory.")]
        [StringLength(100, ErrorMessage = "Title length constraint: Maximum {1} characters.")]
        [Display(Name = "Course Title")]
        public string Title { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the thorough detailed overview or curriculum requirements for the course.
        /// </summary>
        [Required(ErrorMessage = "Course description cannot be left blank.")]
        [StringLength(1000, ErrorMessage = "Description constraint: Maximum {1} characters.")]
        [Display(Name = "Detailed Description")]
        public string Description { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets a value indicating whether the curriculum module is actively open for enrollment requests.
        /// </summary>
        [Display(Name = "Is Active / Open for registration")]
        public bool IsActive { get; set; } = true;
    }
}