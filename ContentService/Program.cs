using CmsApp.ContentService.Services;
using ContentService.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// PostgreSQL
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

// Controllers
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// RESTful HttpClient for UserService (Docker için doðru hostname!)
builder.Services.AddHttpClient("UserService", client =>
{
    client.BaseAddress = new Uri("http://user-service"); // docker-compose'da service adý
});

// Scoped services
builder.Services.AddScoped<UserHttpClient>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseRouting();
app.UseAuthorization();
app.MapControllers();
app.Run();
