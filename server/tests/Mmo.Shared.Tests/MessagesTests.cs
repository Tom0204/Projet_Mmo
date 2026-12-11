using LiteNetLib.Utils;
using Mmo.Shared.Net;

namespace Mmo.Shared.Tests;

public class MessagesTests
{
    private static NetDataReader ReaderAfterType(NetDataWriter writer, MessageType expected)
    {
        var reader = new NetDataReader(writer);
        Assert.Equal((byte)expected, reader.GetByte());
        return reader;
    }

    [Fact]
    public void Welcome_RoundTrip()
    {
        var writer = new NetDataWriter();
        new WelcomeMessage { PlayerId = 7, TickRate = 20 }.Write(writer);

        Assert.True(WelcomeMessage.TryRead(ReaderAfterType(writer, MessageType.Welcome), out WelcomeMessage read));
        Assert.Equal(7, read.PlayerId);
        Assert.Equal(20, read.TickRate);
    }

    [Fact]
    public void PlayerInput_RoundTrip()
    {
        var writer = new NetDataWriter();
        new PlayerInputMessage { Sequence = 42, MoveX = 0.5f, MoveZ = -1f }.Write(writer);

        Assert.True(PlayerInputMessage.TryRead(ReaderAfterType(writer, MessageType.PlayerInput), out PlayerInputMessage read));
        Assert.Equal(42u, read.Sequence);
        Assert.Equal(0.5f, read.MoveX);
        Assert.Equal(-1f, read.MoveZ);
    }

    [Fact]
    public void Snapshot_RoundTrip()
    {
        var snapshot = new SnapshotMessage { Tick = 100 };
        snapshot.Players.Add(new PlayerState(1, 2f, 3f));
        snapshot.Players.Add(new PlayerState(5, -4f, 6.5f));
        var writer = new NetDataWriter();
        snapshot.Write(writer);

        var read = new SnapshotMessage();
        Assert.True(SnapshotMessage.TryRead(ReaderAfterType(writer, MessageType.Snapshot), read));
        Assert.Equal(100u, read.Tick);
        Assert.Equal(snapshot.Players, read.Players);
    }

    [Fact]
    public void TruncatedPacket_IsRejected_WithoutException()
    {
        var writer = new NetDataWriter();
        new PlayerInputMessage { Sequence = 1, MoveX = 1f, MoveZ = 0f }.Write(writer);
        byte[] truncated = writer.CopyData()[..^2];

        var reader = new NetDataReader(truncated);
        reader.GetByte();
        Assert.False(PlayerInputMessage.TryRead(reader, out _));
    }

    [Fact]
    public void Snapshot_WithAbsurdPlayerCount_IsRejected()
    {
        var writer = new NetDataWriter();
        writer.Put((byte)MessageType.Snapshot);
        writer.Put(1u);
        writer.Put((ushort)60000); // annonce 60 000 joueurs sans les envoyer

        Assert.False(SnapshotMessage.TryRead(ReaderAfterType(writer, MessageType.Snapshot), new SnapshotMessage()));
    }

    [Theory]
    [InlineData(1000f, 0f, 1f, 0f)]
    [InlineData(3f, 4f, 0.6f, 0.8f)]
    [InlineData(0.3f, -0.4f, 0.3f, -0.4f)]
    [InlineData(float.NaN, 1f, 0f, 1f)]
    [InlineData(float.PositiveInfinity, float.NegativeInfinity, 0f, 0f)]
    public void Sanitized_ClampsLengthToOne_AndRemovesNaN(float x, float z, float expectedX, float expectedZ)
    {
        PlayerInputMessage clean = new PlayerInputMessage { MoveX = x, MoveZ = z }.Sanitized();

        Assert.Equal(expectedX, clean.MoveX, 4);
        Assert.Equal(expectedZ, clean.MoveZ, 4);
    }

    [Fact]
    public void Handshake_AcceptsSameVersion_RejectsOther()
    {
        var good = new NetDataWriter();
        Handshake.Write(good, ProtocolVersion.Current);
        Assert.True(Handshake.TryValidate(new NetDataReader(good), out _));

        var otherVersion = new NetDataWriter();
        Handshake.Write(otherVersion, ProtocolVersion.Current + 1);
        Assert.False(Handshake.TryValidate(new NetDataReader(otherVersion), out _));

        var garbage = new NetDataWriter();
        garbage.Put("pas-le-bon-jeu");
        garbage.Put(ProtocolVersion.Current);
        Assert.False(Handshake.TryValidate(new NetDataReader(garbage), out _));
    }
}
