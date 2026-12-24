using Microsoft.Extensions.DependencyInjection;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Builder;
using AfaEnergyDashboard.Application.StartUpInjection.IdentityDbInitializerService;


namespace AfaEnergyDashboard.Application.StartUpInjection.CustomIdentityServices
{
    public static class IdentityConfigExtension
    {
        public static void AddCustomIdentityServices(this IServiceCollection services)
        {
            services.AddIdentity<AfaEnergyDashboard.Domain.IdentityList.User, AfaEnergyDashboard.Domain.IdentityList.Role>()
                .AddEntityFrameworkStores<AfaEnergyDashboard.Infrastructure.PostgreSqlContext.AfaEnergyDashboardPostgreDbContext>()
                .AddDefaultTokenProviders()
                .AddRoles<AfaEnergyDashboard.Domain.IdentityList.Role>()
                .AddUserValidator<UsernameValidator<AfaEnergyDashboard.Domain.IdentityList.User>>()
                .AddErrorDescriber<ApplicationIdentityErrorDescriber>();

            services.Configure<IdentityOptions>(options =>
            {
                options.Password.RequireDigit = false;
                options.Password.RequireLowercase = false;
                options.Password.RequireNonAlphanumeric = false;
                options.Password.RequireUppercase = false;
                options.Password.RequireNonAlphanumeric = false;
                options.User.RequireUniqueEmail = false;
                options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(30);
            });

            services.AddScoped<ApplicationIdentityErrorDescriber>();
        }

        public static void UseCustomIdentityServices(this IApplicationBuilder app)
        {
            app.UseAuthentication();
            app.CallDbInitializer();
        }

        private static void CallDbInitializer(this IApplicationBuilder app)
        {
            var scopeFactory = app.ApplicationServices.GetRequiredService<IServiceScopeFactory>();
            using (var scope = scopeFactory.CreateScope())
            {
                var identityDbInitialize = scope.ServiceProvider.GetService<IIdentityDbInitializer>();
                identityDbInitialize.Initialize();
                identityDbInitialize.SeedData();
            }
        }
    }

    public class UsernameValidator<TUser> : IUserValidator<TUser> where TUser : Domain.IdentityList.User
    {
        public Task<IdentityResult> ValidateAsync(UserManager<TUser> manager, TUser user)
        {
            if (user.UserName.Any(x => x == ':' || x == ';' || x == ' ' || x == ','))
            {
                return Task.FromResult(IdentityResult.Failed(new IdentityError
                {
                    Code = "InvalidCharactersUsername",
                    Description = "نام کاربری نباید شامل کاراکترهای ':', ';', ' ' یا ',' باشد"
                }));
            }
            return Task.FromResult(IdentityResult.Success);
        }
    }
}
