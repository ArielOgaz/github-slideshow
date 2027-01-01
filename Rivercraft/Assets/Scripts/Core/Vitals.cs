using System;

namespace Rivercraft.Core
{
    public sealed class Vitals
    {
        public const float Max = 100f;

        public float Energy { get; private set; } = Max;
        public float Health { get; private set; } = Max;
        public bool Exhausted { get { return Energy <= 0f; } }
        public bool Down { get { return Health <= 0f; } }

        /// <param name="effort">0 quieto, 1 caminando, 2 corriendo.</param>
        /// <param name="load">Carga de la bolsa, de 0 a 1.</param>
        /// <param name="smell">Mal olor, de 0 a 1.</param>
        public void Tick(float dt, float effort, float load, float depth, float smell)
        {
            bool swimming = depth > RiverShape.SwimDepth;
            float drain = 0.1f + effort * (0.45f + 0.5f * load);
            if (depth > 0.2f) drain += effort * 0.3f;
            if (swimming) drain += 2f;
            drain *= 1f + smell;
            Energy = Clamp(Energy - drain * dt);
            if (swimming && Exhausted) Hurt(8f * dt);
        }

        public void Rest(float dt)
        {
            Energy = Clamp(Energy + 12f * dt);
            Health = Clamp(Health + 3f * dt);
        }

        public void Hurt(float amount) { Health = Clamp(Health - amount); }

        public void Sleep()
        {
            Energy = Max;
            Health = Clamp(Math.Max(Health, 40f) + 30f);
        }

        static float Clamp(float v) { return Math.Max(0f, Math.Min(Max, v)); }
    }
}
