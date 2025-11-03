using DAL;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")?.Replace("<%location%>", FileHelper.BasePath) ??
                       throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

// register "how to create a db when somebody asks for it"
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(connectionString));


// builder.Services.
// AddTransient<>();  -  create new one every time
// AddSingleton<>();  -  create new one first try all the next requests get exiting one
// AddScoped<>();  -  create new one for every web request

builder.Services.AddScoped<IConfigRepository, ConfigRepositoryDb>();
//builder.Services.AddScoped<IConfigRepository, ConfigRepositoryJson>();

builder.Services.AddScoped<IGameRepository, GameRepositoryDb>();
//builder.Services.AddScoped<IGameRepository, GameRepositoryJson>();

builder.Services.AddDatabaseDeveloperPageExceptionFilter();


builder.Services.AddRazorPages();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseMigrationsEndPoint();
} 
else {
    app.UseExceptionHandler("/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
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

// Debug: Console.WriteLine($"Database Path: {connectionString}");

app.Run();