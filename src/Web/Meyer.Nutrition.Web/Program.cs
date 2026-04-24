using Meyer.Nutrition.FoodDatabase.Application;
using Meyer.Nutrition.FoodDatabase.Infrastructure;
using Meyer.Nutrition.FoodDatabase.Infrastructure.Persistence;
using Meyer.Nutrition.MealPlanning.Application;
using Meyer.Nutrition.MealPlanning.Infrastructure;
using Meyer.Nutrition.MealPlanning.Infrastructure.Persistence;
using Meyer.Nutrition.OptimizationEngine.Application;
using Meyer.Nutrition.OptimizationEngine.Infrastructure;
using Meyer.Nutrition.UserManagement.Application;
using Meyer.Nutrition.UserManagement.Infrastructure;
using Meyer.Nutrition.UserManagement.Infrastructure.Persistence;
using Meyer.Nutrition.Web.Components;
using Meyer.Nutrition.Web.Components.Account;
using Meyer.Nutrition.Web.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Identity;
using MongoDB.Driver;
using Wolverine;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();

builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

builder.Services.AddCascadingAuthenticationState();
builder.Services.AddScoped<AuthenticationStateProvider, IdentityRevalidatingAuthenticationStateProvider>();

builder.AddNpgsqlDbContext<ApplicationDbContext>("meyer-nutrition-db");
builder.AddNpgsqlDbContext<FoodDbContext>("meyer-nutrition-db");
builder.AddNpgsqlDbContext<UserManagementDbContext>("meyer-nutrition-db");
builder.AddNpgsqlDbContext<MealPlanningDbContext>("meyer-nutrition-db");
builder.Services.AddSingleton<IMongoClient>(_ =>
{
    var connectionString = builder.Configuration.GetConnectionString("mongodb")
        ?? "mongodb://127.0.0.1:27017";
    return new MongoClient(connectionString);
});

builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
    {
        options.SignIn.RequireConfirmedAccount = false;
    })
    .AddEntityFrameworkStores<ApplicationDbContext>()
    .AddDefaultTokenProviders()
    .AddDefaultUI();

var googleClientId = builder.Configuration["Authentication:Google:ClientId"];
var googleClientSecret = builder.Configuration["Authentication:Google:ClientSecret"];
if (!string.IsNullOrWhiteSpace(googleClientId) && !string.IsNullOrWhiteSpace(googleClientSecret))
{
    builder.Services.AddAuthentication()
        .AddGoogle(options =>
        {
            options.ClientId = googleClientId;
            options.ClientSecret = googleClientSecret;
        });
}

builder.Services.AddRazorPages();

builder.Services.AddFoodDatabaseApplication();
builder.Services.AddFoodDatabaseInfrastructure();
builder.Services.AddUserManagementApplication();
builder.Services.AddUserManagementInfrastructure();
builder.Services.AddOptimizationEngineApplication();
builder.Services.AddOptimizationEngineInfrastructure();
builder.Services.AddMealPlanningApplication();
builder.Services.AddMealPlanningInfrastructure();

builder.Host.UseWolverine(opts =>
{
    opts.Discovery.IncludeAssembly(typeof(Meyer.Nutrition.FoodDatabase.Application.DependencyInjection).Assembly);
    opts.Discovery.IncludeAssembly(typeof(Meyer.Nutrition.UserManagement.Application.DependencyInjection).Assembly);
    opts.Discovery.IncludeAssembly(typeof(Meyer.Nutrition.OptimizationEngine.Application.DependencyInjection).Assembly);
    opts.Discovery.IncludeAssembly(typeof(Meyer.Nutrition.MealPlanning.Application.DependencyInjection).Assembly);
});

builder.Services.AddHostedService<RoleSeedBackgroundService>();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    await services.GetRequiredService<ApplicationDbContext>().Database.MigrateAsync();
    await services.GetRequiredService<FoodDbContext>().Database.MigrateAsync();
    await services.GetRequiredService<UserManagementDbContext>().Database.MigrateAsync();
    await services.GetRequiredService<MealPlanningDbContext>().Database.MigrateAsync();
}

if (app.Environment.IsDevelopment())
{
    app.UseMigrationsEndPoint();
}
else
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.UseAntiforgery();

app.MapStaticAssets();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.MapRazorPages();

app.MapDefaultEndpoints();

app.Run();
