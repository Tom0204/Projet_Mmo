using System.Collections.Generic;

namespace Mmo.Shared.Sync
{
    /// <summary>
    /// Côté client : garde les dernières positions reçues d'une entité et donne une position
    /// lissée à un instant passé. Le serveur n'envoie que 20 positions/s ; sans ça les capsules
    /// avanceraient par saccades. On affiche volontairement « un peu dans le passé » (≈100 ms)
    /// pour avoir presque toujours deux positions connues entre lesquelles interpoler.
    /// </summary>
    public sealed class InterpolationBuffer
    {
        private struct Sample
        {
            public double Time;
            public float X;
            public float Z;
        }

        private readonly List<Sample> _samples = new List<Sample>();
        private readonly int _capacity;

        public InterpolationBuffer(int capacity = 32)
        {
            _capacity = capacity;
        }

        public int Count => _samples.Count;

        /// <summary>Ajoute une position datée (temps serveur, en secondes). Ignore le désordre.</summary>
        public void Add(double time, float x, float z)
        {
            if (_samples.Count > 0 && time <= _samples[_samples.Count - 1].Time)
            {
                return;
            }

            _samples.Add(new Sample { Time = time, X = x, Z = z });
            if (_samples.Count > _capacity)
            {
                _samples.RemoveAt(0);
            }
        }

        /// <summary>Position à l'instant <paramref name="renderTime"/> ; faux si aucune donnée.</summary>
        public bool TrySample(double renderTime, out float x, out float z)
        {
            x = 0f;
            z = 0f;
            if (_samples.Count == 0)
            {
                return false;
            }

            // Avant la première donnée ou après la dernière : on reste sur la plus proche
            // (pas d'extrapolation, plus simple et sans « rebonds » visuels).
            Sample first = _samples[0];
            Sample last = _samples[_samples.Count - 1];
            if (renderTime <= first.Time)
            {
                x = first.X;
                z = first.Z;
                return true;
            }

            if (renderTime >= last.Time)
            {
                x = last.X;
                z = last.Z;
                return true;
            }

            for (int i = 1; i < _samples.Count; i++)
            {
                Sample b = _samples[i];
                if (b.Time >= renderTime)
                {
                    Sample a = _samples[i - 1];
                    float t = (float)((renderTime - a.Time) / (b.Time - a.Time));
                    x = a.X + ((b.X - a.X) * t);
                    z = a.Z + ((b.Z - a.Z) * t);
                    return true;
                }
            }

            x = last.X;
            z = last.Z;
            return true;
        }
    }
}
