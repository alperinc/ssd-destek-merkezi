using System.Net;

namespace Orion_GKK_UI.Demo
{
    /// <summary>
    /// 403 / 503 gibi durumlar için bağımsız, Türkçe açıklamalı küçük bir HTML sayfası yazar.
    /// Razor gerektirmez; middleware ve kimlik doğrulama olaylarından çağrılabilir.
    /// </summary>
    public static class DurumSayfasi
    {
        public static async Task YazAsync(HttpContext ctx, int kod, string baslik, string mesaj)
        {
            if (ctx.Response.HasStarted) return;

            var demo = ctx.RequestServices.GetService<Microsoft.Extensions.Options.IOptions<DemoAyarlari>>()?.Value.Enabled == true;
            var anaSayfa = ctx.User?.IsInRole(Roller.Servis) == true ? "/Servis/Index" : "/SsdBildirim/Dashboard";

            ctx.Response.Clear();
            ctx.Response.StatusCode = kod;
            ctx.Response.ContentType = "text/html; charset=utf-8";

            string E(string s) => WebUtility.HtmlEncode(s);
            var serit = demo
                ? "<div class=\"demo-serit\" role=\"note\">Demo ortamı — veriler kurgusaldır</div>"
                : "";

            var html = $@"<!DOCTYPE html>
<html lang=""tr""><head><meta charset=""utf-8""><meta name=""viewport"" content=""width=device-width, initial-scale=1"">
<title>{kod} - {E(baslik)}</title>
<style>
body{{margin:0;font-family:'Segoe UI',Arial,sans-serif;background:#f4f7f8;color:#1f2d3d}}
.demo-serit{{background:#ffc107;color:#212529;text-align:center;font-weight:600;padding:6px 12px;font-size:.9rem}}
.kutu{{max-width:520px;margin:12vh auto 0;background:#fff;border-radius:12px;padding:32px;box-shadow:0 4px 18px rgba(0,0,0,.08)}}
.kod{{font-size:.85rem;font-weight:700;color:#1b6775;letter-spacing:.08em}}
h1{{font-size:1.4rem;margin:.3rem 0 1rem}}
p{{line-height:1.5}}
a.btn{{display:inline-block;margin-top:12px;margin-right:8px;padding:10px 18px;border-radius:8px;background:#1b6775;color:#fff;text-decoration:none}}
a.btn.ikincil{{background:#e9eef0;color:#1f2d3d}}
a.btn:focus{{outline:3px solid #ffc107;outline-offset:2px}}
</style></head>
<body>{serit}
<main class=""kutu"" role=""main"">
<div class=""kod"">HATA {kod}</div>
<h1>{E(baslik)}</h1>
<p>{E(mesaj)}</p>
<a class=""btn ikincil"" href=""javascript:history.back()"">Geri dön</a>
<a class=""btn"" href=""{anaSayfa}"">Ana sayfa</a>
</main></body></html>";
            await ctx.Response.WriteAsync(html);
        }
    }
}
