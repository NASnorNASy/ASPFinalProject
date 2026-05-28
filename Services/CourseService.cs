using ASPFinalProject.Data;
using ASPFinalProject.DTOs;
using ASPFinalProject.Models;
using ASPFinalProject.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ASPFinalProject.Services
{
    /// <summary>
    /// Executes core domain logic dealing with educational course tracking profiles,
    /// instructor scoping data lookups, and curriculum publishing pipelines.
    /// </summary>
    public class CourseService : ICourseService
    {
        private readonly ApplicationDbContext _context;

        /// <summary>
        /// Initializes a new instance of the <see cref="CourseService"/> class.
        /// </summary>
        /// <param name="context">The primary framework database data context pointer.</param>
        public CourseService(ApplicationDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Synchronously compiles and retrieves all courses assigned strictly to a specific teacher profile map.
        /// </summary>
        /// <param name="teacherId">The unique tracking identifier (Guid) of the targeted instructor.</param>
        /// <returns>A collection of read-optimized <see cref="CourseDTO"/> models mapping the instructor's catalog items.</returns>
        public IEnumerable<CourseDTO> GetCoursesByTeacher(Guid teacherId)
        {
            return _context.Courses
                .Where(c => c.TeacherId == teacherId)
                .OrderByDescending(c => c.CreatedAt)
                .Select(c => new CourseDTO
                {
                    Id = c.Id,
                    Title = c.Title,
                    Description = c.Description,
                    CreatedAt = c.CreatedAt,
                    IsActive = c.IsActive,
                    TeacherName = c.Teacher.FirstName + " " + c.Teacher.LastName
                })
                .ToList();
        }

        /// <summary>
        /// Synchronously compiles and retrieves all globally active courses available for student discovery.
        /// </summary>
        /// <returns>A collection of read-optimized <see cref="CourseDTO"/> models available for registration.</returns>
        public IEnumerable<CourseDTO> GetActiveCourses()
        {
            return _context.Courses
                .Include(c => c.Teacher)
                .Where(c => c.IsActive)
                .OrderByDescending(c => c.CreatedAt)
                .Select(c => new CourseDTO
                {
                    Id = c.Id,
                    Title = c.Title,
                    Description = c.Description,
                    CreatedAt = c.CreatedAt,
                    IsActive = c.IsActive,
                    TeacherName = c.Teacher.FirstName + " " + c.Teacher.LastName
                })
                .ToList();
        }

        /// <summary>
        /// Fetches a validation-ready course data transfer object for modification workflows, verifying ownership boundaries.
        /// </summary>
        /// <param name="courseId">The unique identifier of the course module requiring evaluation.</param>
        /// <param name="teacherId">The identifier of the active instructor to validate editing ownership privileges.</param>
        /// <returns>The populated <see cref="CourseCreateEditDTO"/> data contract if ownership is valid; otherwise, null.</returns>
        public CourseCreateEditDTO? GetCourseForEdit(Guid courseId, Guid teacherId)
        {
            var course = _context.Courses
                .FirstOrDefault(c => c.Id == courseId && c.TeacherId == teacherId);

            if (course == null) return null;

            return new CourseCreateEditDTO
            {
                Id = course.Id,
                Title = course.Title,
                Description = course.Description,
                IsActive = course.IsActive
            };
        }

        /// <summary>
        /// Instantiates, sanitizes parameters, and persists a newly constructed learning program under the instructor's profile map.
        /// </summary>
        /// <param name="dto">The input data transfer contract mapping form fields like title and descriptive contents.</param>
        /// <param name="teacherId">The unique tracking identifier of the creating instructor to assign record ownership.</param>
        public void CreateCourse(CourseCreateEditDTO dto, Guid teacherId)
        {
            var newCourse = new Course
            {
                Id = Guid.NewGuid(),
                Title = dto.Title.Trim(),
                Description = dto.Description.Trim(),
                IsActive = dto.IsActive,
                CreatedAt = DateTime.UtcNow,
                TeacherId = teacherId
            };

            _context.Courses.Add(newCourse);
            _context.SaveChanges();
        }

        /// <summary>
        /// Updates an existing course entry with fresh field data after verifying strict ownership parameters.
        /// </summary>
        /// <param name="dto">The updated data transfer contract carrying modified properties and target identity keys.</param>
        /// <param name="teacherId">The validation identifier of the instructor to prevent unauthorized cross-profile tampering.</param>
        /// <returns>True if the update was successfully validated and persisted; false if the record was missing or access was unauthorized.</returns>
        public bool UpdateCourse(CourseCreateEditDTO dto, Guid teacherId)
        {
            var existingCourse = _context.Courses
                .FirstOrDefault(c => c.Id == dto.Id && c.TeacherId == teacherId);

            if (existingCourse == null) return false;

            existingCourse.Title = dto.Title.Trim();
            existingCourse.Description = dto.Description.Trim();
            existingCourse.IsActive = dto.IsActive;

            _context.SaveChanges();
            return true;
        }

        /// <summary>
        /// Permanently removes an educational course from system storage along with its cascading dependencies.
        /// </summary>
        /// <param name="courseId">The unique tracking identifier of the curriculum module targeting removal.</param>
        /// <param name="teacherId">The validation identifier of the requesting instructor to enforce security boundaries.</param>
        /// <returns>True if the target entity was safely authenticated and removed; false if the index was missing or access was restricted.</returns>
        public bool DeleteCourse(Guid courseId, Guid teacherId)
        {
            var course = _context.Courses
                .FirstOrDefault(c => c.Id == courseId && c.TeacherId == teacherId);

            if (course == null) return false;

            _context.Courses.Remove(course);
            _context.SaveChanges();
            return true;
        }
    }
}