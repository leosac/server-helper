using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Leosac.ServerHelper;
using Microsoft.Extensions.Options;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace ServerHelper.Tests;

[TestClass]
public class JwtServiceTests
{
    private const string SigningKey = "a sufficiently long signing key for tests";

    [TestMethod]
    public void CreateClaims_IncludesSubjectBaseClaimsRolesAndClient()
    {
        var service = new JwtService(new JwtSettings { Key = SigningKey });

        var claims = service.CreateClaims("user-123", ["admin", "operator"], "client-456");

        Assert.IsTrue(claims.Any(claim => claim.Type == JwtRegisteredClaimNames.Sub && claim.Value == "user-123"));
        Assert.IsTrue(claims.Any(claim => claim.Type == ClaimTypes.Role && claim.Value == "admin"));
        Assert.IsTrue(claims.Any(claim => claim.Type == ClaimTypes.Role && claim.Value == "operator"));
        Assert.IsTrue(claims.Any(claim => claim.Type == JwtRegisteredClaimNames.Azp && claim.Value == "client-456"));
        Assert.IsTrue(claims.Any(claim => claim.Type == JwtRegisteredClaimNames.Jti && Guid.TryParse(claim.Value, out _)));
        Assert.IsTrue(claims.Any(claim => claim.Type == JwtRegisteredClaimNames.Iat && long.TryParse(claim.Value, out _)));
    }

    [TestMethod]
    public void CreateClaims_OmitsOptionalClaimsWhenNotProvided()
    {
        var service = new JwtService(new JwtSettings { Key = SigningKey });

        var claims = service.CreateClaims("user-123");

        Assert.IsTrue(claims.Any(claim => claim.Type == JwtRegisteredClaimNames.Sub && claim.Value == "user-123"));
        Assert.IsFalse(claims.Any(claim => claim.Type == ClaimTypes.Role));
        Assert.IsFalse(claims.Any(claim => claim.Type == JwtRegisteredClaimNames.Azp));
    }

    [TestMethod]
    public void CreateBaseClaims_ReturnsTokenIdentifierAndIssuedAt()
    {
        var service = new JwtService(new JwtSettings { Key = SigningKey });

        var claims = service.CreateBaseClaims();

        Assert.AreEqual(2, claims.Length);
        Assert.IsTrue(claims.Any(claim => claim.Type == JwtRegisteredClaimNames.Jti && Guid.TryParse(claim.Value, out _)));
        Assert.IsTrue(claims.Any(claim => claim.Type == JwtRegisteredClaimNames.Iat && long.TryParse(claim.Value, out _)));
    }

    [TestMethod]
    public void CreateToken_FromSubjectIncludesClaimsIssuerAudienceAndExpiration()
    {
        var settings = new JwtSettings
        {
            Key = SigningKey,
            Issuer = "test-issuer",
            Audience = "test-audience",
            Expiration = 10
        };
        var service = new JwtService(settings);
        var before = DateTime.UtcNow;

        var token = new JwtSecurityTokenHandler().ReadJwtToken(
            service.CreateToken("user-123", ["admin"], "client-456"));

        Assert.AreEqual("test-issuer", token.Issuer);
        Assert.IsTrue(token.Audiences.Contains("test-audience"));
        Assert.IsTrue(token.Claims.Any(claim => claim.Type == JwtRegisteredClaimNames.Sub && claim.Value == "user-123"));
        Assert.IsTrue(token.Claims.Any(claim => claim.Type == ClaimTypes.Role && claim.Value == "admin"));
        Assert.IsTrue(token.Claims.Any(claim => claim.Type == JwtRegisteredClaimNames.Azp && claim.Value == "client-456"));
        Assert.IsTrue(token.ValidTo > before);
        Assert.IsTrue(token.ValidTo <= before.AddMinutes(11));
    }

    [TestMethod]
    public void CreateToken_FromClaimsIncludesProvidedClaims()
    {
        var service = new JwtService(Options.Create(new JwtSettings { Key = SigningKey }));
        Claim[] claims = [new("custom", "value")];

        var token = new JwtSecurityTokenHandler().ReadJwtToken(service.CreateToken(claims));

        Assert.IsTrue(token.Claims.Any(claim => claim.Type == "custom" && claim.Value == "value"));
    }

    [TestMethod]
    public void GetExpirationDate_ReturnsNullForEmptyToken()
    {
        var service = new JwtService(new JwtSettings { Key = SigningKey });

        Assert.IsNull(service.GetExpirationDate(string.Empty));
    }

    [TestMethod]
    public void GetExpirationDate_ReturnsTokenExpiration()
    {
        var service = new JwtService(new JwtSettings { Key = SigningKey });
        var token = service.CreateToken("user-123");
        var expected = new JwtSecurityTokenHandler().ReadJwtToken(token).ValidTo;

        Assert.AreEqual(expected, service.GetExpirationDate(token));
    }
}
