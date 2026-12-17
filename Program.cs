using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using VetKlinik.Data;
using VetKlinik.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

// SQLite veritabanı bağlantısı
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

// ASP.NET Core Identity ve Rol ayarları
builder.Services.AddIdentity<IdentityUser, IdentityRole>(options =>
{
    // Ödevde Admin şifresi "sau" istendiği için şifre kurallarını gevşetiyoruz.
    options.Password.RequiredLength = 3;
    options.Password.RequireDigit = false;
    options.Password.RequireUppercase = false;
    options.Password.RequireLowercase = false;
    options.Password.RequireNonAlphanumeric = false;

    // Aynı e-posta ile birden fazla kayıt yapılmasını engeller.
    options.User.RequireUniqueEmail = true;
})
.AddEntityFrameworkStores<ApplicationDbContext>()
.AddDefaultTokenProviders();

// Giriş yapmamış veya yetkisiz kullanıcıların yönlendirileceği adresler
builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Hesap/Giris";
    options.AccessDeniedPath = "/Hesap/Yasak";
});

// Kendi servis katmanı kayıtlarımız (Dependency Injection)
builder.Services.AddScoped<VeterinerServisiArayuz, VeterinerServisi>();
builder.Services.AddScoped<IRandevuServisi, RandevuServisi>();
builder.Services.AddScoped<KlinikServisi>();
builder.Services
    .AddMcpServer()
    .WithHttpTransport()
    .WithToolsFromAssembly();
var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

// DİKKAT: Sıra önemlidir! Önce kimlik doğrulama (Authentication), sonra yetkilendirme (Authorization).
app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

// Uygulama her başladığında roller ve başlangıç hesapları yoksa oluşturulur.
await Kimlik.BaslatAsync(app.Services);
app.MapMcp("/mcp");
app.Run();