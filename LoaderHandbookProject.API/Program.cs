using LoaderHandbookProject.Application.Services;
using LoaderHandbookProject.Application.Services.Implementations;
using LoaderHandbookProject.Application.Services.Interfaces;
using LoaderHandbookProject.Domain.Interfaces;
using LoaderHandbookProject.Infrastructure.PostgreSql;
using LoaderHandbookProject.Infrastructure.PostgreSql.Repositories;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<LoaderHandbookDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("PostgreSqlConnection")));

builder.Services.AddScoped<ILoaderRepository, LoaderRepository>();
builder.Services.AddScoped<ILoaderMalfunctionRepository, LoaderMalfunctionRepository>();

builder.Services.AddScoped<ILoaderService, LoaderService>();
builder.Services.AddScoped<ILoaderMalfunctionService, LoaderMalfunctionService>();

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

var app = builder.Build();

app.UseDefaultFiles();    
app.UseStaticFiles();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseCors("AllowAll");
app.MapControllers();


app.Run();
