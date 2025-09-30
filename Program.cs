using Microsoft.EntityFrameworkCore;
using NewsFeed.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorPages();

// Register ApplicationDbContext with SQL Server
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Register Identity
builder.Services.AddDefaultIdentity<IdentityUser>(options => options.SignIn.RequireConfirmedAccount = false)
    .AddEntityFrameworkStores<ApplicationDbContext>();

builder.Services.AddSingleton<NewsFeed.Services.EventBus>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapRazorPages();

// Apply migrations and seed database asynchronously with clear error handling for pending model changes
using var scope = app.Services.CreateScope();
var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
var userManager = scope.ServiceProvider.GetRequiredService<UserManager<IdentityUser>>();
var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();

try
{
    // Use async APIs to avoid synchronous blocking during startup
    await db.Database.MigrateAsync();
    NewsFeed.Data.DbInitializer.Initialize(db, userManager);
}
catch (InvalidOperationException ex) when (ex.Message?.Contains("PendingModelChangesWarning") == true)
{
    logger.LogError(ex, "EF Core detected model changes that are not represented by migrations. Create a new migration (dotnet ef migrations add <name>) and apply it (dotnet ef database update), or update your migrations assembly.");
    throw; // rethrow so the failure is visible — comment out to allow startup to continue
}
catch (Exception ex)
{
    logger.LogError(ex, "Unexpected error while applying migrations or seeding the database.");
    throw;
}

var eventBus = app.Services.GetRequiredService<NewsFeed.Services.EventBus>();
eventBus.Subscribe(new NewsFeed.Services.ArticleCreatedHandler());

app.Run();
