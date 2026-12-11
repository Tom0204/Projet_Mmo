using System.Text.Json;

namespace Mmo.Server;

/// <summary>Réglages du serveur, lus depuis config/server.json (valeurs par défaut sinon).</summary>
internal sealed class ServerConfig
{
    public int Port { get; init; } = Mmo.Shared.Net.NetDefaults.DefaultPort;

    /// <summary>Nombre de pas de simulation par seconde.</summary>
    public int TickRate { get; init; } = 20;

    public int MaxPlayers { get; init; } = 16;

    /// <summary>Vitesse de marche, en mètres par seconde.</summary>
    public float MoveSpeed { get; init; } = 5f;

    /// <summary>Le monde est un carré de 2 × WorldHalfSize mètres centré sur l'origine.</summary>
    public float WorldHalfSize { get; init; } = 25f;

    public float TickInterval => 1f / TickRate;

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        ReadCommentHandling = JsonCommentHandling.Skip,
        AllowTrailingCommas = true,
    };

    public static ServerConfig Load(string path)
    {
        if (!File.Exists(path))
        {
            Console.WriteLine($"[config] {path} introuvable, valeurs par défaut utilisées.");
            return new ServerConfig();
        }

        ServerConfig config = JsonSerializer.Deserialize<ServerConfig>(File.ReadAllText(path), JsonOptions)
            ?? new ServerConfig();
        config.Validate();
        return config;
    }

    public void Validate()
    {
        if (Port is < 0 or > 65535 || TickRate is < 1 or > 128 || MaxPlayers < 1 || MoveSpeed <= 0 || WorldHalfSize <= 0)
        {
            throw new InvalidDataException("config/server.json contient une valeur invalide.");
        }
    }
}
