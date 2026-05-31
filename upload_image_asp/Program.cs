using Microsoft.EntityFrameworkCore;
using upload_image_asp.Application.Mappers;
using upload_image_asp.Application.Services;
using upload_image_asp.Application.Services.Interface;
using upload_image_asp.Infrastructure.Data;
using upload_image_asp.Infrastructure.Repositories;
using upload_image_asp.Infrastructure.Repositories.Interface;

var builder = WebApplication.CreateBuilder(args);

#region Database
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")
    ));
#endregion

#region DI - Repository
builder.Services.AddScoped<IProductRepository, ProductRepository>();
#endregion

#region DI - Services
builder.Services.AddScoped<IFileService, FileService>();
builder.Services.AddScoped<IProductService, ProductService>();
#endregion

#region AutoMapper
builder.Services.AddAutoMapper(typeof(MapperProfile));
#endregion

#region Controllers + Swagger
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
#endregion

#region CORS (Optional but Recommended)
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll",
        policy =>
        {
            policy.AllowAnyOrigin()
                  .AllowAnyMethod()
                  .AllowAnyHeader();
        });
});
#endregion

var app = builder.Build();

#region Middleware Pipeline

// Swagger
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// HTTPS
app.UseHttpsRedirection();

// 👉 IMPORTANT: Enable static files (FOR IMAGE UPLOAD)
app.UseStaticFiles();

// CORS
app.UseCors("AllowAll");

// Authorization
app.UseAuthorization();

// Map Controllers
app.MapControllers();

#endregion

app.Run();