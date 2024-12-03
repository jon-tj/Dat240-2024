using Microsoft.EntityFrameworkCore;
using Pictify.Features.Images.Application.Services;
using Pictify.Features.Images.Data;
using Pictify.Features.Users.Data;
using Pictify.SharedKernel;
using Pictify.Features.Users.Domain;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using Pictify.Features.ImageGuessingGame.Data;
using Pictify.Features.Leaderboard.Data;
using Pictify.Features.Users.Application.Services;
using Pictify.Hubs;


var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorPages();
builder.Services.AddControllersWithViews();
builder.Services.AddSignalR();

// Add services to the container.
// builder.Services.AddControllers();
builder.Services.AddScoped<AuthService>();


// Add Identity services
builder.Services.AddIdentity<User, IdentityRole<Guid>>()
    .AddEntityFrameworkStores<UserContext>()
    .AddDefaultTokenProviders();


// Configure JWT ( Json Web Tokens ) user authentication,  SESSIONS < JWS "I AM COOLER" > COOKIES
builder.Services.AddAuthentication(options =>
    {
        options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
        options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
    })
    .AddJwtBearer(options =>
    {
        options.RequireHttpsMetadata = false;
        options.SaveToken = true;
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = builder.Configuration["Jwt:Issuer"],
            ValidAudience = builder.Configuration["Jwt:Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]!))
        };
    
        // Add this event handler to read from the cookie
        options.Events = new JwtBearerEvents
        {
            OnMessageReceived = context =>
            {
                context.Token = context.Request.Cookies["JwtToken"];
                return Task.CompletedTask;
            }
        };
    });

builder.Services.AddAuthorization();

builder.Services.Scan(scan => scan
    .FromAssemblyOf<UserContext>()
    .AddClasses(classes => classes.AssignableTo(typeof(IValidator<>)))
    .AsImplementedInterfaces()
    .WithTransientLifetime());


// Problems with migrations? Check ADD MIGRATIONS under the file commands.txt
builder.Services.AddDbContext<GameContext>(options =>
{
    options.UseSqlite(builder.Configuration.GetConnectionString("AppDatabase"));
});
builder.Services.AddDbContext<UserContext>(options =>
{
    options.UseSqlite(builder.Configuration.GetConnectionString("AppDatabase"));
});
builder.Services.AddDbContext<ImageContext>(options =>
{
    options.UseSqlite(builder.Configuration.GetConnectionString("AppDatabase"));
});
builder.Services.AddDbContext<LeaderboardContext>(options =>
{
    options.UseSqlite(builder.Configuration.GetConnectionString("AppDatabase"));
});

builder.Services.AddMediatR(cfg =>
{
    cfg.RegisterServicesFromAssemblyContaining<UserContext>();
    cfg.RegisterServicesFromAssemblyContaining<ImageContext>();
});

builder.Services.AddScoped<ImageCsvProcessor>();
builder.Services.AddScoped<ImageUserUpload>();

var app = builder.Build();


using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var userContext = services.GetRequiredService<UserContext>();
    var imageContext = services.GetRequiredService<ImageContext>();
    var gameContext = services.GetRequiredService<GameContext>();
    var leaderboardContext = services.GetRequiredService<LeaderboardContext>();

    // Migrate the database if necessary
    await userContext.Database.MigrateAsync();
    await imageContext.Database.MigrateAsync();
    await gameContext.Database.MigrateAsync();
    await leaderboardContext.Database.MigrateAsync();

    // Seed data if necessary
    if (imageContext.Images.Any())
    {
        Console.WriteLine("Database already seeded");
    }
    else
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
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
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

