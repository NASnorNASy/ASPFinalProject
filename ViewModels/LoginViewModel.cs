using System.ComponentModel.DataAnnotations;

namespace ASPFinalProject.ViewModels
{
    /// <summary>
    /// View model representing the login credentials and session parameters submitted during authentication requests.
    /// Handles data annotation validation rules both on the client and server side.
    /// </summary>
    public class LoginViewModel
    {
        /// <summary>
        /// Gets or sets the electronic mailing address utilized as the unique username credential.
        /// </summary>
        [Required(ErrorMessage = "Електронна адреса обов'язкова.")]
        [EmailAddress(ErrorMessage = "Неправильний формат електронної адреси.")]
        [Display(Name = "Електронна адреса")]
        public string Email { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the cleartext password string parameter matching the account credential key.
        /// </summary>
        [Required(ErrorMessage = "Пароль обов'язковий.")]
        [DataType(DataType.Password)]
        [Display(Name = "Пароль")]
        public string Password { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets a value indicating whether the authorization cookie should persist beyond individual browser runtime lifecycles.
        /// </summary>
        [Display(Name = "Запам'ятати мене?")]
        public bool RememberMe { get; set; }
    }
}