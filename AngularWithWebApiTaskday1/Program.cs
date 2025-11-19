var builder = WebApplication.CreateBuilder(args);
builder.Services.AddScoped<AngularWithWebApiTaskday1.Services.Interface.IEmployeeService, AngularWithWebApiTaskday1.Services.Implementation.EmployeeService>();
builder.Services.AddScoped<AngularWithWebApiTaskday1.Repository.Interface.IEmployeeRepository, AngularWithWebApiTaskday1.Repository.Implementation.EmployeeRepository>();

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAngularApp",
        policy =>
        {
            policy.WithOrigins("http://localhost:4200") 
                  .AllowAnyHeader()
                  .AllowAnyMethod();
        });
});

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();
app.UseCors("AllowAngularApp");

app.MapControllers();

app.Run();
