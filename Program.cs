using Microsoft.EntityFrameworkCore;
using WebAPI_40HRS_ThaiBevTest.Data;
using WebAPI_40HRS_ThaiBevTest.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddDbContext<ApplicationDBContext>(
    options => options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"))
);

// เพิ่ม CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

// เพิ่ม Swagger/OpenAPI
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
    {
        Title = "ThaiBev Test API",
        Version = "v1",
        Description = "API for User and Profile Management"
    });
});

// Install Services
builder.Services.AddScoped<UserService>();
builder.Services.AddScoped<FileStoreService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();

    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/swagger/v1/swagger.json", "ThaiBev Test API v1");
        options.RoutePrefix = string.Empty; // ให้ Swagger เป็นหน้าแรก (https://localhost:xxxx/)
    });
}

app.UseHttpsRedirection();

// ใช้ CORS (ต้องอยู่ก่อน UseAuthorization)
app.UseCors("AllowAll");

app.UseAuthorization();

app.MapControllers();

app.Run();
