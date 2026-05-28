using ASPFinalProject.Models;
using ASPFinalProject.ViewModels;

namespace ASPFinalProject.Services.Interfaces
{
    /// <summary>
    /// Defines business logic contracts and boundary rules governing user authentication, 
    /// credential verification, data sanitization, and account enrollment processing.
    /// </summary>
    public interface IAuthService
    {
        /// <summary>
        /// Synchronously cross-references raw entry inputs against saved cryptographic record structures to validate an identity.
        /// </summary>
        /// <param name="model">The credentials transfer container carrying login email configurations and text passwords.</param>
        /// <returns>The populated <see cref="ApplicationUser"/> model mapping active profile rows on success; otherwise, null if validations fail.</returns>
        ApplicationUser? ValidateUser(LoginViewModel model);

        /// <summary>
        /// Evaluates registration inputs for duplicates, transforms cleartext strings into secure formats, and persists the profile record.
        /// </summary>
        /// <param name="model">The detailed multi-field model mapping incoming sign-up properties and targeted system permission clearance constraints.</param>
        /// <returns>
        /// A tuple structure detailing execution boundaries:
        /// <list type="bullet">
        ///   <item><description><c>Success</c>: Set to true if the record was successfully saved into persistence; false otherwise.</description></item>
        ///   <item><description><c>Message</c>: A contextual descriptive string logging error explanations on failure or verification notifications on success.</description></item>
        ///   <item><description><c>User</c>: The newly populated domain user object if creation parameters passed validation rules; otherwise, null.</description></item>
        /// </list>
        /// </returns>
        (bool Success, string Message, ApplicationUser? User) RegisterUser(RegisterViewModel model);
    }
}