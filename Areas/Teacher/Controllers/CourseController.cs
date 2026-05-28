using ASPFinalProject.DTOs;
using ASPFinalProject.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace ASPFinalProject.Areas.Teacher.Controllers
{
    /// <summary>
    /// Governs isolated curriculum and educational course inventory workflows within the Teacher Area.
    /// Access is strictly secured to authenticated individuals possessing the 'Teacher' role claim.
    /// </summary>
    [Area("Teacher")]
    [Authorize(Roles = "Teacher")]
    public class CourseController : Controller
    {
        private readonly ICourseService _courseService;

        /// <summary>
        /// Initializes a new instance of the <see cref="CourseController"/> class.
        /// </summary>
        /// <param name="courseService">The business service layer contract governing course catalog operations.</param>
        public CourseController(ICourseService courseService)
        {
            _courseService = courseService;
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
        /// Compiles and displays a dashboard listing of all educational courses belonging strictly to the currently authenticated instructor.
        /// GET: /Teacher/Course/Index
        /// </summary>
        /// <returns>The index dashboard view displaying structured course summary records.</returns>
        [HttpGet]
        public IActionResult Index()
        {
            var teacherId = GetCurrentUserId();

            var courses = _courseService.GetCoursesByTeacher(teacherId);

            return View(courses);
        }

        /// <summary>
        /// Renders the course creation form viewport initialized with blank data fields.
        /// GET: /Teacher/Course/Create
        /// </summary>
        /// <returns>The empty course initialization form view.</returns>
        [HttpGet]
        public IActionResult Create()
        {
            return View(new CourseCreateEditDTO());
        }

        /// <summary>
        /// Processes submitted entry parameters, validates inputs, and publishes a new educational course under the instructor's profile.
        /// POST: /Teacher/Course/Create
        /// </summary>
        /// <param name="dto">The data transfer contract carrying validated user form parameters.</param>
        /// <returns>A redirect to the Index view on success; otherwise, the creation form displaying error validation alerts.</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(CourseCreateEditDTO dto)
        {
            if (!ModelState.IsValid)
            {
                return View(dto);
            }

            var teacherId = GetCurrentUserId();

            _courseService.CreateCourse(dto, teacherId);

            return RedirectToAction("Index");
        }

        /// <summary>
        /// Serves an existing course mapped to a form data transfer object for editing purposes after passing profile ownership checks.
        /// GET: /Teacher/Course/Edit/{id}
        /// </summary>
        /// <param name="id">The unique tracking identifier of the target course module to retrieve.</param>
        /// <returns>The populated editing form layout view, or an HTTP 404 NotFound error response if validation checks fail.</returns>
        [HttpGet]
        public IActionResult Edit(Guid id)
        {
            var teacherId = GetCurrentUserId();

            var dto = _courseService.GetCourseForEdit(id, teacherId);

            if (dto == null)
            {
                return NotFound();
            }

            return View(dto);
        }

        /// <summary>
        /// Updates an existing course entry with fresh input configurations after verifying strict validation and ownership properties.
        /// POST: /Teacher/Course/Edit/{id}
        /// </summary>
        /// <param name="id">The explicit identity tracking key assigned to the targeted row asset inside the query URL.</param>
        /// <param name="dto">The edited data contract containing updated course properties and record tracking keys.</param>
        /// <returns>A redirect to the Index view on success, or an HTTP 404 NotFound error response if profile cross-tampering is blocked.</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Guid id, CourseCreateEditDTO dto)
        {
            if (id != dto.Id)
            {
                return NotFound();
            }

            if (!ModelState.IsValid)
            {
                return View(dto);
            }

            var teacherId = GetCurrentUserId();

            bool isUpdated = _courseService.UpdateCourse(dto, teacherId);

            if (!isUpdated)
            {
                return NotFound();
            }

            return RedirectToAction("Index");
        }

        /// <summary>
        /// Permanently removes a specific curriculum module from system persistence along with its dependent cascade assets.
        /// POST: /Teacher/Course/Delete/{id}
        /// </summary>
        /// <param name="id">The unique tracking identifier of the curriculum entry targeting deletion.</param>
        /// <returns>A redirect to the Index view dashboard on success; otherwise, an HTTP 404 NotFound response if operations fail.</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(Guid id)
        {
            var teacherId = GetCurrentUserId();

            bool isDeleted = _courseService.DeleteCourse(id, teacherId);

            if (!isDeleted)
            {
                return NotFound();
            }

            return RedirectToAction("Index");
        }
    }
}