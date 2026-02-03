global using MyTasks.Models;
global using MyTasks.Data;
global using Dapper;
global using MyTasks.Repositories;
global using MyTasks.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorPages();
builder.Services.AddSession(option=>
{
    option.IdleTimeout = TimeSpan.FromMinutes(45);
});
builder.Services.AddScoped<ITacheRepo, TacheRepo>();
builder.Services.AddScoped<IStatutRepo, StatutRepo>();
builder.Services.AddScoped<IUtilisateurRepo, UtilisateurRepo>();
builder.Services.AddScoped<ITacheSvc, TacheSvc>();
builder.Services.AddScoped<IStatutSvc, StatutSvc>();
builder.Services.AddScoped<IUtilisateurSvc, UtilisateurSvc>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseSession();

app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();
app.MapRazorPages()
   .WithStaticAssets();

app.Run();
