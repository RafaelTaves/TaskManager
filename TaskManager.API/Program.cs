using TaskManager.Application.UseCases.DeleteTask;
using TaskManager.Application.UseCases.GetAllTasks;
using TaskManager.Application.UseCases.GetTaskById;
using TaskManager.Domain.Repositories;
using TaskManager.Application.UseCases.RegisterTask;
using TaskManager.Infrastructure;
using TaskManager.Infrastructure.Repositories;
using TaskManager.Application.UseCases.UpdateTask;

var builder = WebApplication.CreateBuilder(args);
var jsonFilePath = Path.GetFullPath(Path.Combine(
    builder.Environment.ContentRootPath,
    "..",
    "TaskManager.Infrastructure",
    "Data",
    "tasks.json"));

// Add services to the container.

builder.Services.AddControllers();
builder.Services.AddSingleton(new JsonDatabaseSettings
{
    FilePath = jsonFilePath
});
builder.Services.AddScoped<ITaskRepository, TaskRepository>();
builder.Services.AddScoped<GetAllTasksUseCase>();
builder.Services.AddScoped<GetTaskByIdUseCase>();
builder.Services.AddScoped<DeleteTaskUseCase>();
builder.Services.AddScoped<RegisterTaskUseCase>();
builder.Services.AddScoped<UpdateTaskUseCase>();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddSwaggerGen();

var app = builder.Build();

var dataFolderPath = Path.GetDirectoryName(jsonFilePath)
    ?? throw new InvalidOperationException("Invalid JSON database path.");

if (!Directory.Exists(dataFolderPath))
{
    Directory.CreateDirectory(dataFolderPath);
}

if (!File.Exists(jsonFilePath))
{
    File.WriteAllText(jsonFilePath, "[]");
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
