using ASPFinalProject.Models;
using ASPFinalProject.Services.Interfaces;
using ASPFinalProject.ViewModels;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace ASPFinalProject.Controllers
{
    /// <summary>
    /// Handles user lifecycle operations including authentication, registration, session invalidation, and automated dashboard routing.
    /// Utilizes synchronous processing and consumes the centralized <see cref="IAuthService"/> layer.
    /// </summary>
    public class AccountController : Controller
    {
        private readonly IAuthService _authService;

        /// <summary>
        /// Initializes a new instance of the <see cref="AccountController"/> class.
        /// </summary>
        /// <param name="authService">The business layer service contract handling security and identity operations.</param>
        public AccountController(IAuthService authService)
        {
            _authService = authService;
        }

        public IActionResult Index()
        {
            if (User.Identity?.IsAuthenticated == true)
            {
                return RedirectToDashboard();
            }
            return View();
        }

        /// <summary>
        /// Renders the user sign-up view if the visitor is anonymous; otherwise, redirects them to their respective workspace.
        /// GET: /Account/Register
        /// </summary>
        /// <returns>The registration view or a redirection result to an authorized area dashboard.</returns>
        [HttpGet]
        public IActionResult Register()
        {
            if (User.Identity?.IsAuthenticated == true)
            {
                return RedirectToDashboard();
            }
            return View();
        }

        /// <summary>
        /// Processes submitted registration parameters, validates inputs, establishes records, and creates an active identity cookie session.
        /// POST: /Account/Register
        /// </summary>
        /// <param name="model">The data model mapping user profile inputs and targeted structural role options.</param>
        /// <returns>The registration view containing validation logs on failure, or a redirection to the assigned role workspace dashboard.</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Register(RegisterViewModel model)
        {
            if (model.SelectedRole == UserRole.Admin)
            {
                ModelState.AddModelError("SelectedRole", "Ви не можете зареєструватися як Адміністратор.");
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var result = _authService.RegisterUser(model);

            if (!result.Success)
            {
                ModelState.AddModelError("Email", result.Message);
                return View(model);
            }

            SignInUserCookie(result.User!);

            return RedirectToDashboardByRole(result.User!.Role);
        }

        /// <summary>
        /// Renders the credentials login form page if anonymous; otherwise, routes the visitor away immediately.
        /// GET: /Account/Login
        /// </summary>
        /// <returns>The login form viewport or an immediate role-based dashboard redirection.</returns>
        [HttpGet]
        public IActionResult Login()
        {
            if (User.Identity?.IsAuthenticated == true)
            {
                return RedirectToDashboard();
            }
            return View();
        }

        /// <summary>
        /// Validates submitted profile credentials and signs the user in by generating encrypted local tracking cookies.
        /// POST: /Account/Login
        /// </summary>
        /// <param name="model">The credentials view model carrying username email contexts, cleartext passwords, and persistency choices.</param>
        /// <returns>The login viewport displaying error logs on failure, or a workspace redirection mapping the user's role criteria.</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var user = _authService.ValidateUser(model);

            if (user == null)
            {
                ModelState.AddModelError(string.Empty, "Невірний логін або пароль.");
                return View(model);
            }

            var authProperties = new AuthenticationProperties
            {
                IsPersistent = model.RememberMe,
                ExpiresUtc = model.RememberMe ? DateTimeOffset.UtcNow.AddDays(30) : DateTimeOffset.UtcNow.AddMinutes(60)
            };

            SignInUserCookie(user, authProperties);

            return RedirectToDashboardByRole(user.Role);
        }

        /// <summary>
        /// Destroys the active browser cookie session and logs the current user out.
        /// POST: /Account/Logout
        /// </summary>
        /// <returns>A redirect to the public home index page.</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);

            return RedirectToAction("Index", "Account");
        }

        /// <summary>
        /// Serves the standardized error warning layout for authenticated profiles attempting unauthorized cross-route actions.
        /// GET: /Account/AccessDenied
        /// </summary>
        /// <returns>The custom access denied view response.</returns>
        [HttpGet]
        public IActionResult AccessDenied()
        {
            return View();
        }

        // =========================================================================
        // Private Routing and Session Creation Helpers
        // =========================================================================

        /// <summary>
        /// Constructs the application environment permissions map (Claims) and commits the cookie payload synchronously.
        /// </summary>
        /// <param name="user">The domain user account suiting active authentication parameters.</param>
        /// <param name="properties">Optional parameters governing cookie lifetime, expirations, and device persistence.</param>
        private async Task SignInUserCookie(ApplicationUser user, AuthenticationProperties? properties = null)
        {
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Name, $"{user.FirstName} {user.LastName}"),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.Role, user.Role.ToString())
            };

            var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var principal = new ClaimsPrincipal(claimsIdentity);

            if (properties != null)
            {
                await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal, properties);
            }
            else
            {
                await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal);
            }
        }

        /// <summary>
        /// Inspects the active user identity claims and prompts an instant redirect to their matching area workspace.
        /// </summary>
        /// <returns>A redirect action to the resolving area workspace or the public landing view fallback.</returns>
        private IActionResult RedirectToDashboard()
        {
            var roleClaim = User.FindFirst(ClaimTypes.Role)?.Value;
            if (Enum.TryParse(roleClaim, out UserRole role))
            {
                return RedirectToDashboardByRole(role);
            }
            return RedirectToAction("Index", "Account");
        }

        /// <summary>
        /// Evaluates a user role token and builds the destination routing dictionary targeting isolated Area boundaries.
        /// </summary>
        /// <param name="role">The system permission role status key to filter routing targets.</param>
        /// <returns>A redirection action mapped directly to Admin, Teacher, or Student specific endpoints.</returns>
        private IActionResult RedirectToDashboardByRole(UserRole role)
        {
            return role switch
            {
                UserRole.Admin => RedirectToAction("Index", "Admin", new { area = "Admin" }),
                UserRole.Teacher => RedirectToAction("Index", "Course", new { area = "Teacher" }),
                UserRole.Student => RedirectToAction("Index", "Dashboard", new { area = "Student" }),
                _ => RedirectToAction("Index", "Account")
            };
        }
    }
}