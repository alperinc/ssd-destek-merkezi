using Orion_GKK_Api_Service.Helpers;
using Xunit;

namespace Orion_GKK_Api_Service.Tests;

public class PasswordHasherTests
{
    [Fact]
    public void Hash_DogruParolayi_DogrularDonerTrue()
    {
        var hash = PasswordHasher.Hash("Gizli!2026");
        Assert.True(PasswordHasher.Verify("Gizli!2026", hash));
    }

    [Fact]
    public void Verify_YanlisParola_DonerFalse()
    {
        var hash = PasswordHasher.Hash("Gizli!2026");
        Assert.False(PasswordHasher.Verify("yanlis", hash));
    }

    [Fact]
    public void Hash_AyniParola_FarkliCikti_AmaIkisiDeDogrulanir()
    {
        // Rastgele salt nedeniyle iki hash farklı olmalı, ama ikisi de doğrulanmalı.
        var h1 = PasswordHasher.Hash("ayni");
        var h2 = PasswordHasher.Hash("ayni");
        Assert.NotEqual(h1, h2);
        Assert.True(PasswordHasher.Verify("ayni", h1));
        Assert.True(PasswordHasher.Verify("ayni", h2));
    }

    [Fact]
    public void Hash_V1FormatindaUretir()
    {
        var hash = PasswordHasher.Hash("parola");
        Assert.StartsWith("v1|100000|", hash);
        Assert.Equal(4, hash.Split('|').Length);
    }

    [Fact]
    public void Verify_FarkliIterasyonSayisi_YineDogrulanir()
    {
        var hash = PasswordHasher.Hash("parola", iterations: 50_000);
        Assert.StartsWith("v1|50000|", hash);
        Assert.True(PasswordHasher.Verify("parola", hash));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Verify_BosVeyaNull_DonerFalse(string? stored)
    {
        Assert.False(PasswordHasher.Verify("parola", stored));
    }

    [Theory]
    [InlineData("abc")]                                   // ayraç yok
    [InlineData("v2|100000|c2FsdA==|a2V5")]               // yanlış sürüm
    [InlineData("v1|100000|c2FsdA==")]                    // eksik parça
    [InlineData("v1|sayidegil|c2FsdA==|a2V5")]            // iterasyon sayı değil
    [InlineData("v1|0|c2FsdA==|a2V5")]                    // iterasyon 0
    [InlineData("v1|100000|!!gecersizbase64!!|a2V5")]     // bozuk base64
    public void Verify_BozukFormat_DonerFalse(string stored)
    {
        Assert.False(PasswordHasher.Verify("parola", stored));
    }
}
