using Microsoft.EntityFrameworkCore;
using Pictify.Features.Images.Application.Services;
using Pictify.Features.Images.Data;
using Pictify.Features.Users.Data;
using Pictify.SharedKernel;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Pictify.Features.ImageGuessingGame.Data;
using Pictify.Features.Leaderboard.Data;
using Pictify.Features.Users.Application.Configuration;
using Pictify.Features.Users.Application.Services;
using Pictify.Hubs;
using Pictify.Web.Config;
using Pictify.Features.Players.Data;
using Pictify.Features.Players.Application.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorPages();
builder.Services.AddControllersWithViews();
builder.Services.AddSignalR();
builder.Services.AddSingleton<IJwtSettings, JwtSettings>();
// Add services to the container.
builder.Services.AddScoped<AuthService>();
builder.Services.AddTransient<IPlayerFactory,PlayerFactory>();

// Configure JWT authentication
builder.Services.AddAuthentication(options =>
    {
        options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
        options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
    })
    .AddJwtBearer();
builder.Services.ConfigureOptions<JwtBearerConfig>();


builder.Services.AddAuthorization();

builder.Services.Scan(scan => scan
    .FromAssemblyOf<UserContext>()
    .AddClasses(classes => classes.AssignableTo(typeof(IValidator<>)))
    .AsImplementedInterfaces()
    .WithTransientLifetime());

// Configure DbContexts
builder.Services.AddDbContext<GameContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("AppDatabase")));

builder.Services.AddDbContext<UserContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("AppDatabase")));

builder.Services.AddDbContext<PlayerContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("AppDatabase")));

builder.Services.AddDbContext<ImageContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("AppDatabase")));

builder.Services.AddDbContext<LeaderboardContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("AppDatabase")));

builder.Services.AddMediatR(cfg =>
{
    cfg.RegisterServicesFromAssemblyContaining<UserContext>();
    cfg.RegisterServicesFromAssemblyContaining<PlayerContext>();
    cfg.RegisterServicesFromAssemblyContaining<ImageContext>();
});

builder.Services.AddScoped<ImageCsvProcessor>();
builder.Services.AddScoped<ImageUserUpload>();

var app = builder.Build();


using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var userContext = services.GetRequiredService<UserContext>();
    var playerContext = services.GetRequiredService<PlayerContext>();
    var imageContext = services.GetRequiredService<ImageContext>();
    var gameContext = services.GetRequiredService<GameContext>();
    var leaderboardContext = services.GetRequiredService<LeaderboardContext>();

    await userContext.Database.MigrateAsync();
    await playerContext.Database.MigrateAsync();
    await imageContext.Database.MigrateAsync();
    await gameContext.Database.MigrateAsync();
    await leaderboardContext.Database.MigrateAsync();

    if (!imageContext.Images.Any())
    {
        Console.WriteLine("Seeding the database");
        var csvProcessor = services.GetRequiredService<ImageCsvProcessor>();
        await csvProcessor.ProcessCsvAsync("db/label_mapping.csv", "db/image_mapping.csv");
    }
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();

app.UseStatusCodePages(async context =>
{
    var response = context.HttpContext.Response;
    if (response.StatusCode == 401)
    {
        await Task.Run(() => response.Redirect("/Login"));
    }
});

app.UseAuthentication();
app.UseAuthorization();

app.MapRazorPages();
app.MapControllers();
app.MapHub<ChatHub>("/chat");

app.Run();