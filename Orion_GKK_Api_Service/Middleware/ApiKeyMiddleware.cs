using System.Security.Cryptography;
using System.Text;

namespace Orion_GKK_Api_Service.Middleware
{
    /// <summary>
    /// /api/* isteklerinde "X-Api-Key" başlığını config'deki anahtarla karşılaştırır.
    /// Eşleşmezse 401 döner. CORS preflight (OPTIONS) ve api dışı yollar (swagger vb.) muaftır.
    /// </summary>
    public class ApiKeyMiddleware
    {
        public const string HeaderName = "X-Api-Key";

        private readonly RequestDelegate _next;
        private readonly string? _configuredKey;

        public ApiKeyMiddleware(RequestDelegate next, IConfiguration configuration)
        {
            _next = next;
            _configuredKey = configuration["ApiKey"];
        }

        public async Task InvokeAsync(HttpContext context)
        {
            var path = context.Request.Path;

            // Yalnızca /api yollarını koru; preflight isteklerini serbest bırak
            if (!path.StartsWithSegments("/api") ||
                HttpMethods.IsOptions(context.Request.Method))
            {
                await _next(context);
                return;
            }

            // Anahtar yapılandırılmamışsa (yanlış kurulum) erişimi reddet
            if (string.IsNullOrEmpty(_configuredKey))
            {
                await WriteUnauthorized(context, "API anahtarı sunucuda yapılandırılmamış.");
                return;
            }

            if (!context.Request.Headers.TryGetValue(HeaderName, out var providedKey) ||
                !IsValid(providedKey.ToString()))
            {
                await WriteUnauthorized(context, "Geçersiz veya eksik API anahtarı.");
                return;
            }

            await _next(context);
        }

        private bool IsValid(string provided)
        {
            if (string.IsNullOrEmpty(provided))
                return false;

            var a = Encoding.UTF8.GetBytes(provided);
            var b = Encoding.UTF8.GetBytes(_configuredKey!);
            return CryptographicOperations.FixedTimeEquals(a, b);
        }

        private static async Task WriteUnauthorized(HttpContext context, string message)
        {
            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
            context.Response.ContentType = "application/json";
            await context.Response.WriteAsync($"{{\"message\":\"{message}\"}}");
        }
    }
}
