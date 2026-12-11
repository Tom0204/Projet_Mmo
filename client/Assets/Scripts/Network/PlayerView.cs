using Mmo.Shared.Sync;
using UnityEngine;

namespace Mmo.Client.Network
{
    /// <summary>Capsule d'un joueur : se place à la position interpolée.</summary>
    public sealed class PlayerView : MonoBehaviour
    {
        /// <summary>Demi-hauteur de la capsule par défaut d'Unity (2 m) : ses pieds touchent le sol en Y = 0.</summary>
        private const float HalfHeight = 1f;

        public InterpolationBuffer Buffer { get; } = new InterpolationBuffer();

        public void Render(double renderTime)
        {
            if (Buffer.TrySample(renderTime, out float x, out float z))
            {
                transform.position = new Vector3(x, HalfHeight, z);
            }
        }
    }
}
