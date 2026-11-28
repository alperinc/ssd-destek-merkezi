using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Http;
using Newtonsoft.Json;
using Orion_GKK_Api_Service.Models.DapperContext;
using Orion_GKK_Api_Service.Repositories.KontrolKayitRepository;
using Orion_GKK_Api_Service.Repositories.KontrolTanimRepository;
using Orion_GKK_Api_Service.Repositories.GkkKayitRepository;
using Orion_GKK_Api_Service.Repositories.StokHareketRepository;
using Orion_GKK_Api_Service.Repositories.StokRepository;
using Orion_GKK_Api_Service.Repositories.KontrolResimRepository;
using Orion_GKK_Api_Service.Repositories.IsemriRepository;
using Orion_GKK_Api_Service.Repositories.KontrolFormuRepository;
using Orion_GKK_Api_Service.Repositories.KontrolFormuKayitRepository;
using Orion_GKK_Api_Service.Repositories.SsdMusteriRepository;
using Orion_GKK_Api_Service.Repositories.SsdUrunRepository;
using Orion_GKK_Api_Service.Repositories.SsdServisRepository;
using Orion_GKK_Api_Service.Repositories.SsdTipRepository;
using Orion_GKK_Api_Service.Repositories.SsdYapiTipRepository;
using Orion_GKK_Api_Service.Repositories.SsdDurumRepository;
using Orion_GKK_Api_Service.Repositories.SsdAksiyonRepository;
using Orion_GKK_Api_Service.Repositories.SsdYonlendirenRepository;
using Orion_GKK_Api_Service.Repositories.SsdIadeRepository;
using Orion_GKK_Api_Service.Repositories.SsdPersonelRepository;
using Orion_GKK_Api_Service.Repositories.SsdSecimRepository;
using Orion_GKK_Api_Service.Repositories.SsdTeshisRepository;
using Orion_GKK_Api_Service.Repositories.SsdBildirimLogRepository;


using Orion_GKK_Api_Service.Repositories.SsdBildirimRepository;
using Orion_GKK_Api_Service.Repositories;


var builder = WebApplication.CreateBuilder(args);

// Demo modu (appsettings "Demo" bölümü / ortam değişkenleri). Kapalıyken davranış değişmez.
builder.Services.Configure<Orion_GKK_Api_Service.Middleware.DemoAyarlari>(builder.Configuration.GetSection("Demo"));
var demoAyarlari = builder.Configuration.GetSection("Demo").Get<Orion_GKK_Api_Service.Middleware.DemoAyarlari>()
                   ?? new Orion_GKK_Api_Service.Middleware.DemoAyarlari();
// Demo modunda yalnızca adı "_Demo" ile biten bir veritabanına bağlanılabilir; aksi hâlde uygulama açılmaz.
Orion_GKK_Api_Service.Middleware.DemoKorumasi.VeritabaniniDogrula(
    demoAyarlari, builder.Configuration.GetConnectionString("connection"));

// CORS: izin verilen domainler appsettings.json -> "Cors:AllowedOrigins" dizisinden okunur.
var corsOrigins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? Array.Empty<string>();
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowSpecificOrigins",
        policy =>
        {
            policy.WithOrigins(corsOrigins)
                  .AllowAnyMethod()
                  .AllowAnyHeader();
        });
});


