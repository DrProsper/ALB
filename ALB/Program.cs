using ALB.AppModel;
using ALB.AppModel.Services.Localization;
using ALB.Components;
using ALB.Components.Account;
using ALB.DataModel.Localization;
using ALB.IdentityModel.Data;
using ALB.Services;
using ALB.Services.Preferences;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Localization;
using MudBlazor.Services;
using MudBlazor.Translations;
using Serilog;
using Serilog.Events;
using System.Globalization;


var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

builder.Services.AddCascadingAuthenticationState();

builder.Services.AddScoped<IdentityRedirectManager>();
builder.Services.AddScoped<AuthenticationStateProvider, IdentityRevalidatingAuthenticationStateProvider>();

builder.Services.AddAuthentication(options =>
    {
        options.DefaultScheme = IdentityConstants.ApplicationScheme;
        options.DefaultSignInScheme = IdentityConstants.ExternalScheme;
    })
    .AddIdentityCookies();

// MudBlazor
builder.Services.AddMudServices();
builder.Services.AddMudTranslations();

// DataModel services
builder.Services.AddAlbServices(builder.Configuration);

// Эти сервисы относятся непосредственно к приложению или AppModel
builder.Services.AddScoped<IMessageService, MessageService>();
builder.Services.AddScoped<IDialogEditorService, DialogEditorService>();
builder.Services.AddScoped<ICultureService, CultureService>();
builder.Services.AddScoped<LayoutService>();
builder.Services.AddScoped<IUserPreferencesService, UserPreferencesService>();
builder.Services.AddHostedService<DirectoryReviewWorker>();

builder.Services.AddDatabaseDeveloperPageExceptionFilter();

builder.Services.AddIdentityCore<ApplicationUser>(options =>
    {
        options.SignIn.RequireConfirmedAccount = false;
        options.Stores.SchemaVersion = IdentitySchemaVersions.Version3;
    })
    .AddRoles<IdentityRole>()
    .AddUserManager<AspNetUserManager<ApplicationUser>>()
    .AddSignInManager<AlbSignInManager>()
    .AddDefaultTokenProviders()
    .AddEntityFrameworkStores<IdentityDbContext>();
    

builder.Services.AddSingleton<IEmailSender<ApplicationUser>, IdentityNoOpEmailSender>();

builder.Services.AddLocalization(opt => opt.ResourcesPath = "");

// для выранного языка интерфейса
builder.Services.AddControllers();

builder.Host.UseSerilog((context, config) =>
{
    config.MinimumLevel.Is(LogEventLevel.Debug);
    config.MinimumLevel.Override("Microsoft.AspNetCore", LogEventLevel.Warning);
    config.MinimumLevel.Override("Microsoft.EntityFrameworkCore", LogEventLevel.Warning);
    config.WriteTo.File("log/log-.txt",
        rollingInterval: RollingInterval.Day,
        formatProvider: new CultureInfo("en-US"));
    config.WriteTo.Console(formatProvider: new CultureInfo("en-US"));
});


var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseMigrationsEndPoint();
}
else
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}
app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseHttpsRedirection();

#region Localization
var cultureSection = builder.Configuration.GetRequiredSection("Cultures:List");
List<CultureInfo> supportedCultures = (
    from section in cultureSection.GetChildren()
    where section.Value != null
    select new CultureInfo(section.Key)
).ToList();

app.UseRequestLocalization(options =>
{
    // Select a default languageId:
    options.DefaultRequestCulture = new RequestCulture(Thread.CurrentThread.CurrentUICulture.Name);
    //DefaultRequestCulture = new RequestCulture(supportedCultures[0].Name),
    // For Numbers, Dates, etc:
    options.SupportedCultures = supportedCultures;
    // For strings that we have localized in .resx files:
    options.SupportedUICultures = supportedCultures;
});

Cultures.Fill(supportedCultures, Thread.CurrentThread.CurrentUICulture.Name);

#endregion Localization

app.UseAntiforgery();
//app.UseMiddleware<CultureMiddleware>();
app.MapControllers();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

// Add additional endpoints required by the Identity /Account Razor components.
app.MapAdditionalIdentityEndpoints();

await AdminBootstrap.InitializeAsync(app.Services, app.Configuration.GetSection(AdminBootstrap.SectionName));

app.Run();
