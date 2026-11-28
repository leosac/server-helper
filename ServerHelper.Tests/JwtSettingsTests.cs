using System.Text;
using Leosac.ServerHelper;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace ServerHelper.Tests;

[TestClass]
public class JwtSettingsTests
{
    [TestMethod]
    [DataRow("secret", null, true)]
    [DataRow(null, "key.txt", true)]
    [DataRow(null, null, false)]
    [DataRow("", "", false)]
    public void IsEnabled_ReflectsConfiguredKeySources(string? key, string? keyFile, bool expected)
    {
        var settings = new JwtSettings { Key = key, KeyFile = keyFile };

        Assert.AreEqual(expected, settings.IsEnabled());
    }

    [TestMethod]
    public void GetKey_ReturnsConfiguredKey()
    {
        const string key = "configured-secret";
        var settings = new JwtSettings { Key = key };

        CollectionAssert.AreEqual(Encoding.UTF8.GetBytes(key), settings.GetKey());
    }

    [TestMethod]
    public void GetKey_PrefersConfiguredKeyOverKeyFile()
    {
        var settings = new JwtSettings { Key = "configured-secret", KeyFile = "missing-key-file" };

        CollectionAssert.AreEqual(Encoding.UTF8.GetBytes("configured-secret"), settings.GetKey());
    }

    [TestMethod]
    public void GetKey_ReadsKeyFile()
    {
        const string key = "secret-from-file";
        var path = Path.GetTempFileName();
        try
        {
            File.WriteAllText(path, key);
            var settings = new JwtSettings { KeyFile = path };

            CollectionAssert.AreEqual(Encoding.UTF8.GetBytes(key), settings.GetKey());
        }
        finally
        {
            File.Delete(path);
        }
    }

    [TestMethod]
    public void GetKey_GeneratesAndReusesProcessLifetimeKey()
    {
        var settings = new JwtSettings();

        var first = settings.GetKey();
        var second = settings.GetKey();

        Assert.IsNotNull(first);
        Assert.AreEqual(32, first!.Length);
        Assert.AreSame(first, second);
    }

    [TestMethod]
    public void GetKey_ReturnsNullWhenGenerationIsDisabled()
    {
        var settings = new JwtSettings();

        Assert.IsNull(settings.GetKey(generateIfMissing: false));
    }

    [TestMethod]
    public void Expiration_DefaultsToThirtyMinutes()
    {
        Assert.AreEqual(30, new JwtSettings().Expiration);
    }
}
