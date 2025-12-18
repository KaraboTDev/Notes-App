var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();

// Define a CORS policy that allows our Vue app to talk to this API
var allowedOrigins = "AllowedVueOrigin";

builder.Services.AddCors(options =>
{
    options.AddPolicy(name: allowedOrigins, policy =>
    {
        policy.WithOrigins("http://localhost:5173") // Vue dev server origin
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

var app = builder.Build();

// Configure the HTTP request pipeline.

// Use CORS before MapControllers
app.UseCors(allowedOrigins);

app.MapControllers();

app.Run();