using Microsoft.AspNetCore.Http;
using Orion_GKK_Api_Service.Helpers;
using Xunit;

namespace Orion_GKK_Api_Service.Tests;

public class FileUploadValidatorTests
{
    // Magic-byte imzaları
    private static readonly byte[] PngHeader = { 0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A, 0x00, 0x00 };
    private static readonly byte[] JpgHeader = { 0xFF, 0xD8, 0xFF, 0xE0, 0x00, 0x10 };
    private static readonly byte[] PdfHeader = { 0x25, 0x50, 0x44, 0x46, 0x2D, 0x31 }; // %PDF-1

    private static IFormFile MakeFile(string fileName, byte[] content)
    {
        var ms = new MemoryStream(content);
        return new FormFile(ms, 0, content.Length, "file", fileName);
    }

    [Fact]
    public void Validate_NullDosya_DonerHata()
    {
        var (ok, error) = FileUploadValidator.Validate(null);
        Assert.False(ok);
        Assert.NotNull(error);
    }

    [Fact]
    public void Validate_BosDosya_DonerHata()
    {
        var (ok, _) = FileUploadValidator.Validate(MakeFile("x.png", Array.Empty<byte>()));
        Assert.False(ok);
    }

    [Fact]
    public void Validate_BoyutAsimi_DonerHata()
    {
        // Geçerli PNG içeriği ama küçük limitin üzerinde
        var (ok, error) = FileUploadValidator.Validate(MakeFile("x.png", PngHeader), maxBytes: 5);
        Assert.False(ok);
        Assert.Contains("MB", error);
    }

    [Fact]
    public void Validate_GecerliPng_DonerOk()
    {
        var (ok, error) = FileUploadValidator.Validate(MakeFile("resim.png", PngHeader));
        Assert.True(ok);
        Assert.Null(error);
    }

    [Fact]
    public void Validate_GecerliJpg_DonerOk()
    {
        var (ok, _) = FileUploadValidator.Validate(MakeFile("resim.jpg", JpgHeader));
        Assert.True(ok);
    }

    [Fact]
    public void Validate_GecerliPdf_DonerOk()
    {
        var (ok, _) = FileUploadValidator.Validate(MakeFile("belge.pdf", PdfHeader));
        Assert.True(ok);
    }

    [Fact]
    public void Validate_IzinsizUzanti_DonerHata()
    {
        var (ok, _) = FileUploadValidator.Validate(MakeFile("zararli.html", PngHeader));
        Assert.False(ok);
    }

    [Fact]
    public void Validate_PngUzantiAmaHtmlIcerik_DonerHata()
    {
        // .png uzantısı ama içerik HTML -> imza uyuşmaz
        var html = System.Text.Encoding.ASCII.GetBytes("<html><body>x</body></html>");
        var (ok, error) = FileUploadValidator.Validate(MakeFile("sahte.png", html));
        Assert.False(ok);
        Assert.Contains("uyuşmuyor", error);
    }

    [Fact]
    public void SafeFileName_PathTraversalAdiniGuidEDonusturur()
    {
        var name = FileUploadValidator.SafeFileName(MakeFile("../../../etc/evil.png", PngHeader));
        Assert.EndsWith(".png", name);
        Assert.DoesNotContain("/", name);
        Assert.DoesNotContain("\\", name);
        Assert.DoesNotContain("..", name);
        Assert.DoesNotContain("evil", name);
    }
}
