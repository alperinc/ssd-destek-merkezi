using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Mvc.Razor;
using Orion_GKK_UI.Demo;
using Orion_GKK_UI.Security;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

// Ondalık sayılar kültürden bağımsız bağlanır (type="number" alanları tr kültüründe 100 kat büyüyordu).
builder.Services.AddControllersWithViews(o =>
    o.ModelBinderProviders.Insert(0, new Orion_GKK_UI.ModelBinding.OndalikModelBinderProvider()));

// API adresi config'den okunur (appsettings.json -> ApiSettings:BaseUrl).
// Tüm controller'lar isimsiz CreateClient() kullandığı için varsayılan client'a BaseAddress veriyoruz;
// böylece çağrılar "/api/..." şeklinde relative olabilir ve adres tek yerden yönetilir.
var apiBaseUrl = builder.Configuration["ApiSettings:BaseUrl"] ?? "http://localhost:5119";
var apiKey = builder.Configuration["ApiSettings:ApiKey"];
builder.Services.AddHttpClient(string.Empty, client =>
{
    client.BaseAddress = new Uri(apiBaseUrl);
    // Her API çağrısına API anahtarını otomatik ekle
    if (!string.IsNullOrEmpty(apiKey))
    {
        client.DefaultRequestHeaders.Add("X-Api-Key", apiKey);
    }
});

// Demo modu (appsettings "Demo" bölümü + ortam değişkenleri). Kapalıyken davranış değişmez.
builder.Services.Configure<DemoAyarlari>(builder.Configuration.GetSection("Demo"));

// Cookie tabanlı kimlik doğrulama
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Admin/Login";
        options.LogoutPath = "/Admin/Logout";
        options.AccessDeniedPath = "/Admin/Login";
        options.ExpireTimeSpan = TimeSpan.FromHours(8);
        options.SlidingExpiration = true;
        options.Cookie.HttpOnly = true;
        // HTTPS isteğinde Secure işaretlenir; dev'de HTTP üzerinde de çalışır. Üretim HTTPS olmalı.
        options.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
        options.Cookie.SameSite = SameSiteMode.Lax;
        options.Cookie.Name = "OrionSsd.Auth";

        // Servis portalı sayfaları kendi login ekranına yönlensin
        options.Events.OnRedirectToLogin = ctx =>
        {
            var hedef = ctx.Request.Path.StartsWithSegments("/Servis") ? "/Servis/Login" : "/Admin/Login";
            ctx.Response.Redirect(hedef + "?ReturnUrl=" + Uri.EscapeDataString(ctx.Request.Path));
            return Task.CompletedTask;
        };
        // Giriş yapmış ama yetkisi olmayan kullanıcıya 403 ve açıklama gösterilir.
        // (Önceden giriş sayfasına yönleniyordu; giriş sayfası da oturumu açık kullanıcıyı geri
        // yolladığı için servis kullanıcılarında sonsuz yönlendirme oluşuyordu.)
        options.Events.OnRedirectToAccessDenied = ctx =>
            DurumSayfasi.YazAsync(ctx.HttpContext, StatusCodes.Status403Forbidden,
                "Bu sayfaya erişim yetkiniz yok",
                "Hesabınızın rolü bu ekranı görüntülemeye yetkili değil. Gerekirse yöneticinizle görüşün.");
    });

// Varsayılan: tüm sayfalar operatör (Admin/User/Izleyici) rolü ister; istisnalar [AllowAnonymous]
// veya kendi [Authorize(Roles=...)] etiketiyle işaretlenir (örn. Servis portalı "Servis" rolü).
// Izleyici salt-okunurdur (IzleyiciMiddleware).
builder.Services.AddAuthorization(options =>
{
    options.FallbackPolicy = new AuthorizationPolicyBuilder()
        .RequireAuthenticatedUser()
        .RequireRole(Roller.Operator)
        .Build();
});

// dil icin lokalizasyon
builder.Services.AddLocalization(opt =>
{
    opt.ResourcesPath = "Resources";
});


builder.Services.AddMvc().AddViewLocalization(LanguageViewLocationExpanderFormat.Suffix).AddDataAnnotationsLocalization();
var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}
var supportedCultures = new[] { "en", "ru", "tr","ar" };
// Varsayılan kültür ayarlanabilir (Localization:DefaultCulture); belirtilmezse eskisi gibi "en".
var varsayilanKultur = builder.Configuration["Localization:DefaultCulture"];
if (string.IsNullOrWhiteSpace(varsayilanKultur) || !supportedCultures.Contains(varsayilanKultur))
    varsayilanKultur = supportedCultures[0];
var localizationOptions = new RequestLocalizationOptions().SetDefaultCulture(varsayilanKultur).AddSupportedCultures(supportedCultures).AddSupportedUICultures(supportedCultures);

localizationOptions.RequestCultureProviders.Insert(0, new CookieRequestCultureProvider());

app.UseRequestLocalization(localizationOptions);
app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();
// İzleyici rolü salt-okunur (her zaman); demo modu engelleri (yalnızca Demo:Enabled iken)
app.UseMiddleware<IzleyiciMiddleware>();
app.UseMiddleware<DemoMiddleware>();
app.UseAuthorization();

//var supportedCultures = new[] { "en", "ru", "tr" };
//var localizationOptions = new RequestLocalizationOptions().SetDefaultCulture(supportedCultures[2]).AddSupportedCultures(supportedCultures).AddSupportedUICultures(supportedCultures);
//app.UseRequestLocalization(localizationOptions);


app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Admin}/{action=Login}/{id?}");

app.Run();
