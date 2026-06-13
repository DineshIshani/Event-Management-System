using EventManagementAPI.Models;
using EventManagementAPI.Services;
using Microsoft.Extensions.Configuration;
using NUnit.Framework;
using System.IdentityModel.Tokens.Jwt;

namespace EventManagementAPI.Tests;

[TestFixture]
public class JwtTokenServiceTests
{
    [Test]
    public void GenerateToken_ReturnsValidJwt_WhenConfigurationIsPresent()
    {
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["JWT:Key"] = "TestSuperSecretKey123!TestSuperSecretKey123!",
                ["JWT:Issuer"] = "TestIssuer",
                ["JWT:Audience"] = "TestAudience"
            })
            .Build();

        var service = new JwtTokenService(configuration);
        var user = new User { Id = 12, Username = "testuser", Email = "test@example.com", Role = new Role { Id = 1, Name = "User" } };

        var token = service.GenerateToken(user);

        Assert.That(token, Is.Not.Null.And.Not.Empty);
        var jwt = new JwtSecurityTokenHandler().ReadJwtToken(token);
        Assert.That(jwt.Issuer, Is.EqualTo("TestIssuer"));
        Assert.That(jwt.Audiences, Does.Contain("TestAudience"));
        Assert.That(jwt.Claims, Has.Some.Matches<System.Security.Claims.Claim>(c => c.Type == System.Security.Claims.ClaimTypes.Name && c.Value == "testuser"));
    }

    [Test]
    public void GenerateToken_Throws_WhenJwtSettingsMissing()
    {
        var configuration = new ConfigurationBuilder().Build();
        var service = new JwtTokenService(configuration);

        var user = new User { Id = 1, Username = "testuser", Email = "test@example.com", Role = new Role { Id = 1, Name = "User" } };

        Assert.That(() => service.GenerateToken(user), Throws.InvalidOperationException);
    }
}
