using EmployeeManagement.BAL.AbstractFactory;
using EmployeeManagement.BAL.FactoryPattern;
using EmployeeManagement.BAL.Services.Implementation;
using EmployeeManagement.BAL.Services.Interface;
using EmployeeManagement.DAL.Data;
using EmployeeManagement.DAL.Mappings;
using EmployeeManagement.DAL.Repositories.Implementation;
using EmployeeManagement.DAL.Repositories.Interface;
using Microsoft.EntityFrameworkCore;


var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<AppDbContext>(option => option.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
builder.Services.AddScoped(typeof(IGenericRepository<>),typeof(GenericRepository<>));
builder.Services.AddScoped<IEmployeeRepository,EmployeeRepository>();
builder.Services.AddScoped<IOvertime_service,Overtime_Service>();

builder.Services.AddScoped<IAbstractOvertimeService, ABSOvertimeService>();

builder.Services.AddScoped<IEmployeeService,EmployeeService>();
builder.Services.AddAutoMapper(x => x.AddProfile<EmployeeMaping>());

builder.Services.AddScoped<DepartmentFactory>();
builder.Services.AddScoped<ABSDeptFactory>();
var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
