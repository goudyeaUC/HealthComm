using HealthCommBackend.Data;
using HealthCommBackend.Models;
using HealthCommBackend.Services;
using HealthCommBackend.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddDbContext<BackendDBContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services
    .AddIdentityApiEndpoints<ApplicationUser>()
    .AddRoles<IdentityRole>()
    .AddEntityFrameworkStores<BackendDBContext>()
    .AddSignInManager();

builder.Services.AddScoped<PatientAppointmentService>();
builder.Services.AddScoped<PrescriptionService>();
builder.Services.AddScoped<RefillRequestService>();

builder.Services.AddScoped<IUserRegistrationService, LoginService>();

builder.Services.AddTransient<IEmailSender<ApplicationUser>, TwoFactorEmailService>();

builder.Services.AddScoped<WaitTimeService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{   
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthentication();

app.UseAuthorization();

app.MapGroup("/identity").MapIdentityApi<ApplicationUser>();

app.MapControllers();

app.Run();
