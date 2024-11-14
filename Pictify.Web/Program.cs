using Microsoft.EntityFrameworkCore;
using Pictify.Features.Images.Application.Services;
using Pictify.Features.Images.Data;
using Pictify.Features.Users.Data;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorPages();
builder.Services.AddDbContext<UserContext>(options =>
{
    options.UseSqlite(builder.Configuration.GetConnectionString("AppDatabase"));
});
builder.Services.AddDbContext<ImageContext>(options =>
{
    options.UseSqlite(builder.Configuration.GetConnectionString("AppDatabase"));
});

builder.Services.AddMediatR(cfg =>
{
    cfg.RegisterServicesFromAssemblyContaining<UserContext>();
    cfg.RegisterServicesFromAssemblyContaining<ImageContext>();
});

builder.Services.AddScoped<ImageCsvProcessor>();

var app = builder.Build();


// Seed the database
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var context = services.GetRequiredService<ImageContext>();
    if (context.Images.Any())
    {
        Console.WriteLine("Database already seeded");
    } else {
        Console.WriteLine("Seeding the database");
        var csvProcessor = services.GetRequiredService<ImageCsvProcessor>();
        await csvProcessor.ProcessCsvAsync("db/label_mapping.csv", "db/image_mapping.csv");
    } 
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapRazorPages();

app.Run();