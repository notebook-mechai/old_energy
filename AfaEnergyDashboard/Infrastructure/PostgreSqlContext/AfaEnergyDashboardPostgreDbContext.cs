using AfaEnergyDashboard.Domain;
using AfaEnergyDashboard.Domain.IdentityList;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;


namespace AfaEnergyDashboard.Infrastructure.PostgreSqlContext
{
    public class AfaEnergyDashboardPostgreDbContext : IdentityDbContext<User, Role, string, UserClaim, UserRole, IdentityUserLogin<string>, RoleClaim, IdentityUserToken<string>>
    {
        public AfaEnergyDashboardPostgreDbContext(DbContextOptions<AfaEnergyDashboardPostgreDbContext> options)
            : base(options)
        {
            AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);
        }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);
            builder.Entity<UserRole>()
                .HasOne(userRole => userRole.Role)
                .WithMany(role => role.Users).HasForeignKey(r => r.RoleId);

            builder.Entity<UserRole>()
               .HasOne(userRole => userRole.User)
               .WithMany(role => role.Roles).HasForeignKey(r => r.UserId);

            builder.Entity<RoleClaim>()
                 .HasOne(roleclaim => roleclaim.Role)
                 .WithMany(claim => claim.Claims).HasForeignKey(c => c.RoleId);

            builder.Entity<UserClaim>()
                .HasOne(userClaim => userClaim.User)
                .WithMany(claim => claim.Claims).HasForeignKey(c => c.UserId);

            builder.Entity<UserCompany>()
                .HasIndex(x => new { x.UserId, x.CompanyId })
                .IsUnique();

        }

       
        public virtual DbSet<BusinessStructure> BusinessStructures { set; get; }
        public virtual DbSet<Bill> Bills { set; get; }
        public virtual DbSet<BillEnergyCarrierItem> BillEnergyCarrierItems { set; get; }
        public virtual DbSet<BillFile> BillFiles { set; get; }
        public virtual DbSet<Company> Companies { set; get; }
        public virtual DbSet<ConsumptionType> ConsumptionTypes { set; get; }
        public virtual DbSet<EnergyCarrier> EnergyCarriers { set; get; }
        public virtual DbSet<EnergyCarrierItems> EnergyCarrierItems { set; get; }
        public virtual DbSet<EnergyCarrierItemFormula> EnergyCarrierItemFormulas { set; get; }
        public virtual DbSet<Ensheab> Ensheabs { set; get; }
        public virtual DbSet<Group> Groups { set; get; }
        public virtual DbSet<PostGroup> PostGroups { set; get; }
        public virtual DbSet<ResourceAccessRight> ResourceAccessRights { set; get; }
        public virtual DbSet<SystemResource> SystemResources { set; get; }
        public virtual DbSet<UserGroup> UserGroups { set; get; }
        public virtual DbSet<UserCompany> UserCompanies { set; get; }
        public virtual DbSet<Unit> Units { set; get; }
    }
}
