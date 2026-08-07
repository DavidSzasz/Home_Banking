using Services;
using Repository.Data;
using Microsoft.EntityFrameworkCore;


DotNetEnv.Env.Load(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, ".env"));

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddDbContext<HomeBankingDbContext>(options =>
{
    options.UseNpgsql(Environment.GetEnvironmentVariable("HomeBankingDb"));
});

builder.Services.AddScoped<PasswordHasher>();
builder.Services.AddScoped<TwooFA>();
builder.Services.AddScoped<RegistrationReq>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
