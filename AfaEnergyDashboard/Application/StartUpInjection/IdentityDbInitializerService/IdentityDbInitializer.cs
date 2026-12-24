using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using AfaEnergyDashboard.Application.Utilities;
using AfaEnergyDashboard.Domain.IdentityList;

namespace AfaEnergyDashboard.Application.StartUpInjection.IdentityDbInitializerService
{
    public class IdentityDbInitializer : IIdentityDbInitializer
    {
        private readonly ILogger<IdentityDbInitializer> _logger;
        private readonly UserManager<Domain.IdentityList.User> _userManager;
        private readonly RoleManager<Role> _roleManager;
        private readonly IServiceScopeFactory _scopeFactory;

        public IdentityDbInitializer(UserManager<Domain.IdentityList.User> userManager, IServiceScopeFactory scopeFactory, RoleManager<Role> roleManager, ILogger<IdentityDbInitializer> logger)
        {
            _userManager = userManager;
            _scopeFactory = scopeFactory;
            _roleManager = roleManager;
            _logger = logger;
        }

        /// <summary>
        /// Applies any pending migrations for the context to the database.
        /// Will create the database if it does not already exist.
        /// </summary>One or more errors occurred. (Invalid object name 'AspNetRoles'.)'

        public void Initialize()
        {
            using (var serviceScope = _scopeFactory.CreateScope())
            {
                using (var context = serviceScope.ServiceProvider.GetService<Infrastructure.PostgreSqlContext.AfaEnergyDashboardPostgreDbContext>())
                {
                    context.Database.Migrate();
                }
            }
        }

        /// <summary>
        /// Adds some default values to the IdentityDb
        /// </summary>
        public void SeedData()
        {
            using (var serviceScope = _scopeFactory.CreateScope())
            {
                var identityDbSeedData = serviceScope.ServiceProvider.GetService<IIdentityDbInitializer>();
                var result = identityDbSeedData.SeedDatabaseWithAdminUserAsync().Result;
                if (result == IdentityResult.Failed())
                {
                    throw new InvalidOperationException(result.Errors.ToString());
                }
            }
        }

        public async Task<IdentityResult> SeedDatabaseWithAdminUserAsync()
        {
            var user = new Domain.IdentityList.User
            {
                Email = "admin@example.com",
                NormalizedEmail = "ADMIN@EXAMPLE.COM",
                UserName = "admin",
                NormalizedUserName = "ADMIN",
                PhoneNumber = "+111111111111",
                EmailConfirmed = true,
                PhoneNumberConfirmed = true,
                SecurityStamp = Guid.NewGuid().ToString("D"),
            };

            var thisMethodName = nameof(SeedDatabaseWithAdminUserAsync);

            //Create the `Admin` Role if it does not exist
            var adminRole = await _roleManager.FindByNameAsync("مدیر سیستم");
            if (adminRole == null)
            {
                var role = new Role
                {
                    Name = Security.Encrypt("مدیر کل سیستم", "Afa123456"),
                    Description = Security.Encrypt("مدیر سیستم برای مدیریت قسمت های عمومی سیستم", "Afa123456")
                };
                var adminRoleResult = await _roleManager.CreateAsync(role);
                if (adminRoleResult == IdentityResult.Failed())
                {
                    _logger.LogError($"{thisMethodName}: adminRole CreateAsync failed. {adminRoleResult.Errors}");
                    return IdentityResult.Failed();
                }
            }
            else
            {
                _logger.LogInformation($"{thisMethodName}: adminRole already exists.");
            }

            var adminUser = new Domain.IdentityList.User
            {
                UserName = user.UserName,
                Email = user.Email,
                EmailConfirmed = true,
                LockoutEnabled = true,
                RegisterDate = DateTime.Now,
                PhoneNumberConfirmed = true,
                IsEnable = true,
                IsDeleted = false,
                IsSignPermission = true,
                FirstName = "مدیر",
                LastName = "سیستم",
            };
            var userResult = await _userManager.FindByNameAsync(user.UserName);
            if (userResult == null)
            {
                try
                {
                    var adminUserResult = await _userManager.CreateAsync(adminUser, "admin@123");
                }
                catch (Exception ex)
                {
                    string a = ex.Message;
                    throw;
                }

                var setLockoutResult = await _userManager.SetLockoutEnabledAsync(adminUser, enabled: false);
                if (setLockoutResult == IdentityResult.Failed())
                {
                    _logger.LogError($"{thisMethodName}: adminUser SetLockoutEnabledAsync failed.");
                    return IdentityResult.Failed();
                }

            }

            var addToRoleResult = await _userManager.AddToRoleAsync(adminUser, Security.Encrypt("مدیر کل سیستم", "Afa123456"));
            if (addToRoleResult == IdentityResult.Failed())
            {
                _logger.LogError($"{thisMethodName}: adminUser AddToRoleAsync failed. {addToRoleResult.Errors}");
                return IdentityResult.Failed();
            }

            return IdentityResult.Success;
        }
    }
}
