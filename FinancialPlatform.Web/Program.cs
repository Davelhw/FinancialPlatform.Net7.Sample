using LazZiya.TagHelpers;
using Microsoft.AspNetCore.Razor.TagHelpers;
using Microsoft.EntityFrameworkCore;
using FinancialPlatform.Web.Configurations;
using FinancialPlatform.Web.Data;
using FinancialPlatform.Web.DataContext;
using FinancialPlatform.Web.Helpers;
using FinancialPlatform.Web.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Localization;
using Serilog;
using System.Globalization;
using BlazorStrap;
using Radzen;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("FinancialPlatformDbContextConnection") ?? throw new InvalidOperationException("Connection string 'FinancialPlatformDbContextConnection' not found.");

builder.Services.AddDbContext<FinancialPlatformDbContext>(options =>
    options.UseSqlServer(connectionString), ServiceLifetime.Transient);

// Add services to the container.

builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
{
    options.SignIn.RequireConfirmedAccount = true;
    options.SignIn.RequireConfirmedEmail = true;
    // Password settings.
    options.Password.RequireDigit = true;
    options.Password.RequireLowercase = true;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequireUppercase = true;
    options.Password.RequiredLength = 8;
    //options.Password.RequiredUniqueChars = 1;

    // Lockout settings.
    options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5);
    options.Lockout.MaxFailedAccessAttempts = 5;
    options.Lockout.AllowedForNewUsers = true;

    // User settings.
    options.User.AllowedUserNameCharacters =
        "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789-._@+";
    options.User.RequireUniqueEmail = true;
    options.Tokens.EmailConfirmationTokenProvider = "emailconfirmation";

})
    .AddEntityFrameworkStores<FinancialPlatformDbContext>()
    .AddDefaultTokenProviders()
    .AddTokenProvider<EmailConfirmationTokenProvider<ApplicationUser>>("emailconfirmation");


builder.Services.AddMvc(options =>
    options.EnableEndpointRouting = false
    );


// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddRazorPages();
builder.Services.AddServerSideBlazor();

//builder.Services.AddSingleton<WeatherForecastService>();
builder.Services.AddSwaggerGen();

builder.Services.AddAutoMapper(typeof(MapperConfig));

builder.Services.AddScoped<DialogService>();
builder.Services.AddScoped<NotificationService>();
builder.Services.AddScoped<TooltipService>();
builder.Services.AddScoped<ContextMenuService>();

builder.Services.AddBlazorStrap();

// configure strongly typed settings object
builder.Services.Configure<AppSettings>(builder.Configuration.GetSection("AppSettings"));
builder.Services.Configure<EmailSettings>(builder.Configuration.GetSection("EmailSettings"));

// configure DI for application services
builder.Services.AddScoped<AuthenticationStateProvider, IdentityValidationProvider<ApplicationUser>>();

builder.Services.AddScoped<IJwtUtils, JwtUtils>();
//builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<ISqlDataAccess, SqlDataAccess>();
builder.Services.AddScoped<IEmailService, EmailService>();
builder.Services.AddScoped<ICommonUtility, CommonUtility>();
builder.Services.AddScoped<ITopUpService, TopUpService>();
builder.Services.AddScoped<ICardService, CardService>();
builder.Services.AddScoped<ClipboardService>();
builder.Services.AddScoped<ITwoFactorAuthenticationService, TwoFactorAuthenticationService>();

builder.Services.AddTransient<ITagHelperComponent, LocalizationValidationScriptsTagHelperComponent>();

builder.Services.AddScoped(config =>
{
    var blazorTimer = new BlazorTimer();
    blazorTimer.SetTimer(1000, 100, 110);
    return blazorTimer;
});

builder.Services.AddLocalization();

builder.Host.UseSerilog((ctx, lc) =>
    lc.WriteTo.Console().ReadFrom.Configuration(ctx.Configuration));

builder.Services.AddCors(options => {
    options.AddPolicy("AllowAll",
        b => b.AllowAnyMethod()
        .AllowAnyHeader()
        .AllowAnyOrigin());
});

builder.Host.UseContentRoot(Directory.GetCurrentDirectory());

builder.Services.Configure<RequestLocalizationOptions>(ops =>
{
    var cultures = new CultureInfo[]
    {
        new CultureInfo("en"),
        new CultureInfo("zh")
    };
    ops.SupportedCultures = cultures;
    ops.SupportedUICultures = cultures;
    ops.DefaultRequestCulture = new RequestCulture("en");

    // Optional: add custom provider to support localization based on route value {culture}
});


var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseStaticFiles();

app.UseRouting();
app.UseCors("AllowAll");
// global cors policy
//app.UseCors(x => x
//    .AllowAnyOrigin()
//    .AllowAnyMethod()
//    .AllowAnyHeader());


app.UseAuthentication();
app.UseAuthorization();

// Use request localization middleware
app.UseRequestLocalization();

//app.MapControllers();
//app.MapBlazorHub();
//app.MapFallbackToPage("/_Host");

app.UseMvcWithDefaultRoute();


// global error handler
//app.UseMiddleware<ErrorHandlerMiddleware>();

// custom jwt auth middleware
//app.UseMiddleware<JwtMiddleware>();


app.UseEndpoints(endpoints =>
{
    //endpoints.MapControllers();
    endpoints.MapBlazorHub();

    //endpoints.MapRazorPages();
    // prior fallback setting
    endpoints.MapFallbackToPage("/_Host");

    // 1/4/22 https://stackoverflow.com/questions/61268117/how-to-map-fallback-in-asp-net-core-web-api-so-that-blazor-wasm-app-only-interc
    //endpoints.MapFallbackToPage("{*path:regex(^(?!api).*$)}", "/_Host"); // don't match paths beginning with api

});



app.Run();

// do not add
