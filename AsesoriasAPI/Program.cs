using AsesoriasAPI.Data;
using AsesoriasAPI.Repositories;
using AsesoriasAPI.Services;
using AsesoriasAPI.Validators;
using AsesoriasCore.Validators;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

builder.Services.AddDbContext<AsesoriasContext>(options =>
    options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString)));

builder.Services.AddScoped<AlumnoRepository>();
builder.Services.AddScoped<AsesoriaRepository>();
builder.Services.AddScoped<InscripcionRepository>();
builder.Services.AddScoped<RefreshTokenRepository>();

builder.Services.AddScoped<TokenService>();
builder.Services.AddScoped<AlumnoService>();
builder.Services.AddScoped<AsesoriaService>();
builder.Services.AddScoped<InscripcionService>();

builder.Services.AddScoped<AsesoriasAPI.Validators.RegistroValidator>();
builder.Services.AddScoped<LoginValidator>();
builder.Services.AddScoped<HorarioValidator>();
builder.Services.AddTransient<CreateEditAsesoriaValidator>();

var jwt = builder.Configuration.GetSection("JwtSettings");
var key = Encoding.UTF8.GetBytes(jwt["SecretKey"]!);
builder.Services
.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
.AddJwtBearer(o => o.TokenValidationParameters = new()
{
    ValidateIssuer = true,
    ValidateAudience = true,
    ValidateLifetime = true,
    ValidateIssuerSigningKey = true,
    ValidIssuer = jwt["Issuer"],
    ValidAudience = jwt["Audience"],
    IssuerSigningKey = new SymmetricSecurityKey(key),
    ClockSkew = TimeSpan.FromSeconds(0)
});

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<AsesoriasContext>();
    context.Database.EnsureCreated();
}

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();