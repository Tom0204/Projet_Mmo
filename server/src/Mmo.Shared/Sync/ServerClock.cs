using System;

namespace Mmo.Shared.Sync
{
    /// <summary>
    /// Côté client : estimation de « l'heure serveur » à partir des numéros de tick reçus.
    /// Avance avec le temps local entre deux snapshots et se recale doucement à chaque réception
    /// (un recalage brutal ferait sauter les capsules à chaque paquet en retard).
    /// </summary>
    public sealed class ServerClock
    {
        /// <summary>Au-delà de cet écart (secondes), on se recale d'un coup (début, grosse coupure).</summary>
        public const double SnapThreshold = 0.5;

        private const double Smoothing = 0.1;

        public bool IsInitialized { get; private set; }

        /// <summary>Temps serveur estimé, en secondes.</summary>
        public double Now { get; private set; }

        /// <summary>À appeler à chaque frame avec le temps écoulé localement.</summary>
        public void Advance(double deltaTime)
        {
            if (IsInitialized)
            {
                Now += deltaTime;
            }
        }

        /// <summary>À appeler à chaque snapshot reçu, avec son temps serveur (tick / tickRate).</summary>
        public void OnServerTime(double serverTime)
        {
            if (!IsInitialized || Math.Abs(serverTime - Now) > SnapThreshold)
            {
                Now = serverTime;
                IsInitialized = true;
                return;
            }

            Now += (serverTime - Now) * Smoothing;
        }
    }
}
