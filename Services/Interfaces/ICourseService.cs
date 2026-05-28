using ASPFinalProject.DTOs;

namespace ASPFinalProject.Services.Interfaces
{
    /// <summary>
    /// Defines business logic contracts and validation rules governing educational course management, 
    /// instructor scoping data lookups, and curriculum publishing pipelines.
    /// </summary>
    public interface ICourseService
    {
        /// <summary>
        /// Synchronously compiles and retrieves all courses assigned strictly to a specific teacher profile map.
        /// </summary>
        /// <param name="teacherId">The unique tracking identifier (Guid) of the targeted instructor.</param>
        /// <returns>A collection of read-optimized <see cref="CourseDTO"/> models mapping the instructor's catalog items.</returns>
        IEnumerable<CourseDTO> GetCoursesByTeacher(Guid teacherId);

        /// <summary>
        /// Synchronously compiles and retrieves all globally active courses available for student discovery.
        /// </summary>
        /// <returns>A collection of read-optimized <see cref="CourseDTO"/> models available for registration.</returns>
        IEnumerable<CourseDTO> GetActiveCourses();

        /// <summary>
        /// Fetches a validation-ready course data transfer object for modification workflows, verifying ownership boundaries.
        /// </summary>
        /// <param name="courseId">The unique identifier of the course module requiring evaluation.</param>
        /// <param name="teacherId">The identifier of the active instructor to validate editing ownership privileges.</param>
        /// <returns>The populated <see cref="CourseCreateEditDTO"/> data contract if ownership is valid; otherwise, null.</returns>
        CourseCreateEditDTO? GetCourseForEdit(Guid courseId, Guid teacherId);

        /// <summary>
        /// Instantiates, sanitizes parameters, and persists a newly constructed learning program under the instructor's profile map.
        /// </summary>
        /// <param name="dto">The input data transfer contract mapping form fields like title and descriptive contents.</param>
        /// <param name="teacherId">The unique tracking identifier of the creating instructor to assign record ownership.</param>
        void CreateCourse(CourseCreateEditDTO dto, Guid teacherId);

        /// <summary>
        /// Updates an existing course entry with fresh field data after verifying strict ownership parameters.
        /// </summary>
        /// <param name="dto">The updated data transfer contract carrying modified properties and target identity keys.</param>
        /// <param name="teacherId">The validation identifier of the instructor to prevent unauthorized cross-profile tampering.</param>
        /// <returns>True if the update was successfully validated and persisted; false if the record was missing or access was unauthorized.</returns>
        bool UpdateCourse(CourseCreateEditDTO dto, Guid teacherId);

        /// <summary>
        /// Permanently removes an educational course from system storage along with its cascading dependencies.
        /// </summary>
        /// <param name="courseId">The unique tracking identifier of the curriculum module targeting removal.</param>
        /// <param name="teacherId">The validation identifier of the requesting instructor to enforce security boundaries.</param>
        /// <returns>True if the target entity was safely authenticated and removed; false if the index was missing or access was restricted.</returns>
        bool DeleteCourse(Guid courseId, Guid teacherId);
    }
}