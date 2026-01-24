using System.Security.Claims;
using System.Text;
using ClinicaCitas.Data;
using ClinicaCitas.Data.ConexionPostgres;
using ClinicaCitas.Interfaces;
using ClinicaCitas.Security;
using ClinicaCitas.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;

var builder = WebApplication.CreateBuilder(args);


// Aca se mirar si el Token es valido para acceder fuciones 
var jwtKey = builder.Configuration["JWT:Key"];
var jwtIssuer = builder.Configuration["JWT:Issuer"];
var jwtAudience = builder.Configuration["JWT:Audience"];

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)


.AddJwtBearer(opt =>
{
   opt.TokenValidationParameters = new TokenValidationParameters
   {
      ValidateIssuer = true,
      ValidateAudience = true,
      ValidateLifetime = true,
      ValidateIssuerSigningKey = true,

      ValidIssuer = jwtIssuer,
      ValidAudience =  jwtAudience,
      IssuerSigningKey = new SymmetricSecurityKey(
        Encoding.UTF8.GetBytes(jwtKey)
      ),
      RoleClaimType = ClaimTypes.Role
   }; 
});

var conexionString = builder.Configuration
    .GetSection("ConexionSetting")
    .GetValue<string>("ConexionPostgresSQL");

builder.Services.AddScoped<IConexion>(_ => new Conexion(conexionString));
builder.Services.AddScoped<ILoginData, LoginData>();
builder.Services.AddScoped<ILoginService, LoginService>();
builder.Services.AddScoped<IJWTHandle, JWTHandle>();
builder.Services.AddScoped<IPacienteData, PacienteData>();
builder.Services.AddScoped<IPacienteService, PacienteService>();
builder.Services.AddScoped<IAdministradorData, AdministradorData>();
builder.Services.AddScoped<IAdministradorService, AdministradorService>();
builder.Services.AddScoped<IDoctorService, DoctorService>();
builder.Services.AddScoped<IDoctorData, DoctorData>();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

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
