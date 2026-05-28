namespace ASPFinalProject.DTOs
{
    /// <summary>
    /// Data Transfer Object used for reading and displaying course information.
    /// Decouples the core database entity from the presentation layer to securely transmit data.
    /// </summary>
    public class CourseDTO
    {
        /// <summary>
        /// Gets or sets the unique tracking identifier for the course.
        /// </summary>
        public Guid Id { get; set; }

        /// <summary>
        /// Gets or sets the title or name of the educational course.
        /// </summary>
        public string Title { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the descriptive content outline or syllabus overview of the course.
        /// </summary>
        public string Description { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the exact timestamp indicating when this module was published.
        /// </summary>
        public DateTime CreatedAt { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the course is currently active and open for registration.
        /// </summary>
        public bool IsActive { get; set; }

        /// <summary>
        /// Gets or sets the full synthesized name of the assigned course instructor.
        /// </summary>
        public string TeacherName { get; set; } = string.Empty;
    }
}