using EmployeeManagementSystem.Data;
using EmployeeManagementSystem.Demo;
using EmployeeManagementSystem.Models;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
var demoMode = builder.Configuration.GetValue<bool>("DEMO_MODE");
builder.Services.AddDbContext<ApplicationDbContext>(options => {
    if (demoMode) options.UseSqlite(DemoDatabase.ConnectionString(builder.Configuration));
    else options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection") ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found."));
});
builder.Services.AddDatabaseDeveloperPageExceptionFilter();
builder.Services.AddDefaultIdentity<IdentityUser>(options => options.SignIn.RequireConfirmedAccount = true)
    .AddEntityFrameworkStores<ApplicationDbContext>();
builder.Services.AddControllersWithViews();
builder.Services.Configure<ForwardedHeadersOptions>(options => {
    options.ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto;
    if (demoMode) { options.KnownNetworks.Clear(); options.KnownProxies.Clear(); }
});
var app = builder.Build();
app.UseForwardedHeaders();
if (demoMode) {
    using var scope = app.Services.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    db.Database.EnsureCreated();
    if (!db.Employees.Any()) {
        db.Employees.AddRange(
            new Employee { Name="Aarav Sharma", Department="IT", Email="aarav@example.test", Salary=42000 },
            new Employee { Name="Aanya Verma", Department="HR", Email="aanya@example.test", Salary=38000 },
            new Employee { Name="Kabir Mehta", Department="Finance", Email="kabir@example.test", Salary=46000 },
            new Employee { Name="Diya Singh", Department="IT", Email="diya@example.test", Salary=51000 },
            new Employee { Name="Ishita Patel", Department="Operations", Email="ishita@example.test", Salary=36000 }
        );
        await db.SaveChangesAsync();
    }
    var users = scope.ServiceProvider.GetRequiredService<UserManager<IdentityUser>>();
    if (await users.FindByEmailAsync("demo@employees.example") is null) {
        var result = await users.CreateAsync(new IdentityUser { UserName="demo@employees.example", Email="demo@employees.example", EmailConfirmed=true }, "Demo@Employees2026!");
        if (!result.Succeeded) throw new InvalidOperationException("Unable to initialize the demo account.");
    }
    app.Use(async (context, next) => {
        var path = context.Request.Path;
        if (path.StartsWithSegments("/Identity/Account/Manage") || path.StartsWithSegments("/Identity/Account/Register") || path.StartsWithSegments("/Identity/Account/ForgotPassword") || path.StartsWithSegments("/Identity/Account/ResetPassword")) {
            context.Response.StatusCode = 403;
            await context.Response.WriteAsync("Account changes and registration are unavailable in the shared demo. Return to the home page to enter the demo workspace.");
            return;
        }
        await next();
    });
}
if (app.Environment.IsDevelopment()) app.UseMigrationsEndPoint();
else { app.UseExceptionHandler("/Home/Error"); app.UseHsts(); }
if (!demoMode) app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();
app.MapGet("/health", () => Results.Ok(new { status="ok", demo=demoMode }));
app.MapControllerRoute("default", "{controller=Home}/{action=Index}/{id?}");
app.MapRazorPages();
app.Run();
