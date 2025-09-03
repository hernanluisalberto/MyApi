using MyApi.Models;
using MyApi.Services;
using MyApi.Mapping;

var builder = WebApplication.CreateBuilder(args);

// --- 1. MongoDB Settings ---
builder.Services.Configure<MongoDbSettings>(
    builder.Configuration.GetSection("MongoDbSettings"));

// --- 2. Application Services ---
builder.Services.AddSingleton<ProductService>();

// --- 3. AutoMapper ---
builder.Services.AddAutoMapper(typeof(AutoMapperProfile));

// --- 4. Controllers & Swagger ---
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Enable Swagger only in Development
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();

// Map API controllers
app.MapControllers();

app.Run();
