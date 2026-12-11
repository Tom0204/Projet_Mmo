using Mmo.Shared.Net;

namespace Mmo.Server.Tests;

public class WorldTests
{
    private static readonly ServerConfig Config = new() { TickRate = 20, MoveSpeed = 5f, WorldHalfSize = 25f };

    private static PlayerState StateOf(World world, int id)
    {
        var snapshot = new SnapshotMessage();
        world.FillSnapshot(snapshot);
        return snapshot.Players.Single(p => p.Id == id);
    }

    [Fact]
    public void Player_MovesOnlyWhenTicked()
    {
        var world = new World(Config);
        world.AddPlayer(1);
        world.SetInput(1, new PlayerInputMessage { MoveX = 1f });

        Assert.Equal(0f, StateOf(world, 1).X);
        world.Step();
        Assert.Equal(0.25f, StateOf(world, 1).X, 5);
        Assert.Equal(1u, world.Tick);
    }

    [Fact]
    public void CheatingInput_CannotExceedMoveSpeed()
    {
        var world = new World(Config);
        world.AddPlayer(1);
        world.SetInput(1, new PlayerInputMessage { MoveX = 1000f });

        for (int i = 0; i < 20; i++)
        {
            world.Step();
        }

        Assert.Equal(5f, StateOf(world, 1).X, 3); // 1 seconde à 5 m/s, pas 5 km
    }

    [Fact]
    public void TwoPlayers_MoveIndependently_AndRemovedPlayerLeavesSnapshot()
    {
        var world = new World(Config);
        world.AddPlayer(1);
        world.AddPlayer(2, x: 2f);
        world.SetInput(1, new PlayerInputMessage { MoveZ = 1f });
        world.Step();

        Assert.True(StateOf(world, 1).Z > 0f);
        Assert.Equal(0f, StateOf(world, 2).Z);

        world.RemovePlayer(1);
        var snapshot = new SnapshotMessage();
        world.FillSnapshot(snapshot);
        Assert.Single(snapshot.Players);
    }

    [Fact]
    public void InputForUnknownPlayer_IsIgnored()
    {
        var world = new World(Config);
        world.SetInput(99, new PlayerInputMessage { MoveX = 1f });
        world.Step();
        Assert.Equal(0, world.PlayerCount);
    }
}
