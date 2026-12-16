using AutorizacionSri.Api.Authentication;
using AutorizacionSri.Application.Interfaces;
using AutorizacionSri.Application.Interfaces.ISri;
using AutorizacionSri.Application.Interfaces.IXml;
using AutorizacionSri.Infrastructure.Data;
using AutorizacionSri.Infrastructure.Security;
using AutorizacionSri.Infrastructure.Services;
using AutorizacionSri.Infrastructure.Services.SriServices;
using AutorizacionSri.Infrastructure.Services.XMLService;
using Microsoft.AspNetCore.Authentication;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;
using static AutorizacionSri.Infrastructure.Security.RsaService;

var builder = WebApplication.CreateBuilder(args);

//Base de datos
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<AutSriDbContext>(options => options.UseSqlServer(connectionString));

// api
builder.Services.AddControllers();
// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

// Autenticación
builder.Services.AddAuthentication("Integracion")
    .AddScheme<AuthenticationSchemeOptions, IntAuthenticationHandler>("Integracion", options => { });
// Autorización
builder.Services.AddAuthorization(options => 
{
    // Permitir acceso a integraciones con ambiente de pruebas habilitado
    options.AddPolicy("AmbientePruebas", policy =>
    {
        policy.RequireAuthenticatedUser();
        policy.RequireClaim("permite_pruebas", "True");
    });
    // Permitir acceso a integraciones con ambiente de producción habilitado
    options.AddPolicy("AmbienteProduccion", policy =>
    {
        policy.RequireAuthenticatedUser();
        policy.RequireClaim("permite_produccion", "True");
    });
});
// Configuración de opciones
builder.Services.Configure<RsaOptions>(builder.Configuration.GetSection("Rsa"));

//Services
builder.Services.AddScoped<ITokenService, TokenService>();
builder.Services.AddScoped<IEmpresaService, EmpresaService>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IRsaService, RsaService>();
//Firma
builder.Services.AddScoped<IFirmaService, FirmaElectronicaService>();
//XML
builder.Services.AddScoped<FacturaXMLService>();
builder.Services.AddScoped<NotaDebitoXMLService>();
builder.Services.AddScoped<GuiaRemisionXMLService>();
builder.Services.AddScoped<IXmlService, GenerarXmlService>();
//SRI
builder.Services.AddHttpClient<ISRIService, SriServiceClient>();

builder.Services.AddHttpClient<IActTokenService, ActTokenService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
