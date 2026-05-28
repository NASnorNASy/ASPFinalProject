using ASPFinalProject.Models;
using ASPFinalProject.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace ASPFinalProject.Areas.Teacher.Controllers
{
    /// <summary>
    /// Governs the evaluation of incoming student registration applications within the Teacher Area.
    /// Access is strictly secured to authenticated individuals possessing the 'Teacher' role claim.
    /// </summary>
    [Area("Teacher")]
    [Authorize(Roles = "Teacher")]
    public class RequestController : Controller
    {
        private readonly IEnrollmentService _enrollmentService;

        /// <summary>
        /// Initializes a new instance of the <see cref="RequestController"/> class.
        /// </summary>
        /// <param name="enrollmentService">The central business service layer governing application workflows.</param>
        public RequestController(IEnrollmentService enrollmentService)
        {
            _enrollmentService = enrollmentService;
        }

        /// <summary>
        /// Extracts the unique tracking identifier (Guid) of the authenticated instructor from the active cookie claim context.
        /// </summary>
        /// <returns>A valid user <see cref="Guid"/> on success; otherwise, <see cref="Guid.Empty"/> if claims match failure conditions.</returns>
        private Guid GetCurrentUserId()
        {
            var idString = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            return Guid.TryParse(idString, out Guid userId) ? userId : Guid.Empty;
        }

        /// <summary>
        /// Compiles and displays a filtered overview list of incoming student enrollment applications targeting courses owned by this instructor.
        /// GET: /Teacher/Request/Index
        /// </summary>
        /// <returns>The index dashboard view displaying structured student submission records.</returns>
        [HttpGet]
        public IActionResult Index()
        {
            var teacherId = GetCurrentUserId();

            var allRequests = _enrollmentService.GetAllRequests();

            // Filter system applications to compile rows mapping strictly to this instructor's profile scope
            var teacherRequests = allRequests
                .Where(r => r.Course != null && r.Course.TeacherId == teacherId)
                .OrderBy(r => r.Status) // Keeps Pending on top
                .ThenByDescending(r => r.RequestDate)
                .ToList();

            return View(teacherRequests);
        }

        /// <summary>
        /// Approves a student's pending course enrollment request after executing cross-profile tampering safety validations.
        /// POST: /Teacher/Request/Approve/{id}
        /// </summary>
        /// <param name="id">The unique tracking identifier of the target enrollment request row.</param>
        /// <returns>A redirect action to the Index view, or a HTTP 404 NotFound error response if validation parameters fail.</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Approve(Guid id)
        {
            var teacherId = GetCurrentUserId();
            var allRequests = _enrollmentService.GetAllRequests();

            // Security verification: Ensure the target request belongs to a curriculum owned by this specific teacher
            var request = allRequests.FirstOrDefault(r => r.Id == id && r.Course.TeacherId == teacherId);
            if (request == null)
            {
                return NotFound();
            }

            _enrollmentService.ReviewRequest(id, RequestStatus.Approved, "Схвалено викладачем.");

            TempData["SuccessMessage"] = "Заявку успішно схвалено!";
            return RedirectToAction("Index");
        }

        /// <summary>
        /// Rejects a student's pending course enrollment request with custom optional feedback notes after executing safety checks.
        /// POST: /Teacher/Request/Reject/{id}
        /// </summary>
        /// <param name="id">The unique tracking identifier of the target enrollment request row.</param>
        /// <param name="comment">The explanatory feedback text tracking reasons for the application refusal.</param>
        /// <returns>A redirect action to the Index view, or a HTTP 404 NotFound error response if resource ownership validation fails.</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Reject(Guid id, string comment)
        {
            var teacherId = GetCurrentUserId();
            var allRequests = _enrollmentService.GetAllRequests();

            // Security verification: Ensure the target request belongs to a curriculum owned by this specific teacher
            var request = allRequests.FirstOrDefault(r => r.Id == id && r.Course.TeacherId == teacherId);
            if (request == null)
            {
                return NotFound();
            }

            string finalComment = string.IsNullOrWhiteSpace(comment) ? "Відхилено викладачем." : comment.Trim();

            _enrollmentService.ReviewRequest(id, RequestStatus.Rejected, finalComment);

            TempData["SuccessMessage"] = "Заявку відхилено.";
            return RedirectToAction("Index");
        }
    }
}