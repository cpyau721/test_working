using IMAS.API.Shared.Services;
using IMAS_API_Example.Shared.Infrastructure.Persistence;
using IMAS_API_Example.Shared.Middleware;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddDbContext<MyStoreDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("Store1Connection")));

builder.Services.AddMediatR(cfg => cfg.RegisterServicesFromAssemblyContaining<Program>());

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", builder =>
    {
        builder.AllowAnyOrigin()
               .AllowAnyMethod()
               .AllowAnyHeader();
    });
});

//image upload service
//builder.Services.AddScoped<IImageService, ImageService>();

var app = builder.Build();


if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference(options =>
    {
        // Object initializer
        options.WithTitle("IMAS-Store API");
        options.WithSidebar(true);
        options.WithTheme(ScalarTheme.Laserwave);
    });
    app.MapGet("/", () => Results.Redirect("/scalar"));
}

app.UseHttpsRedirection();

app.UseMiddleware<GlobalExceptionHandlingMiddleware>();

app.UseCors("AllowAll");

app.UseAuthorization();

app.MapControllers();

//app.MapGet("/status", () => "MyStore API online");
app.MapGet("/status", () => Results.Ok(new { status = "Online", title = "IMAS-Store API", timestamp = DateTime.Now.ToString("dd/MM/yyyy hh:mm tt") }));

ApplyMigration();
app.Run();


void ApplyMigration()
{
    //using var scope = app.Services.CreateScope();
    //var _MyDbStore = scope.ServiceProvider.GetRequiredService<MyStoreDbContext>();
    //_MyDbStore?.Database.Migrate();
}