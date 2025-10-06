using NearDupFinder.Dominio.Repositorios;

using NearDupFinder.Aplicacion;
using NearDupFinder.Dominio.Entidades;
using NearDupFinder.Dominio.Interfaces;
using NearDupFinder.Dominio.Servicios;
using NearDupFinder.Infraestructura.Repositorios;
using NearDupFinder.Web.Components;



var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

builder.Services.AddSingleton<IDeteccionRepositorio, DeteccionRepositorio>();
builder.Services.AddSingleton<IItemRepositorio, ItemRepositorio>();
builder.Services.AddScoped<GestorClusters>(); // Asegúrate de tener esta interfaz
builder.Services.AddScoped<IServicioEstadosDuplicacion, ServicioEstadosDuplicacion>();

builder.Services.AddSingleton<IRepositorioUsuarios, UsuariosEnMemoriaRepositorio>();
builder.Services.AddScoped<IUsuarioService, UsuarioService>();
builder.Services.AddScoped<Seguridad>();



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

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();