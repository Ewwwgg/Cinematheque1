using Cinematheque.Data;
using Cinematheque.Interfaces;
using Cinematheque.Repositories;
using Cinematheque.Services;
using Microsoft.EntityFrameworkCore;
using Cinematheque.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection") 
        ?? "Server=(localdb)\\mssqllocaldb;Database=CinemathequeDb;Trusted_Connection=True;MultipleActiveResultSets=true"));

builder.Services.AddScoped<IMovieRepository, MovieRepository>();
builder.Services.AddScoped<IDirectorRepository, DirectorRepository>();
builder.Services.AddScoped<IMovieService, MovieService>();
builder.Services.AddScoped<IDirectorService, DirectorService>();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    try {
        context.Database.Migrate();
        if (!context.Directors.Any())
        {
            context.Directors.AddRange(
                new Director { Name = "Крістофер Нолан" },
                new Director { Name = "Квентін Тарантіно" }
            );
            context.SaveChanges();
        }
    } catch { }
}

app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Movies}/{action=Index}/{id?}");

app.Run();

