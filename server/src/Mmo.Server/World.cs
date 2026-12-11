using Mmo.Shared.Net;
using Mmo.Shared.Simulation;

namespace Mmo.Server;

/// <summary>
/// La simulation du monde, sans aucun réseau : facile à tester.
/// C'est ici, et seulement ici, que les positions changent (serveur autoritaire).
/// </summary>
internal sealed class World
{
    private sealed class Player
    {
        public required int Id { get; init; }
        public float X;
        public float Z;
        public PlayerInputMessage Input;
    }

    private readonly ServerConfig _config;
    private readonly SortedDictionary<int, Player> _players = new();

    public World(ServerConfig config)
    {
        _config = config;
    }

    public uint Tick { get; private set; }

    public int PlayerCount => _players.Count;

    public void AddPlayer(int id, float x = 0f, float z = 0f)
    {
        _players[id] = new Player { Id = id, X = x, Z = z };
    }

    public void RemovePlayer(int id)
    {
        _players.Remove(id);
    }

    /// <summary>Retient la dernière entrée reçue ; elle sera appliquée au prochain tick.</summary>
    public void SetInput(int id, PlayerInputMessage input)
    {
        if (_players.TryGetValue(id, out Player? player))
        {
            // Entrée assainie : un client ne peut pas aller plus vite que MoveSpeed,
            // même en envoyant 1000 paquets par seconde (seul le tick fait avancer).
            player.Input = input.Sanitized();
        }
    }

    /// <summary>Un pas de simulation à durée fixe.</summary>
    public void Step()
    {
        float dt = _config.TickInterval;
        foreach (Player player in _players.Values)
        {
            Movement.Step(ref player.X, ref player.Z, player.Input.MoveX, player.Input.MoveZ, _config.MoveSpeed, dt, _config.WorldHalfSize);
        }

        Tick++;
    }

    public void FillSnapshot(SnapshotMessage snapshot)
    {
        snapshot.Tick = Tick;
        snapshot.Players.Clear();
        foreach (Player player in _players.Values)
        {
            snapshot.Players.Add(new PlayerState(player.Id, player.X, player.Z));
        }
    }
}
