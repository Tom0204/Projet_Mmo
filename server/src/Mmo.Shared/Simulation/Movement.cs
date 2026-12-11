using System;

namespace Mmo.Shared.Simulation
{
    /// <summary>
    /// Règle de déplacement, partagée pour que le client puisse un jour prédire exactement
    /// ce que fera le serveur (prédiction côté client). Pour l'instant seul le serveur l'utilise.
    /// </summary>
    public static class Movement
    {
        /// <summary>
        /// Avance d'un pas de simulation. L'entrée doit déjà être assainie (longueur ≤ 1).
        /// Le monde est un carré plat de côté 2 × <paramref name="worldHalfSize"/> centré sur 0.
        /// </summary>
        public static void Step(ref float x, ref float z, float moveX, float moveZ, float speed, float deltaTime, float worldHalfSize)
        {
            x = Clamp(x + (moveX * speed * deltaTime), -worldHalfSize, worldHalfSize);
            z = Clamp(z + (moveZ * speed * deltaTime), -worldHalfSize, worldHalfSize);
        }

        private static float Clamp(float value, float min, float max)
        {
            return Math.Max(min, Math.Min(max, value));
        }
    }
}
