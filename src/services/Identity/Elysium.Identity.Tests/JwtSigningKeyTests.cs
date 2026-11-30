using System.Text;
using Elysium.Identity.Infrastructure.Authentication;

namespace Elysium.Identity.Tests;

public class JwtSigningKeyTests
{
    [Fact]
    public void Resolve_AcceptsBase64Key()
    {
        var raw = Encoding.UTF8.GetBytes("TestOnlySigningKey-NotForProduction-123456789!");
        var bytes = JwtSigningKey.Resolve(Convert.ToBase64String(raw));

        Assert.Equal(raw, bytes);
    }

    [Fact]
    public void Resolve_AcceptsRawLocalSecret()
    {
        const string secret = "CHANGE_ME_TO_A_LONG_RANDOM_LOCAL_VALUE";
        var bytes = JwtSigningKey.Resolve(secret);

        Assert.Equal(Encoding.UTF8.GetBytes(secret), bytes);
    }

    [Fact]
    public void Resolve_RejectsShortSecret()
    {
        Assert.Throws<InvalidOperationException>(() => JwtSigningKey.Resolve("short"));
    }
}
