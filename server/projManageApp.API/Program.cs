using Microsoft.EntityFrameworkCore;
using projManageApp.Core.Interfaces;
using projManageApp.Infrastructure.Data;
using projManageApp.Infrastructure.Repositories.Clients;
using projManageApp.Infrastructure.Repositories.Projects;
using projManageApp.Infrastructure.Services;


var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// builder.Services.AddControllers();
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles;
    });

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
// database
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Dependency Injection (Services)
builder.Services.AddScoped<IClientService, ClientService>();
builder.Services.AddScoped<IProjectService, ProjectService>();

// builder.Services.AddScoped<IPaymentService, PaymentService>();
// builder.Services.AddScoped<IProjectTaskService, ProjectTaskService>();
// builder.Services.AddScoped<IWebsiteMaintenanceService, WebsiteMaintenanceService>();

builder.Services.AddScoped<IClientRepository, ClientRepository>();
builder.Services.AddScoped<IProjectRepository, ProjectRepository>();


// CORS (Allow Frontend)
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend", policy =>
        policy.AllowAnyHeader()
              .AllowAnyMethod()
              .AllowAnyOrigin());
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseCors("AllowFrontend");

//  enable API controllers
app.MapControllers();

app.Run();

