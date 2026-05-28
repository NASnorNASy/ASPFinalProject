using ASPFinalProject.Data;
using ASPFinalProject.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ASPFinalProject.Areas.Admin.Controllers
{
    /// <summary>
    /// Provides administrative user management capabilities inside the isolated Admin Area.
    /// Secured explicitly to individuals possessing the 'Admin' role claim.
    /// </summary>
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _context;

        /// <summary>
        /// Initializes a new instance of the <see cref="AdminController"/> class.
        /// </summary>
        /// <param name="context">The primary framework database context.</param>
        public AdminController(ApplicationDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Renders a list of all registered user entities.
        /// GET: /Admin/Admin/Index
        /// </summary>
        /// <returns>The index dashboard view displaying structured user profile summary records.</returns>
        [HttpGet]
        public IActionResult Index()
        {
            var currentUserId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;

            // Synchronous look-up query
            var users = _context.Users
                .OrderByDescending(u => u.RegistrationDate)
                .ToList();

            ViewBag.CurrentUserId = currentUserId;
            return View(users);
        }

        /// <summary>
        /// Displays an edit form for modifying a specific user profile and role mapping.
        /// GET: /Admin/Admin/Edit/{id}
        /// </summary>
        /// <param name="id">The unique tracking identifier (Guid) of the targeted user profile.</param>
        /// <returns>The populated editing form layout view, or an HTTP 404 NotFound response if resource index is missing.</returns>
        [HttpGet]
        public IActionResult Edit(Guid id)
        {
            // Synchronous look-up check
            var user = _context.Users.Find(id);
            if (user == null)
            {
                return NotFound();
            }

            return View(user);
        }

        /// <summary>
        /// Processes updates submitted against a user record, validating input fields and safety invariants.
        /// POST: /Admin/Admin/Edit/{id}
        /// </summary>
        /// <param name="id">The explicit identity tracking key assigned to the targeted row asset inside the query URL.</param>
        /// <param name="model">The data model mapping modified user profile variables and permissions roles.</param>
        /// <returns>A redirect to the Index view on success, or the edit viewport displaying validation alerts on failure.</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Guid id, ApplicationUser model)
        {
            if (id != model.Id)
            {
                return NotFound();
            }

            // Fetch record synchronously to prevent overwriting critical untracked or static properties
            var existingUser = _context.Users.Find(id);
            if (existingUser == null)
            {
                return NotFound();
            }

            // Safety rule: Prevent administrators from accidentally demoting themselves out of security parameters
            var currentUserId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            if (existingUser.Id.ToString() == currentUserId && model.Role != UserRole.Admin)
            {
                ModelState.AddModelError("Role", "You cannot revoke your own Administrator role privilege status.");
            }

            if (string.IsNullOrWhiteSpace(model.FirstName) || string.IsNullOrWhiteSpace(model.LastName) || string.IsNullOrWhiteSpace(model.Email))
            {
                ModelState.AddModelError(string.Empty, "Basic identity fields cannot be updated to empty values.");
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            // Apply validated modifications
            existingUser.FirstName = model.FirstName.Trim();
            existingUser.LastName = model.LastName.Trim();
            existingUser.Email = model.Email.Trim().ToLower();
            existingUser.Role = model.Role;

            _context.Entry(existingUser).State = EntityState.Modified;
            _context.SaveChanges();

            return RedirectToAction("Index");
        }

        /// <summary>
        /// Removes a specific user profile record from system persistence.
        /// POST: /Admin/Admin/Delete/{id}
        /// </summary>
        /// <param name="id">The unique tracking identifier of the profile targeting deletion.</param>
        /// <returns>A redirect to the Index view dashboard layout.</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(Guid id)
        {
            // Synchronous entity tracking search
            var user = _context.Users.Find(id);
            if (user == null)
            {
                return NotFound();
            }

            // Safety rule: Prevent self-destruction actions
            var currentUserId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            if (user.Id.ToString() == currentUserId)
            {
                TempData["ErrorMessage"] = "Self-destruction constraint: You are blocked from deleting your active administrative login profile.";
                return RedirectToAction("Index");
            }

            _context.Users.Remove(user);
            _context.SaveChanges();

            return RedirectToAction("Index");
        }
    }
}