namespace Mmo.Server.Tests;

public class SmokeTests
{
    [Fact]
    public void ServerAssembly_Loads()
    {
        // Vérifie juste que le projet serveur est bien référencé et chargeable.
        var assembly = typeof(Program).Assembly;
        Assert.Equal("Mmo.Server", assembly.GetName().Name);
    }
}
