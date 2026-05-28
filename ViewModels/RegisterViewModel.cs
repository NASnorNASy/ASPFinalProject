using ASPFinalProject.Models;
using System.ComponentModel.DataAnnotations;

namespace ASPFinalProject.ViewModels
{
    /// <summary>
    /// View model representing the data collection and input validation parameters required to register a new user in the system.
    /// Handles constraint enforcement on both the client side (browser) and server side (controller validation).
    /// </summary>
    public class RegisterViewModel
    {
        /// <summary>
        /// Gets or sets the user's given or first name. This field is required.
        /// </summary>
        [Required(ErrorMessage = "Ім'я обов'язкове.")]
        [StringLength(50, ErrorMessage = "Ім'я не може перевищувати {1} символів.")]
        [Display(Name = "Ім'я")]
        public string FirstName { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the user's family or last name. This field is required.
        /// </summary>
        [Required(ErrorMessage = "Прізвище обов'язкове.")]
        [StringLength(50, ErrorMessage = "Прізвище не може перевищувати {1} символів.")]
        [Display(Name = "Прізвище")]
        public string LastName { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the electronic mailing address intended to serve as the unique account username identity credential.
        /// </summary>
        [Required(ErrorMessage = "Email обов'язковий.")]
        [EmailAddress(ErrorMessage = "Неправильний формат електронної адреси.")]
        [StringLength(100, ErrorMessage = "Email не може перевищувати {1} символів.")]
        [Display(Name = "Email")]
        public string Email { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the raw cleartext password input selected by the user, enforced by standard length parameters.
        /// </summary>
        [Required(ErrorMessage = "Пароль обов'язковий.")]
        [StringLength(100, MinimumLength = 6, ErrorMessage = "Пароль повинен містити від {2} до {1} символів.")]
        [DataType(DataType.Password)]
        [Display(Name = "Пароль")]
        public string Password { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the password confirmation text string input, utilized to verify input matching and catch typos.
        /// </summary>
        [DataType(DataType.Password)]
        [Display(Name = "Підтвердження пароля")]
        [Compare("Password", ErrorMessage = "Паролі не співпадають.")]
        public string ConfirmPassword { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the system authorization permission role selected by the user during the sign-up workflow.
        /// </summary>
        [Required(ErrorMessage = "Оберіть роль.")]
        [Display(Name = "Зареєструватися як")]
        public UserRole SelectedRole { get; set; }
    }
}