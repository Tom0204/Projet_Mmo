using Mmo.Shared.Sync;

namespace Mmo.Shared.Tests;

public class SyncTests
{
    [Fact]
    public void Interpolation_IsLinearBetweenSamples()
    {
        var buffer = new InterpolationBuffer();
        buffer.Add(1.0, 0f, 0f);
        buffer.Add(1.1, 10f, -10f);

        Assert.True(buffer.TrySample(1.05, out float x, out float z));
        Assert.Equal(5f, x, 3);
        Assert.Equal(-5f, z, 3);
    }

    [Fact]
    public void Interpolation_ClampsOutsideKnownRange()
    {
        var buffer = new InterpolationBuffer();
        buffer.Add(1.0, 1f, 1f);
        buffer.Add(2.0, 3f, 3f);

        buffer.TrySample(0.0, out float beforeX, out _);
        buffer.TrySample(9.0, out float afterX, out _);
        Assert.Equal(1f, beforeX);
        Assert.Equal(3f, afterX);
    }

    [Fact]
    public void Interpolation_IgnoresOutOfOrderSamples_AndEmptyReturnsFalse()
    {
        var buffer = new InterpolationBuffer();
        Assert.False(buffer.TrySample(0, out _, out _));

        buffer.Add(2.0, 2f, 0f);
        buffer.Add(1.0, 99f, 0f); // arrivé en retard : ignoré
        Assert.Equal(1, buffer.Count);
    }

    [Fact]
    public void Interpolation_KeepsAtMostCapacitySamples()
    {
        var buffer = new InterpolationBuffer(capacity: 4);
        for (int i = 0; i < 10; i++)
        {
            buffer.Add(i, i, 0f);
        }

        Assert.Equal(4, buffer.Count);
    }

    [Fact]
    public void ServerClock_SnapsFirst_ThenSmooths()
    {
        var clock = new ServerClock();
        clock.Advance(1.0); // pas encore initialisée : ne bouge pas
        Assert.False(clock.IsInitialized);

        clock.OnServerTime(10.0);
        Assert.Equal(10.0, clock.Now);

        clock.Advance(0.05);
        clock.OnServerTime(10.1); // écart 0,05 : recalage partiel
        Assert.InRange(clock.Now, 10.05, 10.1);

        clock.OnServerTime(20.0); // grosse coupure : recalage direct
        Assert.Equal(20.0, clock.Now);
    }
}