// Repository ve servis kayıtları
builder.Services.AddTransient<Context>();
builder.Services.AddTransient<IKontrolTanimRepository, KontrolTanimRepository>();
builder.Services.AddTransient<IKontrolKayitRepository, KontrolKayitRepository>();
builder.Services.AddTransient<IGkkKayitRepository, GkkKayitRepository>();
builder.Services.AddTransient<IStokRepository, StokRepository>();
builder.Services.AddTransient<IStokHareketRepository, StokHareketRepository>();
builder.Services.AddTransient<IKontrolResimRepository, KontrolResimRepository>();
builder.Services.AddTransient<IIsemriRepository, IsemriRepository>();
builder.Services.AddTransient<IKontrolFormuRepository, KontrolFormuRepository>();
builder.Services.AddTransient<IKontrolFormuKayitRepository, KontrolFormuKayitRepository>();
builder.Services.AddTransient<ISsdMusteriRepository, SsdMusteriRepository>();
builder.Services.AddTransient<ISsdUrunRepository, SsdUrunRepository>();
builder.Services.AddTransient<ISsdServisRepository, SsdServisRepository>();
builder.Services.AddTransient<ISsdTipRepository, SsdTipRepository>();
builder.Services.AddTransient<ISsdYapiTipRepository, SsdYapiTipRepository>();
builder.Services.AddTransient<ISsdDurumRepository, SsdDurumRepository>();
builder.Services.AddTransient<ISsdAksiyonRepository, SsdAksiyonRepository>();
builder.Services.AddTransient<ISsdYonlendirenRepository, SsdYonlendirenRepository>();

builder.Services.AddTransient<ISsdBildirimRepository, SsdBildirimRepository>();
builder.Services.AddTransient<ISsdIadeRepository, SsdIadeRepository>();
builder.Services.AddTransient<ISsdPersonelRepository, SsdPersonelRepository>();
builder.Services.AddTransient<ISsdSecimRepository, SsdSecimRepository>();
builder.Services.AddTransient<ISsdTeshisRepository, SsdTeshisRepository>();
builder.Services.AddTransient<ISsdBildirimLogRepository, SsdBildirimLogRepository>();
builder.Services.AddTransient<Orion_GKK_Api_Service.Repositories.ServisPortalRepository.IServisPortalRepository,
                              Orion_GKK_Api_Service.Repositories.ServisPortalRepository.ServisPortalRepository>();
builder.Services.AddTransient<Orion_GKK_Api_Service.Repositories.OperatorKullaniciRepository.IOperatorKullaniciRepository,
                              Orion_GKK_Api_Service.Repositories.OperatorKullaniciRepository.OperatorKullaniciRepository>();
// Web Push
builder.Services.AddSingleton<WebPush.WebPushClient>();
builder.Services.AddTransient<Orion_GKK_Api_Service.Helpers.IPushService, Orion_GKK_Api_Service.Helpers.PushService>();
builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// CORS'u kullan (tanımlı policy ile)
app.UseCors("AllowSpecificOrigins");

// Di�er middleware'ler burada...
if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// wwwroot/images altındaki yüklenen resim ve imzaların sunulabilmesi için
app.UseStaticFiles();

app.UseExceptionHandler(errorApp =>
{
    errorApp.Run(async context =>
    {
        context.Response.StatusCode = (int)System.Net.HttpStatusCode.InternalServerError;
        context.Response.ContentType = "application/json";

        var errorFeature = context.Features.Get<IExceptionHandlerFeature>();
        if (errorFeature != null)
        {
            var ex = errorFeature.Error;

            // Gerçek hatayı her zaman sunucu tarafında logla
            var logger = context.RequestServices.GetRequiredService<ILogger<Program>>();
            logger.LogError(ex, "İşlenmeyen istisna oluştu. Yol: {Path}", context.Request.Path);

            // Detaylar (mesaj/stack trace) yalnızca geliştirme ortamında istemciye döner;
            // üretimde iç yapı sızmaması için genel mesaj gönderilir.
            object error = app.Environment.IsDevelopment()
                ? new { message = ex.Message, stackTrace = ex.StackTrace }
                : new { message = "Beklenmeyen bir hata oluştu. Lütfen daha sonra tekrar deneyin." };

            await context.Response.WriteAsync(JsonConvert.SerializeObject(error));
        }
    });
});

// API anahtarı kontrolü (/api/* yollarını korur)
app.UseMiddleware<Orion_GKK_Api_Service.Middleware.ApiKeyMiddleware>();

// Demo modunda silme, kullanıcı yönetimi, dosya yükleme vb. engeller (kapalıyken etkisiz)
app.UseMiddleware<Orion_GKK_Api_Service.Middleware.DemoEngelMiddleware>();

app.UseAuthorization();

app.MapControllers();

app.Run();
