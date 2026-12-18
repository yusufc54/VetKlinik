using System.Security.Claims;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using VetKlinik.Data;
using VetKlinik.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();
builder.Services.AddHttpContextAccessor();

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

// MCP ucunu API Key (X-API-KEY header) ile koruyoruz ve isteği yapan kullanıcıyı belirliyoruz.
app.Use(async (context, next) =>
{
    if (context.Request.Path.StartsWithSegments("/mcp"))
    {
        context.Response.Headers["Access-Control-Allow-Origin"] = "*";
        context.Response.Headers["Access-Control-Allow-Headers"] = "Content-Type, Authorization, X-API-KEY, X-USER-EMAIL, mcp-protocol-version, Mcp-Session-Id";
        context.Response.Headers["Access-Control-Allow-Methods"] = "GET, POST, DELETE, OPTIONS";

        if (HttpMethods.IsOptions(context.Request.Method))
        {
            context.Response.StatusCode = StatusCodes.Status204NoContent;
            return;
        }

        var beklenenAnahtar = builder.Configuration["McpApiKey"];
        if (string.IsNullOrEmpty(beklenenAnahtar) ||
            !context.Request.Headers.TryGetValue("X-API-KEY", out var gelenAnahtar) ||
            gelenAnahtar != beklenenAnahtar)
        {
            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
            context.Response.ContentType = "text/plain; charset=utf-8";
            await context.Response.WriteAsync("Yetkisiz erişim: Geçerli bir X-API-KEY gerekli.");
            return;
        }

        var userManager = context.RequestServices.GetRequiredService<UserManager<IdentityUser>>();
        IdentityUser? kullanici = null;

        // 1. Tarayıcı oturumu varsa oradan al, 2. Yoksa X-USER-EMAIL header'ından bul.
        var aktifUserId = context.User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!string.IsNullOrEmpty(aktifUserId))
        {
            kullanici = await userManager.FindByIdAsync(aktifUserId);
        }
        else if (context.Request.Headers.TryGetValue("X-USER-EMAIL", out var userEmail) &&
                 !string.IsNullOrWhiteSpace(userEmail))
        {
            kullanici = await userManager.FindByEmailAsync(userEmail.ToString().Trim());
        }

        if (kullanici is null)
        {
            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
            context.Response.ContentType = "text/plain; charset=utf-8";
            await context.Response.WriteAsync("Yetkisiz erişim: Geçerli bir X-USER-EMAIL header'ı gerekli.");
            return;
        }

        var adminVeyaVetMi = await userManager.IsInRoleAsync(kullanici, "Admin")
                             || await userManager.IsInRoleAsync(kullanici, "Veteriner");

        context.Items["McpUserId"] = kullanici.Id;
        context.Items["McpTumVeriyiGorebilir"] = adminVeyaVetMi;
    }

    await next();
});

app.MapMcp("/mcp");
app.Run();