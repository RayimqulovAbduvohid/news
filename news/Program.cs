using Microsoft.EntityFrameworkCore;
using news.News.Infrastructure;
using Minio;
using Minio.AspNetCore;
using news.News.Domain.Interfaces;
using news.News.Infrastructure.Repositories;
using news.News.Application.Services; // ✅ MinioService uchun qo‘shish kerak

var builder = WebApplication.CreateBuilder(args);

// 🔹 Repository ro‘yxatga olish
builder.Services.AddScoped<INewRepository, NewsRepository>();

// 🔹 DbContext sozlash
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

// 🔹 Controller va Swagger
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// 🔹 MinIO sozlash
builder.Services.AddMinio(config =>
{
    var minioSection = builder.Configuration.GetSection("Minio");

    config.WithEndpoint(minioSection["Endpoint"]);
    config.WithCredentials(minioSection["AccessKey"], minioSection["SecretKey"]);
    config.WithSSL(bool.Parse(minioSection["WithSSL"] ?? "false"));
});

// ✅ MinioClient va MinioService ni DI konteynerga ro‘yxatdan o‘tkazish
builder.Services.AddSingleton<MinioClient>(sp =>
{
    var config = builder.Configuration.GetSection("Minio");
    return (MinioClient)new MinioClient()
        .WithEndpoint(config["Endpoint"])
        .WithCredentials(config["AccessKey"], config["SecretKey"])
        .WithSSL(bool.Parse(config["WithSSL"] ?? "false"))
        .Build();
});

builder.Services.AddScoped<MinioService>(); // 🔥 Asosiy qator — shu kerak!

var app = builder.Build();

// 🔹 Middleware
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();
