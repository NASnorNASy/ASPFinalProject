using ASPFinalProject.Data;
using ASPFinalProject.Models;
using ASPFinalProject.Services.Interfaces;
using ASPFinalProject.ViewModels;
using System.Security.Cryptography;
using System.Text;

namespace ASPFinalProject.Services
{
    /// <summary>
    /// Implements synchronous user authentication, registration pipelines, 
    /// duplicate check validations, and embedded cryptographic password handling.
    /// </summary>
    public class AuthService : IAuthService
    {
        private readonly ApplicationDbContext _context;

        /// <summary>
        /// Initializes a new instance of the <see cref="AuthService"/> class.
        /// </summary>
        /// <param name="context">The primary framework database data context pointer.</param>
        public AuthService(ApplicationDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Generates a unique secure hexadecimal string fingerprint representation from text passwords using a standard SHA-256 algorithm loop.
        /// </summary>
        /// <param name="pass">The cleartext input string mapping data that requires cryptographic processing changes.</param>
        /// <returns>A securely formatted hash string representation sequence.</returns>
        private string HashPassword(string pass)
        {
            using (SHA256 hasher = SHA256.Create())
            {
                byte[] bytes = hasher.ComputeHash(Encoding.UTF8.GetBytes(pass));
                StringBuilder builder = new StringBuilder();
                foreach (var elem in bytes)
                {
                    builder.Append(elem.ToString("x2"));
                }
                return builder.ToString();
            }
        }

        /// <summary>
        /// Synchronously queries credentials by email address and verifies the security hash values to validate an identity session request.
        /// </summary>
        /// <param name="model">The data container carrying email keys and raw password text strings.</param>
        /// <returns>The verified <see cref="ApplicationUser"/> model mapping active profile fields on success; otherwise, null if data parameters fail validation checks.</returns>
        public ApplicationUser? ValidateUser(LoginViewModel model)
        {
            var user = _context.Users.FirstOrDefault(u => u.Email.ToLower() == model.Email.ToLower());
            if (user == null) return null;

            string inputPasswordHash = HashPassword(model.Password);

            if (user.PasswordHash != inputPasswordHash)
            {
                return null;
            }

            return user;
        }

        /// <summary>
        /// Evaluates system user registration records for email duplication, hashes cleartext passwords, and registers a fresh user entity instance.
        /// </summary>
        /// <param name="model">The validation model mapping form field parameters like naming configurations and clearance roles.</param>
        /// <returns>
        /// A tuple container documenting execution markers:
        /// <list type="bullet">
        ///   <item><description><c>Success</c>: Set to true if verification thresholds cleared and records saved cleanly; false otherwise.</description></item>
        ///   <item><description><c>Message</c>: A contextual data feedback message outlining validation faults or success indicators.</description></item>
        ///   <item><description><c>User</c>: The newly populated domain user entry profile on success; otherwise, null.</description></item>
        /// </list>
        /// </returns>
        public (bool Success, string Message, ApplicationUser? User) RegisterUser(RegisterViewModel model)
        {
            bool emailExists = _context.Users.Any(u => u.Email.ToLower() == model.Email.ToLower());
            if (emailExists)
            {
                return (false, "Ця електронна адреса вже зареєстрована.", null);
            }

            var newUser = new ApplicationUser
            {
                Id = Guid.NewGuid(),
                FirstName = model.FirstName.Trim(),
                LastName = model.LastName.Trim(),
                Email = model.Email.Trim().ToLower(),
                PasswordHash = HashPassword(model.Password),
                Role = model.SelectedRole,
                RegistrationDate = DateTime.UtcNow
            };

            _context.Users.Add(newUser);
            _context.SaveChanges();

            return (true, "Реєстрація успішна.", newUser);
        }
    }
}