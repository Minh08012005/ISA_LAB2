using Microsoft.EntityFrameworkCore;
using PostService.Data;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Đăng ký Database Post
builder.Services.AddDbContext<PostServiceContext>(options =>
    options.UseSqlite("Data Source=post.db"));

// ĐĂNG KÝ NGƯỜI CANH CỔNG RABBITMQ
builder.Services.AddHostedService<RabbitMQConsumer>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
    using (var scope = app.Services.CreateScope())
    {
        var db = scope.ServiceProvider.GetRequiredService<PostServiceContext>();
        db.Database.EnsureCreated();
    }
}

app.MapControllers();
app.Run();