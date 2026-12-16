using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ModelContextProtocol.AspNetCore;
using SifaPati.Areas.Identity;
using SifaPati.Data;
using SifaPati.Mcp;
using SifaPati.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(connectionString));
builder.Services.AddDatabaseDeveloperPageExceptionFilter();
builder.Services.AddScoped<HizmetService>();
builder.Services.AddScoped<VeterinerService>();
builder.Services.AddScoped<MusaitlikService>();
builder.Services.AddScoped<EvcilHayvanService>();
builder.Services.AddScoped<AsiKaydiService>();
builder.Services.AddScoped<RandevuService>();

builder.Services.AddDefaultIdentity<IdentityUser>(options => options.SignIn.RequireConfirmedAccount = true)
    .AddRoles<IdentityRole>()
    .AddErrorDescriber<HesapHatalari>()
    .AddUserManager<UyeKullaniciYoneticisi>()
    .AddEntityFrameworkStores<ApplicationDbContext>();
// Rol değişikliklerini açık oturumlara bir sonraki istekte yansıt.
builder.Services.Configure<SecurityStampValidatorOptions>(ayarlar => ayarlar.ValidationInterval = TimeSpan.Zero);
builder.Services.AddAuthentication().AddBearerToken(McpErisimi.Sema, ayarlar =>
    ayarlar.BearerTokenExpiration = TimeSpan.FromMinutes(15));
builder.Services.AddAuthorizationBuilder().AddPolicy(McpErisimi.Sema, ilke => ilke
    .AddAuthenticationSchemes(McpErisimi.Sema)
    .RequireAuthenticatedUser()
    .RequireRole(UyeKullaniciYoneticisi.UyeRolu)
    .RequireAssertion(McpErisimi.GuncelUyeMiAsync));
builder.Services.AddMcpServer()
    .WithHttpTransport(ayarlar => ayarlar.SessionMode = HttpServerSessionMode.Stateless)
    .WithRequestFilters(filtreler => filtreler.AddCallToolFilter(McpHatalari.Yakala))
    .WithTools<AsiTakvimiAraci>()
    .WithTools<UygunSaatlerAraci>()
    .WithTools<RandevuOlusturAraci>();
builder.Services.Configure<ProblemDetailsOptions>(ayarlar =>
{
    ayarlar.CustomizeProblemDetails = baglam =>
    {
        if (baglam.ProblemDetails is ValidationProblemDetails)
            baglam.ProblemDetails.Title = "Gönderilen bilgileri kontrol edin.";
    };
});
builder.Services.AddControllersWithViews(ayarlar =>
{
    ayarlar.ModelMetadataDetailsProviders.Add(new HesapDogrulamaMetinleri());
    var mesajlar = ayarlar.ModelBindingMessageProvider;
    mesajlar.SetAttemptedValueIsInvalidAccessor((_, alan) => $"{alan} alanına geçerli bir değer girin.");
    mesajlar.SetNonPropertyAttemptedValueIsInvalidAccessor(_ => "Geçerli bir değer girin.");
    mesajlar.SetValueIsInvalidAccessor(_ => "Geçerli bir değer seçin.");
});
builder.Services.AddRazorPages(ayarlar =>
{
    ayarlar.Conventions.AddAreaFolderApplicationModelConvention("Identity", "/Account",
        sayfa => sayfa.Filters.Add(new HesapBildirimleri()));
    foreach (var yol in new[] { "/Account/Manage/EnableAuthenticator", "/Account/Manage/Disable2fa" })
        ayarlar.Conventions.AddAreaPageApplicationModelConvention("Identity", yol,
            sayfa => sayfa.Filters.Add(new TypeFilterAttribute<DogrulamaOturumu>()));
});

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

app.UseAuthentication();
app.UseAuthorization();

app.MapMcp("/mcp").RequireAuthorization(McpErisimi.Sema);

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.MapRazorPages()
   .WithStaticAssets();

app.Run();
