using ASPFinalProject.Data;
using ASPFinalProject.Models;
using ASPFinalProject.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ASPFinalProject.Services
{
    /// <summary>
    /// Executes core domain logic dealing with system applications, tracking statuses,
    /// duplicate submission filters, and student registration request processing rules.
    /// </summary>
    public class EnrollmentService : IEnrollmentService
    {
        private readonly ApplicationDbContext _context;

        /// <summary>
        /// Initializes a new instance of the <see cref="EnrollmentService"/> class.
        /// </summary>
        /// <param name="context">The primary framework database data context pointer.</param>
        public EnrollmentService(ApplicationDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Generates a fresh, pending course enrollment request for a student after verifying single-submission business constraints.
        /// </summary>
        /// <param name="studentId">The unique tracking identifier (Guid) of the student deploying the application.</param>
        /// <param name="courseId">The unique tracking identifier (Guid) of the target educational course.</param>
        /// <returns>
        /// A tuple structure detailing execution parameters:
        /// <list type="bullet">
        ///   <item><description><c>Success</c>: Set to true if the request parameters passed duplication filters and saved cleanly; false otherwise.</description></item>
        ///   <item><description><c>Message</c>: A descriptive validation feedback string capturing error logs or success notes for user feedback blocks.</description></item>
        /// </list>
        /// </returns>
        public (bool Success, string Message) SubmitRequest(Guid studentId, Guid courseId)
        {
            var course = _context.Courses.Find(courseId);
            if (course == null || !course.IsActive)
            {
                return (false, "Обраний курс недоступний або закритий.");
            }

            bool alreadyApplied = _context.EnrollmentRequests
                .Any(er => er.StudentId == studentId && er.CourseId == courseId);

            if (alreadyApplied)
            {
                return (false, "Ви вже подали заявку на цей курс.");
            }

            var newRequest = new EnrollmentRequest
            {
                Id = Guid.NewGuid(),
                StudentId = studentId,
                CourseId = courseId,
                RequestDate = DateTime.UtcNow,
                Status = RequestStatus.Pending,
                AdminComment = string.Empty
            };

            _context.EnrollmentRequests.Add(newRequest);
            _context.SaveChanges();
            return (true, "Заявку успішно надіслано.");
        }

        /// <summary>
        /// Compiles a status tracking reference index dictionary mapping submitted application states for a specific student profile.
        /// </summary>
        /// <param name="studentId">The unique tracking identifier of the requesting student user.</param>
        /// <returns>A dictionary index mapping target <see cref="Guid"/> course keys directly to their active processing <see cref="RequestStatus"/> tokens.</returns>
        public Dictionary<Guid, RequestStatus> GetStudentRequestStatuses(Guid studentId)
        {
            return _context.EnrollmentRequests
                .Where(er => er.StudentId == studentId)
                .ToDictionary(er => er.CourseId, er => er.Status);
        }

        /// <summary>
        /// Synchronously compiles and retrieves all enrollment applications submitted across the system database environment.
        /// </summary>
        /// <returns>A collection of full domain <see cref="EnrollmentRequest"/> records along with their preloaded relationship entity structures.</returns>
        public IEnumerable<EnrollmentRequest> GetAllRequests()
        {
            return _context.EnrollmentRequests
                .Include(er => er.Course)
                .Include(er => er.Student)
                .OrderByDescending(er => er.RequestDate)
                .ToList();
        }

        /// <summary>
        /// Updates authorization state parameters and applies review notes to a target student application entry.
        /// </summary>
        /// <param name="requestId">The unique identifier of the target registration application requiring review.</param>
        /// <param name="newStatus">The incoming processing state (Approved or Rejected) to commit to the entry record.</param>
        /// <param name="comment">The explanatory feedback text tracking reasons for approval choices or cancellation parameters.</param>
        /// <returns>True if the request record was successfully identified, edited, and saved; false if the entity index was missing.</returns>
        public bool ReviewRequest(Guid requestId, RequestStatus newStatus, string comment)
        {
            var request = _context.EnrollmentRequests.Find(requestId);
            if (request == null) return false;

            request.Status = newStatus;
            request.AdminComment = comment?.Trim() ?? string.Empty;

            _context.SaveChanges();
            return true;
        }
    }
}