namespace Mmo.Shared
{
    /// <summary>
    /// Version du protocole réseau. Le client et le serveur la comparent à la connexion :
    /// à incrémenter à chaque changement incompatible des messages.
    /// </summary>
    public static class ProtocolVersion
    {
        public const int Current = 1;

        public static bool IsCompatible(int remoteVersion)
        {
            return remoteVersion == Current;
        }
    }
}
