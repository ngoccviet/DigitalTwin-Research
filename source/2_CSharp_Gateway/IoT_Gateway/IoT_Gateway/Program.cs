using IoT_Gateway.Services;

var builder = WebApplication.CreateBuilder(args);

// --- 1. THÊM CẤU HÌNH CORS VÀO ĐÂY ---
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowReactApp", policy =>
    {
        policy.WithOrigins("http://localhost:5173") // Cho phép web React ở cổng 5173 truy cập
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});
// --------------------------------------

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddSingleton<PlcService>();
// Đăng ký dịch vụ Background Worker để chạy song song với Web API
builder.Services.AddHostedService<PlcWorkerService>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseAuthorization();

// --- 2. KÍCH HOẠT CORS VÀO ĐÂY (PHẢI NẰM TRƯỚC MapControllers) ---
app.UseCors("AllowReactApp");
// -----------------------------------------------------------------

app.MapControllers();

app.Run();