using Uapa.Test.Api.Extensions;
using Uapa.Test.Application.Application.Extensions;
using Uapa.Test.Infrastructure.Persistence.DependencyInjection; 

var builder = WebApplication.CreateBuilder(args);

// Servicios
builder.Services.AddControllers();
builder.Services.AddApplicationServices();
builder.Services.AddInfrastructurePersistence(builder.Configuration);
builder.Services.AddSwaggerDocumentation();
builder.Services.AddJwtAuthentication(builder.Configuration);

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAngular", p =>
            p.WithOrigins("http://localhost:4200")
                .AllowAnyHeader()
                .AllowAnyMethod() 
    );
});


var app = builder.Build();

await app.MigrateAndSeedAsync();
app.UseSwaggerDocumentation();

app.UseCors("AllowAngular");

app.UseAuthentication(); 
app.UseAuthorization();
app.MapControllers();
app.Run();