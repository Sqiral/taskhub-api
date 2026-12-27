using Scalar.AspNetCore;
using TaskHub.Api.Application.Services;
using TaskHub.Api.Application.Interfaces.Services;
using TaskHub.Api.Application.Interfaces.Repositories;
using TaskHub.Api.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using TaskHub.Api.Infrastructure.Persistence.Repositories;
using TaskHub.Api.Application.Validators;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();
builder.Services.AddScoped<ITaskService, TaskService>();
builder.Services.AddScoped<ITaskRepository, TaskRepository>();
builder.Services.AddControllers();
builder.Services.AddApplicationValidators();

builder.Services.AddDbContext<ApplicationDbContext>(options => options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.MapControllers();
app.UseHttpsRedirection();


app.Run();