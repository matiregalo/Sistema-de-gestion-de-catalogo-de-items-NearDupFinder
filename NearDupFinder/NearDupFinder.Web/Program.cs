 
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.Server.ProtectedBrowserStorage;
using Microsoft.EntityFrameworkCore;
using NearDupFinder.Aplicacion;
using NearDupFinder.Aplicacion.Interfaces;
using NearDupFinder.Dominio.Entidades;
using NearDupFinder.Dominio.Interfaces;
using NearDupFinder.Infraestructura;
using NearDupFinder.Infraestructura.Repositorios;
using NearDupFinder.Web.Auth;
using NearDupFinder.Web.Components;
//

using NearDupFinder.Aplicacion;
using NearDupFinder.Aplicacion.Services;
using NearDupFinder.Aplicacion.Servicios;
using NearDupFinder.Dominio.Interfaces;
using NearDupFinder.Infraestructura.Importacion;



var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

builder.Services.AddSingleton<IDeteccionRepositorio, DeteccionEnMemoriaRepository>();
builder.Services.AddScoped<IDeteccionService, DeteccionService>();

builder.Services.AddSingleton<IItemRepositorio, ItemEnMemoriaRepository>();
builder.Services.AddScoped<IItemService, ItemService>();

builder.Services.AddSingleton<IClusterRepositorio, ClusterEnMemoriaRepository>();
builder.Services.AddScoped<GestorClusters>(); 
builder.Services.AddScoped<IEstadosDuplicacionService, EstadoDuplicacionServiceService>();
builder.Services.AddScoped<IClusterService, ClusterService>();

builder.Services.AddSingleton<IUsuarioRepositorio, UsuariosEnMemoriaRepository>();
builder.Services.AddScoped<IUsuarioService, UsuarioService>();

builder.Services.AddSingleton<IAuditoriaRepository, AuditoriaEnMemoriaRepository>();
builder.Services.AddScoped<IAuditoriaService, AuditoriaService>();

builder.Services.AddScoped<Seguridad>();
builder.Services.AddScoped<LoginService>();

builder.Services.AddScoped<ICsvParserService, CsvParserService>();
builder.Services.AddScoped<IExportacionService, ExportacionService>();

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(connectionString));



builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.Cookie.Name = "auth_token";
        options.LoginPath = "/login";
        options.LogoutPath = "/logout";  
        options.AccessDeniedPath = "/access-denied";
        options.Cookie.MaxAge = TimeSpan.FromMinutes(30);
    });


builder.Services.AddScoped<ProtectedLocalStorage>();
builder.Services.AddCascadingAuthenticationState();
builder.Services.AddScoped<AuthenticationStateProvider, CustomAuthenticationStateProvider>();
builder.Services.AddAuthorizationCore();
 
builder.Services.AddHttpContextAccessor();


builder.Services.AddSingleton<ICatalogoRepositorio, CatalogoRepositorio>();
builder.Services.AddScoped<ICatalogoService, CatalogoService>();


var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseStaticFiles();
app.UseAntiforgery();

app.UseAuthentication();
app.UseAuthorization();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();