using martInventoryAI.Data;
using martInventoryAI.Models;
using martInventoryAI.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using OfficeOpenXml;
using System.ComponentModel;

var builder = WebApplication.CreateBuilder(args);

// EPPlus 8 license (non-commercial use)
// For EPPlus 8, prefer the helper methods instead of the old LicenseContext property.
ExcelPackage.License.SetNonCommercialPersonal("BKmartInventoryAIApplication");

// DB
builder.Services.AddDbContext<ApplicationDbContext>(options =>
	options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Identity + Roles
builder.Services.AddDefaultIdentity<ApplicationUser>(options =>
		options.SignIn.RequireConfirmedAccount = false)
	.AddRoles<IdentityRole>()
	.AddEntityFrameworkStores<ApplicationDbContext>();

// MVC
builder.Services.AddControllersWithViews();

// Services
builder.Services.AddScoped<ForecastService>();
builder.Services.AddScoped<AlertService>();

var app = builder.Build();

// Seed fixed Admin user + role
using (var scope = app.Services.CreateScope())
{
	var services = scope.ServiceProvider;
	var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();
	var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();

	const string adminRole = "Admin";
	const string adminEmail = "karthimabalu@gmail.com";
	const string adminPassword = "Karthimabalu@123";

	if (!await roleManager.RoleExistsAsync(adminRole))
	{
		await roleManager.CreateAsync(new IdentityRole(adminRole));
	}

	var adminUser = await userManager.FindByEmailAsync(adminEmail);
	if (adminUser == null)
	{
		adminUser = new ApplicationUser
		{
			UserName = adminEmail,
			Email = adminEmail,
			EmailConfirmed = true,
			FullName = "Admin"
		};

		var result = await userManager.CreateAsync(adminUser, adminPassword);
		if (result.Succeeded)
		{
			await userManager.AddToRoleAsync(adminUser, adminRole);
		}
		else
		{
			throw new Exception(string.Join("; ", result.Errors.Select(e => e.Description)));
		}
	}
	else if (!await userManager.IsInRoleAsync(adminUser, adminRole))
	{
		await userManager.AddToRoleAsync(adminUser, adminRole);
	}
}

if (!app.Environment.IsDevelopment())
{
	app.UseExceptionHandler("/Home/Error");
	app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

// Default route: Dashboard
app.MapControllerRoute(
	name: "default",
	pattern: "{controller=Dashboard}/{action=Index}/{id?}");

app.MapRazorPages();

app.Run();
