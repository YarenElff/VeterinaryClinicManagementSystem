using Microsoft.EntityFrameworkCore;
using VeterinaryClinicManagementSystem.Data;
using Microsoft.AspNetCore.Identity;
using VeterinaryClinicManagementSystem.Models;
using VeterinaryClinicManagementSystem.Services;
using VeterinaryClinicManagementSystem.Mcp;
var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlite(
        builder.Configuration.GetConnectionString("DefaultConnection")));


builder.Services.AddIdentity<ApplicationUser, IdentityRole>()
    .AddEntityFrameworkStores<ApplicationDbContext>()
    .AddDefaultTokenProviders();

builder.Services.AddHttpContextAccessor();
builder.Services.AddMcpServer()
    .WithHttpTransport()
    .AddAuthorizationFilters()
    .WithTools<ClinicMcpTools>();

builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Account/Login";
});

// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddScoped<ServiceService>();
builder.Services.AddScoped<VeterinarianManagementService>();
builder.Services.AddScoped<SpecializationService>();
builder.Services.AddScoped<ClinicWorkingHoursService>();
builder.Services.AddScoped<PetService>();
builder.Services.AddScoped<VaccinationService>();
builder.Services.AddScoped<VeterinarianAvailabilityService>();
builder.Services.AddScoped<AppointmentService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.MapControllers();
app.MapMcp("/mcp").RequireAuthorization(policy =>
    policy.RequireRole("Uye"));

using (var scope = app.Services.CreateScope())
{
    await SeedData.InitializeAsync(scope.ServiceProvider);
}


app.Run();
