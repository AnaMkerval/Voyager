using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;
using System.Text.Json.Serialization;
using Voyage.Repositories;

using Voyager.API.Middleware;
using Voyager.Application.Interfaces;
using Voyager.Application.ServiceInterfaces;
using Voyager.Application.Services;
using Voyager.Persistance.Context;
using System.Text.Json.Serialization;
using Voyager.Persistance.Context;
var builder = WebApplication.CreateBuilder(args);


builder.Services.AddDbContext<VoyageDbContext>(options => options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));




builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
    });

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "Voyager API", Version = "v1" });


    c.AddSecurityDefinition("X-User-Id", new OpenApiSecurityScheme
    {
        Type = SecuritySchemeType.ApiKey,
        Name = "X-User-Id",
        In = ParameterLocation.Header,
        Description = "Paste the GUID used as user id (seeded or device-generated). Example: 11111111-1111-1111-1111-111111111111"
    });

    c.AddSecurityRequirement(new OpenApiSecurityRequirement {
        {
            new OpenApiSecurityScheme {
                Reference = new OpenApiReference {
                    Type = ReferenceType.SecurityScheme,
                    Id = "X-User-Id"
                },
                In = ParameterLocation.Header
            },
            new string[] {}
        }
    });
});


builder.Services.AddScoped(typeof(IBaseRepo<>), typeof(BaseRepo<>));
builder.Services.AddScoped<ITripRepo, TripRepo>();

builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<ITripService, TripService>();

builder.Services.AddScoped<ExceptionMiddleware>();
builder.Services.AddScoped<UserContextMiddleware>();


var app = builder.Build();
using (var scope = app.Services.CreateScope())

if (app.Environment.IsDevelopment())
{
    using var scope = app.Services.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<VoyageDbContext>();
    db.Database.Migrate();
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseMiddleware<ExceptionMiddleware>();
app.UseMiddleware<UserContextMiddleware>();




app.MapControllers();

app.Run();
