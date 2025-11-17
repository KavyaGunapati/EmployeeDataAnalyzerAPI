using EmployeeDataAnalyzerAPI.Data;
using EmployeeDataAnalyzerAPI.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddDbContext<AppDbContext>(options => options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
builder.Services.AddScoped<IEmployeeService, EmployeeService>();
builder.Services.AddAutoMapper(typeof(Program));
var app = builder.Build();

using(var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    
    if (!dbContext.Employees.Any())
    {
        var filePath = Path.Combine(Directory.GetCurrentDirectory(), "Data", "EmployeeData.json");
        var employees = JsonDataLoader.LoadEmployeedata(filePath);
        employees = employees.Where(e => !string.IsNullOrEmpty(e.Name) && !string.IsNullOrEmpty(e.Department) && e.Skills!=null && e.Skills.Count>0).ToList();
        if (employees.Any())
        {
            dbContext.Employees.AddRange(employees);
            dbContext.SaveChanges();
        }
    }
}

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
