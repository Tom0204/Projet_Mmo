using LiteNetLib.Utils;

namespace Mmo.Shared.Net
{
    /// <summary>
    /// Données jointes à la demande de connexion : clé du jeu + version du protocole.
    /// Le serveur refuse un client d'une autre version au lieu de mal lire ses paquets.
    /// </summary>
    public static class Handshake
    {
        public static void Write(NetDataWriter writer, int protocolVersion)
        {
            writer.Put(NetDefaults.ConnectionKey);
            writer.Put(protocolVersion);
        }

        /// <summary>Vrai si la demande vient de notre jeu avec une version compatible.</summary>
        public static bool TryValidate(NetDataReader reader, out int remoteVersion)
        {
            remoteVersion = 0;
            if (!reader.TryGetString(out string? key) || key != NetDefaults.ConnectionKey)
            {
                return false;
            }

            if (!reader.TryGetInt(out remoteVersion))
            {
                return false;
            }

            return ProtocolVersion.IsCompatible(remoteVersion);
        }
    }
}
