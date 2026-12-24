using AfaEnergyDashboard.Application.StartUpInjection.CustomIdentityServices;
using AfaEnergyDashboard.Application.StartUpInjection.IdentityDbInitializerService;
using AfaEnergyDashboard.Infrastructure.PostgreSqlContext;
using Microsoft.AspNetCore.ResponseCompression;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json.Serialization;
using System.Text.Encodings.Web;
using System.Text.Unicode;
using WebMarkupMin.AspNetCoreLatest;
var builder = WebApplication.CreateBuilder(args);
// Add services to the container.
// -------------------------------------------
// Kendu,Controllers
// -------------------------------------------  
builder.Services.AddControllersWithViews().AddNewtonsoftJson(opt => opt.SerializerSettings.ContractResolver = new DefaultContractResolver());
builder.Services.AddKendo();
// -------------------------------------------
// SignalR
// -------------------------------------------   
builder.Services.AddSignalR();
// -------------------------------------------
// ConnectionString
// -------------------------------------------  
builder.Services.AddDbContext<AfaEnergyDashboardPostgreDbContext>(options => options.UseNpgsql("Host=172.18.160.64;Port=5432;Database=AfAenergyDashboardDb;Username=postgres;Password=Portal@123456;Include Error Detail=True"));//172.18.160.64--Portal@123456 --- rpass:jGD*6@jKa
// -------------------------------------------
// responseCompression
// -------------------------------------------   
builder.Services.AddResponseCompression(options =>
{
    options.EnableForHttps = true;
    options.Providers.Add<GzipCompressionProvider>();
    options.MimeTypes = ResponseCompressionDefaults.MimeTypes.Concat(new[]
    {
         "image/svg+xml",
         "application/atom+xml",
         "text/plain",
         "text/css",
         "application/javascript",
         "text/html",
         "application/xml",
         "text/xml",
         "application/json",
         "text/json",
    });
});
builder.Services.Configure<GzipCompressionProviderOptions>(options =>
{
    options.Level = System.IO.Compression.CompressionLevel.Optimal;
});
// -------------------------------------------
// webMarkupMin
// -------------------------------------------  
builder.Services.AddWebMarkupMin().AddHtmlMinification(options =>
{
    options.MinificationSettings.RemoveHtmlComments = true;
    options.MinificationSettings.RemoveHtmlCommentsFromScriptsAndStyles = true;
    options.MinificationSettings.RemoveOptionalEndTags = true;
    options.MinificationSettings.RemoveTagsWithoutContent = true;
    options.MinificationSettings.MinifyEmbeddedCssCode = true;
    options.MinificationSettings.MinifyEmbeddedJsCode = true;
    options.MinificationSettings.MinifyInlineCssCode = true;
    options.MinificationSettings.MinifyInlineJsCode = true;
    options.MinificationSettings.RemoveHttpProtocolFromAttributes = true;
    options.MinificationSettings.RemoveHttpsProtocolFromAttributes = true;
});
// -------------------------------------------
// Cookie
// -------------------------------------------  
builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Account/Login";
    options.LogoutPath = "/Account/Logout";
    options.AccessDeniedPath = "/Account/AccessDenied";
    options.ExpireTimeSpan = TimeSpan.FromMinutes(60);
});

// -------------------------------------------
// Application services
// -------------------------------------------
builder.Services.AddScoped<AfaEnergyDashboard.Application.Bill.IBillService, AfaEnergyDashboard.Application.Bill.BillService>();
builder.Services.AddScoped<AfaEnergyDashboard.Application.BillEnergyCarrierItem.IBillEnergyCarrierItemService, AfaEnergyDashboard.Application.BillEnergyCarrierItem.BillEnergyCarrierItemService>();
builder.Services.AddScoped<AfaEnergyDashboard.Application.BusinessStructure.IBusinessStructureService, AfaEnergyDashboard.Application.BusinessStructure.BusinessStructureService>();
builder.Services.AddScoped<AfaEnergyDashboard.Application.Company.ICompanyService, AfaEnergyDashboard.Application.Company.CompanyService>();
builder.Services.AddScoped<AfaEnergyDashboard.Application.CompanyAccess.ICompanyAccessService, AfaEnergyDashboard.Application.CompanyAccess.CompanyAccessService>();
builder.Services.AddScoped<AfaEnergyDashboard.Application.ConsumtionType.IConsumtionTypeService, AfaEnergyDashboard.Application.ConsumtionType.ConsumtionTypeService>();
builder.Services.AddScoped<AfaEnergyDashboard.Application.Dashboard.IDashboardService, AfaEnergyDashboard.Application.Dashboard.DashboardService>();
builder.Services.AddScoped<AfaEnergyDashboard.Application.EnergyCarrier.IEnergyCarrierService, AfaEnergyDashboard.Application.EnergyCarrier.EnergyCarrierService>();
builder.Services.AddScoped<AfaEnergyDashboard.Application.EnergyCarrierItems.IEnergyCarrierItemsService, AfaEnergyDashboard.Application.EnergyCarrierItems.EnergyCarrierItemsService>();
builder.Services.AddScoped<AfaEnergyDashboard.Application.Ensheab.IEnsheabService, AfaEnergyDashboard.Application.Ensheab.EnsheabService>();
builder.Services.AddScoped<AfaEnergyDashboard.Application.Group.IGroupService, AfaEnergyDashboard.Application.Group.GroupService>();
builder.Services.AddScoped<AfaEnergyDashboard.Application.PostGroup.IPostGroupService, AfaEnergyDashboard.Application.PostGroup.PostGroupService>();
builder.Services.AddScoped<AfaEnergyDashboard.Application.Report.IReportService, AfaEnergyDashboard.Application.Report.ReportService>();
builder.Services.AddScoped<AfaEnergyDashboard.Application.ResourceAccessRight.IResourceAccessRightService, AfaEnergyDashboard.Application.ResourceAccessRight.ResourceAccessRightService>();
builder.Services.AddScoped<AfaEnergyDashboard.Application.SystemResource.ISystemResourceService, AfaEnergyDashboard.Application.SystemResource.SystemResourceService>();
builder.Services.AddScoped<AfaEnergyDashboard.Application.Unit.IUnitService, AfaEnergyDashboard.Application.Unit.UnitService>();
builder.Services.AddScoped<AfaEnergyDashboard.Application.User.IUserService, AfaEnergyDashboard.Application.User.UserService>();
builder.Services.AddScoped<AfaEnergyDashboard.Application.UserGroup.IUserGroupService, AfaEnergyDashboard.Application.UserGroup.UserGroupService>();

// -------------------------------------------
// Identity
// -------------------------------------------  
builder.Services.AddTransient(typeof(IIdentityDbInitializer), typeof(IdentityDbInitializer));
builder.Services.AddCustomIdentityServices();
// -------------------------------------------
// HtmlEncode
// -------------------------------------------   
builder.Services.AddSingleton<HtmlEncoder>(HtmlEncoder.Create(allowedRanges: new[] { UnicodeRanges.BasicLatin, UnicodeRanges.Arabic }));
builder.Services.AddSession();
var app = builder.Build();
// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
}
app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseCustomIdentityServices();
app.UseRouting();
app.UseSession();
app.UseAuthentication();
app.UseAuthorization();
app.UseResponseCompression();
app.UseWebMarkupMin();
app.MapControllerRoute(
    name: "areas",
    pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}");
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Account}/{action=Login}/{id?}");
app.Run();
