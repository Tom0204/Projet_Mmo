using Mmo.Shared;

namespace Mmo.Shared.Tests;

public class ProtocolVersionTests
{
    [Fact]
    public void SameVersion_IsCompatible()
    {
        Assert.True(ProtocolVersion.IsCompatible(ProtocolVersion.Current));
    }

    [Fact]
    public void DifferentVersion_IsNotCompatible()
    {
        Assert.False(ProtocolVersion.IsCompatible(ProtocolVersion.Current + 1));
    }
}
