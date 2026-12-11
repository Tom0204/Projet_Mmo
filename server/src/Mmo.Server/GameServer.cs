using LiteNetLib;
using LiteNetLib.Utils;
using Mmo.Shared;
using Mmo.Shared.Net;

namespace Mmo.Server;

/// <summary>
/// Branche LiteNetLib sur le monde : accepte les clients, lit leurs entrées,
/// et diffuse un snapshot à chaque tick.
/// </summary>
internal sealed class GameServer : IDisposable
{
    private readonly ServerConfig _config;
    private readonly World _world;
    private readonly EventBasedNetListener _listener = new();
    private readonly NetManager _net;
    private readonly NetDataWriter _writer = new();
    private readonly SnapshotMessage _snapshot = new();

    public GameServer(ServerConfig config)
    {
        _config = config;
        _world = new World(config);
        _net = new NetManager(_listener);

        _listener.ConnectionRequestEvent += OnConnectionRequest;
        _listener.PeerConnectedEvent += OnPeerConnected;
        _listener.PeerDisconnectedEvent += OnPeerDisconnected;
        _listener.NetworkReceiveEvent += OnNetworkReceive;
    }

    public World World => _world;

    /// <summary>Port réellement ouvert (utile si la config demande 0 = port libre au hasard).</summary>
    public int Port => _net.LocalPort;

    public void Start()
    {
        if (!_net.Start(_config.Port))
        {
            throw new InvalidOperationException($"Impossible d'ouvrir le port UDP {_config.Port} (déjà utilisé ?).");
        }
    }

    /// <summary>Traite les paquets reçus. À appeler souvent (chaque tour de boucle).</summary>
    public void PollNetwork()
    {
        _net.PollEvents();
    }

    /// <summary>Un tick : simule puis envoie l'état à tout le monde.</summary>
    public void Tick()
    {
        _world.Step();
        _world.FillSnapshot(_snapshot);
        _writer.Reset();
        _snapshot.Write(_writer);
        // Sequenced : non fiable, et un vieux snapshot arrivé après un plus récent est jeté.
        // Inutile de renvoyer une position perdue : la suivante arrive 50 ms plus tard.
        _net.SendToAll(_writer, DeliveryMethod.Sequenced);
    }

    private void OnConnectionRequest(ConnectionRequest request)
    {
        if (_net.ConnectedPeersCount >= _config.MaxPlayers)
        {
            request.Reject();
            return;
        }

        if (!Handshake.TryValidate(request.Data, out int remoteVersion))
        {
            Console.WriteLine($"[réseau] connexion refusée : clé ou version invalide (client v{remoteVersion}, serveur v{ProtocolVersion.Current}).");
            request.Reject();
            return;
        }

        request.Accept();
    }

    private void OnPeerConnected(NetPeer peer)
    {
        // Petit décalage pour que les capsules n'apparaissent pas l'une dans l'autre.
        float spawnX = (peer.Id % 8) * 2f;
        _world.AddPlayer(peer.Id, spawnX, 0f);

        var welcome = new WelcomeMessage { PlayerId = peer.Id, TickRate = _config.TickRate };
        _writer.Reset();
        welcome.Write(_writer);
        peer.Send(_writer, DeliveryMethod.ReliableOrdered);

        Console.WriteLine($"[réseau] joueur {peer.Id} connecté ({_world.PlayerCount} en ligne).");
    }

    private void OnPeerDisconnected(NetPeer peer, DisconnectInfo info)
    {
        _world.RemovePlayer(peer.Id);
        Console.WriteLine($"[réseau] joueur {peer.Id} déconnecté : {info.Reason} ({_world.PlayerCount} en ligne).");
    }

    private void OnNetworkReceive(NetPeer peer, NetPacketReader reader, byte channel, DeliveryMethod deliveryMethod)
    {
        try
        {
            if (!reader.TryGetByte(out byte type))
            {
                return;
            }

            switch ((MessageType)type)
            {
                case MessageType.PlayerInput:
                    if (PlayerInputMessage.TryRead(reader, out PlayerInputMessage input))
                    {
                        _world.SetInput(peer.Id, input);
                    }

                    break;

                default:
                    // Message inconnu ou réservé au serveur : ignoré.
                    break;
            }
        }
        finally
        {
            reader.Recycle();
        }
    }

    public void Dispose()
    {
        _net.Stop();
    }
}
