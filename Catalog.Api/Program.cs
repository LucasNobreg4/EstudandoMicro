using Catalog.Api.Data;
using Catalog.Api.Repositories;
using Catalog.Api.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var connectionString = builder.Configuration.GetConnectionString("CatalogDb")
    ?? "Server=localhost,1201;Database=CatalogDb;User Id=sa;Password=SenhaDbLivros01;TrustServerCertificate=True;Encrypt=False;";

builder.Services.AddDbContext<LivrosContext>(options =>
    options.UseSqlServer(connectionString));

builder.Services.AddScoped<ILivroRepository, LivroRepository>();
builder.Services.AddScoped<ILivroService, LivroService>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();

    using var scope = app.Services.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<LivrosContext>();

    const int maxRetries = 10;
    for (var attempt = 1; attempt <= maxRetries; attempt++)
    {
        try
        {
            db.Database.EnsureCreated();
            break;
        }
        catch when (attempt < maxRetries)
        {
            await Task.Delay(TimeSpan.FromSeconds(2));
        }
    }
}

app.UseHttpsRedirection();

app.MapControllers();

app.Run();
