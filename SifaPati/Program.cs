using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using SifaPati.Data;
using SifaPati.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(connectionString));
builder.Services.AddDatabaseDeveloperPageExceptionFilter();
builder.Services.AddScoped<HizmetService>();

builder.Services.AddDefaultIdentity<IdentityUser>(options => options.SignIn.RequireConfirmedAccount = true)
    .AddRoles<IdentityRole>()
    .AddEntityFrameworkStores<ApplicationDbContext>();
builder.Services.AddControllersWithViews();

var app = builder.Build();

if (args.Contains("--yonetici-olustur"))
{
    if (!app.Environment.IsDevelopment())
        throw new InvalidOperationException("Yönetici kurulumunu geliştirme ortamında çalıştırın.");

    var eposta = app.Configuration["Yonetici:Eposta"];
    var parola = app.Configuration["Yonetici:Parola"];
    if (string.IsNullOrWhiteSpace(eposta) || string.IsNullOrWhiteSpace(parola))
        throw new InvalidOperationException("Kurulum için Yonetici:Eposta ve Yonetici:Parola değerlerini girin.");

    using var kapsam = app.Services.CreateScope();
    await YoneticiHesabi.OlusturAsync(kapsam.ServiceProvider, eposta, parola);
    return;
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseMigrationsEndPoint();
}
else
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.MapRazorPages()
   .WithStaticAssets();

app.Run();
