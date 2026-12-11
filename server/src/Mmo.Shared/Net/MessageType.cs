namespace Mmo.Shared.Net
{
    /// <summary>
    /// Premier octet de chaque message : dit comment lire la suite.
    /// ⚠️ Ne jamais réutiliser un numéro : en ajouter un nouveau et incrémenter ProtocolVersion.
    /// </summary>
    public enum MessageType : byte
    {
        /// <summary>Serveur → client, fiable : « tu es le joueur N ».</summary>
        Welcome = 1,

        /// <summary>Client → serveur, séquencé : direction voulue (pas une position !).</summary>
        PlayerInput = 2,

        /// <summary>Serveur → clients, séquencé : position de tous les joueurs à un tick donné.</summary>
        Snapshot = 3,
    }
}
