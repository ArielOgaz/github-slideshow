using System;

namespace Rivercraft.Core
{
    /// <summary>Forma del tramo. El agua está en y = 0 y corre hacia +Z.</summary>
    public static class RiverShape
    {
        public const float Length = 120f;
        public const float BankHeight = 1.6f;
        public const float SwimDepth = 1.3f;

        public static float Center(float z) { return 6f * (float)Math.Sin(z * 0.05f); }

        public static float HalfWidth(float z) { return 7f + 2f * (float)Math.Sin(z * 0.09f + 1f); }

        public static float MaxDepth(float z)
        {
            float pool = Math.Max(0f, (float)Math.Sin(z * 0.08f));
            return 0.7f + 1.5f * pool * pool;
        }

        public static float GroundHeight(float x, float z)
        {
            float d = Math.Abs(x - Center(z));
            float half = HalfWidth(z);
            if (d >= half) return Math.Min(BankHeight, (d - half) * 0.5f);
            float t = d / half;
            return -MaxDepth(z) * (1f - t * t);
        }

        public static float Depth(float x, float z) { return Math.Max(0f, -GroundHeight(x, z)); }

        /// <summary>Velocidad de la corriente en m/s. Es mayor donde hay más profundidad.</summary>
        public static float Current(float x, float z)
        {
            float depth = Depth(x, z);
            return depth <= 0f ? 0f : 0.25f + 0.55f * depth;
        }
    }
}
