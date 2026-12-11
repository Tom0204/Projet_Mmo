namespace Mmo.Shared.Net
{
    /// <summary>Constantes réseau communes au client et au serveur (nom choisi pour ne pas entrer en conflit avec LiteNetLib.NetConstants).</summary>
    public static class NetDefaults
    {
        /// <summary>Port UDP par défaut du serveur.</summary>
        public const int DefaultPort = 9050;

        /// <summary>
        /// Clé envoyée à la connexion pour filtrer les paquets qui ne viennent pas de notre jeu.
        /// Ce n'est PAS une sécurité (elle est lisible dans le client) : juste un filtre.
        /// </summary>
        public const string ConnectionKey = "projet-mmo";

        /// <summary>Taille max d'une chaîne lue depuis le réseau (anti-paquet géant).</summary>
        public const int MaxStringLength = 64;
    }
}
