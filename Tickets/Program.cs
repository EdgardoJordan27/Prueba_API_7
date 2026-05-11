using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using Tickets.Application.Interfaces;
using Tickets.Application.UseCases;
using Tickets.Domain.Interfaces;
using Tickets.Infrastructure.Persistence;
using Tickets.Infrastructure.Services;

var builder = WebApplication.CreateBuilder(args);

// 1. BASE DE DATOS + IDENTITY
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddIdentity<AppIdentityUser, IdentityRole>()
    .AddEntityFrameworkStores<AppDbContext>()
    .AddDefaultTokenProviders();

// 2. INYECCION DE DEPENDENCIAS
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IRoleRepository, RoleRepository>();
builder.Services.AddScoped<IJwtService, JwtService>();
builder.Services.AddScoped<AuthService>();
builder.Services.AddScoped<ITicketRepository, TicketRepository>();
builder.Services.AddScoped<TicketCase>();

// 3. AUTENTICACION JWT
builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = builder.Configuration["Jwt:Issuer"],
        ValidAudience = builder.Configuration["Jwt:Audience"],
        IssuerSigningKey = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]!))
    };
});

builder.Services.AddAuthorization();
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// 4. SEEDS - Roles y usuario admin por defecto
using (var scope = app.Services.CreateScope())
{
    var roleRepository = scope.ServiceProvider.GetRequiredService<IRoleRepository>();
    var userRepository = scope.ServiceProvider.GetRequiredService<IUserRepository>();

    // Crear roles por defecto
    var roles = new[] { "Admin", "User" };
    foreach (var role in roles)
    {
        await roleRepository.CreateRoleAsync(role);
    }

    // Crear usuario admin por defecto si no existe
    var adminEmail = "admin@admin.com";
    if (!await userRepository.UserExistsAsync(adminEmail))
    {
        var adminUser = new Tickets.Domain.Entities.User
        {
            FirstName = "Admin",
            LastName = "Admin",
            Email = adminEmail,
            Phone = "00000000",
            Password = "Admin123!"
        };

        var result = await userRepository.CreateUser(adminUser, "Admin123!");
        if (result != null)
        {
            await userRepository.AddToRoleAsync(result, "Admin");
        }
    }
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.Run();