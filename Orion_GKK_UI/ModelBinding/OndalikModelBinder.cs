using System.Globalization;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace Orion_GKK_UI.ModelBinding
{
    /// <summary>
    /// decimal / double alanlarını kültürden bağımsız okur.
    /// Tarayıcılar type="number" alanlarını her zaman "1250.50" biçiminde gönderir; varsayılan
    /// bağlayıcı tr kültüründe noktayı binlik ayırıcı sayıp değeri 100 kat büyütüyordu.
    /// Kural: virgül varsa Türkçe biçim ("1.250,50"), yoksa değişmez biçim ("1250.50").
    /// </summary>
    public class OndalikModelBinder : IModelBinder
    {
        public Task BindModelAsync(ModelBindingContext ctx)
        {
            var sonuc = ctx.ValueProvider.GetValue(ctx.ModelName);
            if (sonuc == ValueProviderResult.None) return Task.CompletedTask;

            ctx.ModelState.SetModelValue(ctx.ModelName, sonuc);
            var metin = sonuc.FirstValue?.Trim();
            if (string.IsNullOrEmpty(metin))
            {
                // Boş değer: nullable ise null, değilse varsayılan doğrulama hatası
                if (Nullable.GetUnderlyingType(ctx.ModelType) != null) ctx.Result = ModelBindingResult.Success(null);
                return Task.CompletedTask;
            }

            var kultur = metin.Contains(',') ? CultureInfo.GetCultureInfo("tr-TR") : CultureInfo.InvariantCulture;
            var tip = Nullable.GetUnderlyingType(ctx.ModelType) ?? ctx.ModelType;
            const NumberStyles stil = NumberStyles.Number;

            if (tip == typeof(decimal) && decimal.TryParse(metin, stil, kultur, out var d))
                ctx.Result = ModelBindingResult.Success(d);
            else if (tip == typeof(double) && double.TryParse(metin, stil | NumberStyles.AllowExponent, kultur, out var db))
                ctx.Result = ModelBindingResult.Success(db);
            else
                ctx.ModelState.TryAddModelError(ctx.ModelName, $"'{metin}' geçerli bir sayı değil.");

            return Task.CompletedTask;
        }
    }

    public class OndalikModelBinderProvider : IModelBinderProvider
    {
        public IModelBinder? GetBinder(ModelBinderProviderContext context)
        {
            var tip = Nullable.GetUnderlyingType(context.Metadata.ModelType) ?? context.Metadata.ModelType;
            return tip == typeof(decimal) || tip == typeof(double) ? new OndalikModelBinder() : null;
        }
    }
}
