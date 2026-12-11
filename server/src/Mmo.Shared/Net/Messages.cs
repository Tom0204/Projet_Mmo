using System;
using System.Collections.Generic;
using LiteNetLib.Utils;

namespace Mmo.Shared.Net
{
    // Sérialisation binaire manuelle : chaque message écrit son type puis ses champs, dans un
    // ordre fixe. Lecture avec TryGet* : un paquet tronqué ou forgé renvoie false au lieu de
    // lever une exception (on ne fait jamais confiance à ce qui arrive du réseau).

    /// <summary>Serveur → client : identifiant du joueur et cadence du serveur.</summary>
    public struct WelcomeMessage
    {
        public int PlayerId;
        public int TickRate;

        public void Write(NetDataWriter writer)
        {
            writer.Put((byte)MessageType.Welcome);
            writer.Put(PlayerId);
            writer.Put(TickRate);
        }

        /// <summary>Lit le corps du message (le type a déjà été lu).</summary>
        public static bool TryRead(NetDataReader reader, out WelcomeMessage message)
        {
            message = default;
            return reader.TryGetInt(out message.PlayerId)
                && reader.TryGetInt(out message.TickRate)
                && message.TickRate > 0;
        }
    }

    /// <summary>
    /// Client → serveur : la direction que le joueur VEUT prendre (x, z dans [-1, 1]).
    /// Le serveur décide seul de la position : un client tricheur ne peut que demander.
    /// </summary>
    public struct PlayerInputMessage
    {
        /// <summary>Numéro croissant, servira à la prédiction côté client plus tard.</summary>
        public uint Sequence;
        public float MoveX;
        public float MoveZ;

        public void Write(NetDataWriter writer)
        {
            writer.Put((byte)MessageType.PlayerInput);
            writer.Put(Sequence);
            writer.Put(MoveX);
            writer.Put(MoveZ);
        }

        public static bool TryRead(NetDataReader reader, out PlayerInputMessage message)
        {
            message = default;
            return reader.TryGetUInt(out message.Sequence)
                && reader.TryGetFloat(out message.MoveX)
                && reader.TryGetFloat(out message.MoveZ);
        }

        /// <summary>
        /// Rend l'entrée sûre : NaN/infini → 0, longueur ramenée à 1 max
        /// (sinon un client modifié enverrait (1000, 0) pour aller 1000 fois plus vite).
        /// </summary>
        public PlayerInputMessage Sanitized()
        {
            float x = IsFinite(MoveX) ? MoveX : 0f;
            float z = IsFinite(MoveZ) ? MoveZ : 0f;
            float lengthSquared = (x * x) + (z * z);
            if (lengthSquared > 1f)
            {
                float length = (float)Math.Sqrt(lengthSquared);
                x /= length;
                z /= length;
            }

            return new PlayerInputMessage { Sequence = Sequence, MoveX = x, MoveZ = z };
        }

        private static bool IsFinite(float value)
        {
            return !float.IsNaN(value) && !float.IsInfinity(value);
        }
    }

    /// <summary>État réseau d'un joueur dans un snapshot. Sol plat : pas de Y pour l'instant.</summary>
    public struct PlayerState
    {
        public int Id;
        public float X;
        public float Z;

        public PlayerState(int id, float x, float z)
        {
            Id = id;
            X = x;
            Z = z;
        }
    }

    /// <summary>Serveur → clients : photo du monde à un tick donné.</summary>
    public sealed class SnapshotMessage
    {
        /// <summary>Garde-fou à la lecture : refuse un compteur absurde (paquet forgé).</summary>
        public const int MaxPlayers = 1024;

        public uint Tick;
        public readonly List<PlayerState> Players = new List<PlayerState>();

        public void Write(NetDataWriter writer)
        {
            writer.Put((byte)MessageType.Snapshot);
            writer.Put(Tick);
            writer.Put((ushort)Players.Count);
            foreach (PlayerState player in Players)
            {
                writer.Put(player.Id);
                writer.Put(player.X);
                writer.Put(player.Z);
            }
        }

        /// <summary>Remplit <paramref name="into"/> (réutilisé pour éviter les allocations).</summary>
        public static bool TryRead(NetDataReader reader, SnapshotMessage into)
        {
            into.Players.Clear();
            if (!reader.TryGetUInt(out into.Tick) || !reader.TryGetUShort(out ushort count) || count > MaxPlayers)
            {
                return false;
            }

            for (int i = 0; i < count; i++)
            {
                if (!reader.TryGetInt(out int id) || !reader.TryGetFloat(out float x) || !reader.TryGetFloat(out float z))
                {
                    into.Players.Clear();
                    return false;
                }

                into.Players.Add(new PlayerState(id, x, z));
            }

            return true;
        }
    }
}
