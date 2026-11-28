using Microsoft.AspNetCore.Http;

namespace Orion_GKK_Api_Service.Helpers
{
    /// <summary>
    /// Yüklenen dosyalar için ortak doğrulama: uzantı whitelist'i, boyut limiti ve
    /// magic-byte (içerik imzası) kontrolü. Ayrıca path traversal / üzerine yazmayı
    /// önlemek için güvenli rastgele dosya adı üretir.
    /// </summary>
    public static class FileUploadValidator
    {
        // Bu sistemde yalnızca resim ve pdf yükleniyor.
        public static readonly string[] AllowedImageExtensions = { ".jpg", ".jpeg", ".png", ".pdf" };
        public const long MaxFileSizeBytes = 5 * 1024 * 1024; // 5 MB

        /// <summary>
        /// Dosyayı doğrular. Geçerliyse error null döner.
        /// </summary>
        public static (bool Ok, string? Error) Validate(
            IFormFile? file,
            string[]? allowedExtensions = null,
            long maxBytes = MaxFileSizeBytes)
        {
            allowedExtensions ??= AllowedImageExtensions;

            if (file == null || file.Length == 0)
                return (false, "Dosya seçilmedi veya boş.");

            if (file.Length > maxBytes)
                return (false, $"Dosya boyutu {maxBytes / (1024 * 1024)} MB'den büyük olamaz.");

            var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
            if (string.IsNullOrEmpty(ext) || !allowedExtensions.Contains(ext))
                return (false, "İzin verilmeyen dosya türü. İzin verilenler: " + string.Join(", ", allowedExtensions));

            if (!HasValidSignature(file, ext))
                return (false, "Dosya içeriği uzantısıyla uyuşmuyor (geçersiz veya bozuk dosya).");

            return (true, null);
        }

        /// <summary>
        /// Kullanıcının gönderdiği ad yerine güvenli, rastgele bir dosya adı üretir
        /// (path traversal ve mevcut dosyanın üzerine yazılmasını engeller).
        /// </summary>
        public static string SafeFileName(IFormFile file)
        {
            var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
            return Guid.NewGuid().ToString("N") + ext;
        }

        /// <summary>
        /// Dosyanın baş baytlarını (magic number) beklenen türle karşılaştırır.
        /// Uzantısı .jpg olan bir .exe/.html dosyasının yüklenmesini engeller.
        /// </summary>
        private static bool HasValidSignature(IFormFile file, string ext)
        {
            byte[] header = new byte[8];
            int read;
            using (var stream = file.OpenReadStream())
            {
                read = stream.Read(header, 0, header.Length);
            }
            if (read < 4)
                return false;

            bool StartsWith(params byte[] sig)
            {
                if (read < sig.Length) return false;
                for (int i = 0; i < sig.Length; i++)
                    if (header[i] != sig[i]) return false;
                return true;
            }

            switch (ext)
            {
                case ".jpg":
                case ".jpeg":
                    return StartsWith(0xFF, 0xD8, 0xFF);
                case ".png":
                    return StartsWith(0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A);
                case ".pdf":
                    return StartsWith(0x25, 0x50, 0x44, 0x46); // %PDF
                default:
                    return false;
            }
        }
    }
}
