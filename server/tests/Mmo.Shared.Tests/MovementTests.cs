using Mmo.Shared.Simulation;

namespace Mmo.Shared.Tests;

public class MovementTests
{
    [Fact]
    public void Step_MovesBySpeedTimesDelta()
    {
        float x = 0f, z = 0f;
        Movement.Step(ref x, ref z, 1f, 0f, speed: 5f, deltaTime: 0.05f, worldHalfSize: 25f);

        Assert.Equal(0.25f, x, 5);
        Assert.Equal(0f, z);
    }

    [Fact]
    public void Step_OneSecondAt20Hz_TravelsSpeedMeters()
    {
        float x = 0f, z = 0f;
        for (int i = 0; i < 20; i++)
        {
            Movement.Step(ref x, ref z, 0f, 1f, 5f, 1f / 20f, 25f);
        }

        Assert.Equal(5f, z, 3);
    }

    [Fact]
    public void Step_StaysInsideWorld()
    {
        float x = 24.9f, z = -24.9f;
        Movement.Step(ref x, ref z, 1f, -1f, 5f, 1f, 25f);

        Assert.Equal(25f, x);
        Assert.Equal(-25f, z);
    }
}
