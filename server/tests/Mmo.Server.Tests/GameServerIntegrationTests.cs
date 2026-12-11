using System.Diagnostics;
using LiteNetLib;
using LiteNetLib.Utils;
using Mmo.Shared;
using Mmo.Shared.Net;

namespace Mmo.Server.Tests;

/// <summary>
/// Vrai serveur + deux vrais clients LiteNetLib en UDP sur la machine :
/// le même scénario que deux clients Unity, sans Unity.
/// </summary>
public class GameServerIntegrationTests
{
    private sealed class TestClient : IDisposable
    {
        private readonly EventBasedNetListener _listener = new();
        public readonly NetManager Net;
        public int? PlayerId;
        public readonly SnapshotMessage LastSnapshot = new();
        public bool Rejected;

        public TestClient(int port, int protocolVersion = ProtocolVersion.Current)
        {
            Net = new NetManager(_listener);
            _listener.NetworkReceiveEvent += (peer, reader, channel, method) =>
            {
                switch ((MessageType)reader.GetByte())
                {
                    case MessageType.Welcome when WelcomeMessage.TryRead(reader, out WelcomeMessage welcome):
                        PlayerId = welcome.PlayerId;
                        break;
                    case MessageType.Snapshot:
                        SnapshotMessage.TryRead(reader, LastSnapshot);
                        break;
                }

                reader.Recycle();
            };
            _listener.PeerDisconnectedEvent += (_, info) => Rejected = info.Reason == DisconnectReason.ConnectionRejected;
            Net.Start();
            var handshake = new NetDataWriter();
            Handshake.Write(handshake, protocolVersion);
            Net.Connect("127.0.0.1", port, handshake);
        }

        public void SendInput(float x, float z)
        {
            var writer = new NetDataWriter();
            new PlayerInputMessage { Sequence = 1, MoveX = x, MoveZ = z }.Write(writer);
            Net.FirstPeer?.Send(writer, DeliveryMethod.Sequenced);
        }

        public PlayerState? Me => PlayerId is int id ? LastSnapshot.Players.Find(p => p.Id == id) : null;

        public void Dispose() => Net.Stop();
    }

    private static void RunUntil(GameServer server, TestClient[] clients, Func<bool> condition, double timeoutSeconds = 5)
    {
        var watch = Stopwatch.StartNew();
        double nextTick = 0;
        while (!condition())
        {
            Assert.True(watch.Elapsed.TotalSeconds < timeoutSeconds, "Délai dépassé");
            server.PollNetwork();
            foreach (TestClient client in clients)
            {
                client.Net.PollEvents();
            }

            if (watch.Elapsed.TotalSeconds >= nextTick)
            {
                server.Tick();
                nextTick += 0.05;
            }

            Thread.Sleep(1);
        }
    }

    [Fact]
    public void TwoClients_SeeEachOther_AndMovementIsShared()
    {
        using var server = new GameServer(new ServerConfig { Port = 0 });
        server.Start();
        using var alice = new TestClient(server.Port);
        using var bob = new TestClient(server.Port);
        var clients = new[] { alice, bob };

        // 1. Les deux reçoivent un id et un snapshot qui contient les deux joueurs.
        RunUntil(server, clients, () => alice.LastSnapshot.Players.Count == 2 && bob.LastSnapshot.Players.Count == 2 && alice.PlayerId != null && bob.PlayerId != null);
        Assert.NotEqual(alice.PlayerId, bob.PlayerId);

        // 2. Alice avance en Z : Bob doit voir la capsule d'Alice bouger.
        int aliceId = alice.PlayerId!.Value;
        alice.SendInput(0f, 1f);
        RunUntil(server, clients, () => bob.LastSnapshot.Players.Find(p => p.Id == aliceId).Z > 1f);

        // 3. Bob, lui, n'a pas bougé.
        Assert.Equal(0f, bob.Me!.Value.Z);
    }

    [Fact]
    public void ClientWithWrongProtocolVersion_IsRejected()
    {
        using var server = new GameServer(new ServerConfig { Port = 0 });
        server.Start();
        using var oldClient = new TestClient(server.Port, ProtocolVersion.Current + 1);

        RunUntil(server, new[] { oldClient }, () => oldClient.Rejected);
        Assert.Equal(0, server.World.PlayerCount);
    }
}
