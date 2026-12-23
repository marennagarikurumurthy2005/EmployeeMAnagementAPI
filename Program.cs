
using EmployeeManagementAPI.Services;



var builder = WebApplication.CreateBuilder(args);

// Register controllers
builder.Services.AddSingleton<IEmployeeServices,EmployeeServices>();
builder.Services.AddControllers();

// Register Swagger services
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure middleware
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapGet("/", () =>
{
    return "Welcome to Employee Management API";
});

app.MapControllers();

app.Run();
