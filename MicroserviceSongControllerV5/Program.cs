using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi;
using MicroserviceSongControllerV5.Data;
using MicroserviceSongControllerV5.Services;

var builder = WebApplication.CreateBuilder(args);

// Read the SQL Server connection string from appsettings.json ("ConnectionStrings:SongDb").
// Failing fast here gives a clear error if the configuration entry is missing.
var connectionString = builder.Configuration.GetConnectionString("SongDb")
    ?? throw new InvalidOperationException("Connection string 'SongDb' is not configured.");

// Register SongDbContext with the DI container.
// AddDbContext registers it as scoped (one instance per HTTP request) and configures
// EF Core to use SQL Server. EnableRetryOnFailure retries transient SQL errors.
builder.Services.AddDbContext<SongDbContext>(options =>
    options.UseSqlServer(connectionString, sql => sql.EnableRetryOnFailure()));

// Register the business/data-access service against its interface.
// AddScoped creates one SongService per HTTP request, matching the DbContext lifetime.
// SongsController receives it through its constructor.
builder.Services.AddScoped<ISongService, SongService>();

// Register MVC controllers (attribute-routed, controller-based Web API).
builder.Services.AddControllers();

// Discover API routes/metadata and generate the Swagger/OpenAPI document.
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "MicroserviceSongControllerV5",
        Version = "v1",
        Description = "Controller-based Web API for CRUD operations on the TBL_SONG table in SQL Server."
    });
});

var app = builder.Build();

// Expose Swagger UI while developing. The launch profiles set ASPNETCORE_ENVIRONMENT=Development,
// so the UI is available at http://localhost:5271/swagger.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/swagger/v1/swagger.json", "MicroserviceSongControllerV5 v1");
        options.DocumentTitle = "MicroserviceSongControllerV5 API";
    });
}
else
{
    // Outside local development, redirect plain HTTP requests to HTTPS.
    app.UseHttpsRedirection();
}

// Route incoming requests to the controller actions ([HttpGet], [HttpPost], etc.).
app.MapControllers();

app.Run();
