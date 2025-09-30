using Boilerplate.Infrastructure.DataAccess;
using Boilerplate.Shared.Configs;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.Configure<HttpClientsConfig>(builder.Configuration.GetSection("HttpClients"));
builder.Services.AddDbContext<ApplicationDbContext>(options => options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

// To register a new HTTP client:
// 1. Create a new interface in Application -> Contracts -> Integrations
// 2. Create the implementation of the interface in Infrastructure -> Integrations
// 3. Change base url in appsettings.json
// builder.Services.AddHttpClient<ISomeClient, SomeClient>((sp, httpClient) =>
// {
//     var config = sp.GetRequiredService<IOptions<HttpClientsConfig>>().Value;
//     httpClient.BaseAddress = new Uri("some-url");
// });

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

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
