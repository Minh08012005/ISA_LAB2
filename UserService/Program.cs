using Microsoft.EntityFrameworkCore;
using UserService.Data;



var builder = WebApplication.CreateBuilder(args);


//1. Dang ky Controllers
builder.Services.AddControllers();

// 2. Đăng ký CSDL SQLite
builder.Services.AddDbContext<UserServiceContext>(options =>
    options.UseSqlite("Data Source=user.db"));


// 3. Cấu hình Swagger (Nếu bạn muốn dùng để test API)
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();



// Add services to the container.





// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// 2. Lệnh : Tự động tạo file CSDL (user.db) khi chạy App
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<UserServiceContext>();
    db.Database.EnsureCreated();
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
