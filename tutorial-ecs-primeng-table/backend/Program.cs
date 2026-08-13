using Microsoft.EntityFrameworkCore;
using TutorialExample.Interfaces;
using TutorialExample.Models;
using TutorialExample.Repository;
using TutorialExample.Services;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// CONFIGURA EL DbContext (ajusta la cadena de conexión a tu BD).
builder.Services.AddDbContext<TutorialDbContext>(options => {
    options.UseSqlServer(builder.Configuration.GetConnectionString("DB_Tutorial"));
});

// INYECTA SERVICIOS Y REPOSITORIOS.
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<IUserRepository, UserRepository>();

// CORS: permite peticiones del frontend Angular durante el desarrollo.
builder.Services.AddCors();

WebApplication app = builder.Build();

app.UseCors(options => options.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader());

if (app.Environment.IsDevelopment()) {
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

await app.RunAsync();
