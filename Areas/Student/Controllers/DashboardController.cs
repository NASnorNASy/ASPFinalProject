using ASPFinalProject.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace ASPFinalProject.Areas.Student.Controllers
{
    /// <summary>
    /// Handles course exploration, catalog discovery, and enrollment submission management within the isolated Student Area.
    /// Secured explicitly to authenticated individuals possessing the 'Student' role claim.
    /// </summary>
    [Area("Student")]
    [Authorize(Roles = "Student")]
    public class DashboardController : Controller
    {
        private readonly ICourseService _courseService;
        private readonly IEnrollmentService _enrollmentService;

        /// <summary>
        /// Initializes a new instance of the <see cref="DashboardController"/> class.
        /// </summary>
        /// <param name="courseService">The business layer service contract handling course tracking profiles.</param>
        /// <param name="enrollmentService">The central business service layer contract governing tracking application pipelines.</param>
        public DashboardController(ICourseService courseService, IEnrollmentService enrollmentService)
        {
            _courseService = courseService;
            _enrollmentService = enrollmentService;
        }

        /// <summary>
        /// Extracts the unique tracking identifier (Guid) of the authenticated student from the active identity claims context.
        /// </summary>
        /// <returns>A valid user <see cref="Guid"/> on success; otherwise, <see cref="Guid.Empty"/> if claims match failure conditions.</returns>
        private Guid GetCurrentUserId()
        {
            var idString = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            return Guid.TryParse(idString, out Guid userId) ? userId : Guid.Empty;
        }

        /// <summary>
        /// Compiles and displays a catalog dashboard listing all globally available active courses along with status indicators mapping the current student's registration states.
        /// GET: /Student/Dashboard/Index
        /// </summary>
        /// <returns>The discovery dashboard layout view populated with available course items and active enrollment filters.</returns>
        [HttpGet]
        public IActionResult Index()
        {
            var studentId = GetCurrentUserId();

            var activeCourses = _courseService.GetActiveCourses();

            var studentRequests = _enrollmentService.GetStudentRequestStatuses(studentId);

            ViewBag.StudentRequests = studentRequests;
            return View(activeCourses);
        }

        /// <summary>
        /// Submits a new course registration application request after passing duplicate checks and eligibility rule validations.
        /// POST: /Student/Dashboard/JoinCourse
        /// </summary>
        /// <param name="courseId">The unique tracking identifier (Guid) of the targeted educational course module.</param>
        /// <returns>A redirect to the Index discovery dashboard view accompanied by a success or error validation feedback message.</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult JoinCourse(Guid courseId)
        {
            var studentId = GetCurrentUserId();

            var result = _enrollmentService.SubmitRequest(studentId, courseId);

            if (!result.Success)
            {
                TempData["ErrorMessage"] = result.Message;
                return RedirectToAction("Index");
            }

            TempData["SuccessMessage"] = result.Message;
            return RedirectToAction("Index");
        }
    }
}