using Portal.GestionWeb;
using Modulos.GestionPersonal.Pages;
using Portal.Negocio.Data;
using Portal.Negocio.Services;
using Microsoft.EntityFrameworkCore;
using MudBlazor.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

builder.Services.AddMudServices();

var connectionString = builder.Configuration.GetConnectionString("Postgres")
    ?? throw new InvalidOperationException("Connection string 'Postgres' was not found.");

builder.Services.AddDbContextFactory<PersonnelDbContext>(options =>
    options.UseNpgsql(connectionString));

builder.Services.AddScoped<PersonnelService>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseAntiforgery();

using (var scope = app.Services.CreateScope())
{
    await DatabaseSeeder.SeedAsync(scope.ServiceProvider);
}

app.MapRazorComponents<App>()
    .AddAdditionalAssemblies(typeof(Dashboard).Assembly)
    .AddInteractiveServerRenderMode();

app.Run();
