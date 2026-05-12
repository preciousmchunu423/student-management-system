
using ASPNETCore_DB.Data;
using ASPNETCore_DB.Interfaces;
using ASPNETCore_DB.Models;
using ASPNETCore_DB.Repositories;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

//Name : Service configuration block
//Purpose : Registers MVC, database contexts, Identity services, and custom repositories with dependency injection
//Re-use : None
//Method Parameters : None
//Output Type : None

// Add services to the container
builder.Services.AddControllersWithViews();

// Add SQLite database context for Student data
builder.Services.AddDbContext<SQLiteDBContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

// Add Login database context for Identity tables
builder.Services.AddDbContext<LoginDBContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

// Add Identity services with Role support
builder.Services.AddDefaultIdentity<IdentityUser>(options =>
    options.SignIn.RequireConfirmedAccount = false)
    .AddRoles<IdentityRole>()
    .AddEntityFrameworkStores<LoginDBContext>();

// Add IHttpContextAccessor for accessing HTTP context (required for file uploads)
builder.Services.AddSingleton<IHttpContextAccessor, HttpContextAccessor>();

// Add custom services for dependency injection
builder.Services.AddScoped<IExceptionFilter, CustomExceptionFilter>();
builder.Services.AddScoped<IDBInitializer, DBInitializerRepo>();
builder.Services.AddScoped<IStudent, StudentRepo>();

var app = builder.Build();

//Name : Middleware configuration block
//Purpose : Configures error handling, HTTPS redirection, static files, routing, authentication, and authorization
//Re-use : None
//Method Parameters : None
//Output Type : None

// Configure the HTTP request pipeline
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
} // end if
else
{
    app.UseDeveloperExceptionPage();
} // end else

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();  // Must be before UseAuthorization
app.UseAuthorization();

app.MapRazorPages();  // Required for Identity pages (Login, Register)

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

//Name : Role creation block
//Purpose : Creates default roles (Admin and User) if they do not exist in the database
//Re-use : RoleManager.RoleExistsAsync(), RoleManager.CreateAsync()
//Method Parameters : None
//Output Type : None
using (var scope = app.Services.CreateScope())
{
    var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
    var roles = new[] { "Admin", "User" };
    foreach (var role in roles)
    {
        if (!await roleManager.RoleExistsAsync(role))
        {
            await roleManager.CreateAsync(new IdentityRole(role));
        } // end if
    } // end foreach
} // end using

//Name : Default admin user creation block
//Purpose : Creates a default admin user with email admin@gmail.com if it does not exist
//Re-use : UserManager.FindByEmailAsync(), UserManager.CreateAsync(), UserManager.AddToRoleAsync()
//Method Parameters : None
//Output Type : None
using (var scope = app.Services.CreateScope())
{
    var userManager = scope.ServiceProvider.GetRequiredService<UserManager<IdentityUser>>();
    string email = "admin@gmail.com";
    string password = "Test!123";

    if (await userManager.FindByEmailAsync(email) == null)
    {
        var user = new IdentityUser();
        user.UserName = email;
        user.Email = email;

        await userManager.CreateAsync(user, password);
        await userManager.AddToRoleAsync(user, "Admin");
    } // end if
} // end using

app.Run();