using ASPFinalProject.Services;
using ASPFinalProject.Services.Interfaces;
using Microsoft.AspNetCore.Authentication.Cookies;

namespace ASPFinalProject.Extensions
{
    /// <summary>
    /// Provides architectural encapsulation helper utilities to handle clean dependency injection boots.
    /// </summary>
    public static class ServiceRegistrationExtensions
    {
        /// <summary>
        /// Registers all synchronized application business services and sets up cookie authentication policies within the IoC containment pool.
        /// </summary>
        /// <param name="services">The core framework service collection contract target instance being extended.</param>
        /// <returns>The modified <see cref="IServiceCollection"/> instance containing newly appended dependency mapping profiles to allow method chaining.</returns>
        public static IServiceCollection AddApplicationServices(this IServiceCollection services)
        {
            // 1. Register application orchestrator data logic layers
            services.AddScoped<IAuthService, AuthService>();
            services.AddScoped<ICourseService, CourseService>();
            services.AddScoped<IEnrollmentService, EnrollmentService>();

            // 2. Configure identity cookie properties and default route path redirections
            services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
                .AddCookie(CookieAuthenticationDefaults.AuthenticationScheme, options =>
                {
                    options.LoginPath = "/Account/Login";
                    options.AccessDeniedPath = "/Account/AccessDenied";
                    options.ExpireTimeSpan = TimeSpan.FromDays(7);
                });

            return services;
        }
    }
}