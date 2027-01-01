using System;

namespace Rivercraft.Core
{
    public struct DayResult
    {
        public int Day;
        public int Likes;
        public int Collected;
        public float CleanBefore;
        public float CleanAfter;
        public bool Injured;
        public bool NewCompanion;
    }

    /// <summary>Reglas de la jornada: bolsa, limpieza, grabación, likes y apoyo.</summary>
    public sealed class Workday
    {
        public const int BagCapacity = 12;
        public const float StartHour = 8f;
        public const float EndHour = 18f;
        public const float HoursPerSecond = 10f / 420f;
        public const int CompanionLikes = 300;

        readonly int totalVolume;
        float cleanAtDawn;
        int collectedToday;
        int footage;

        public Workday(int totalVolume)
        {
            if (totalVolume <= 0) throw new ArgumentOutOfRangeException("totalVolume");
            this.totalVolume = totalVolume;
        }

        public int Day { get; private set; } = 1;
        public float Hour { get; private set; } = StartHour;
        public int Bag { get; private set; }
        public int Delivered { get; private set; }
        public int TotalLikes { get; private set; }
        public int Footage { get { return footage; } }
        public bool HasCompanion { get { return TotalLikes >= CompanionLikes; } }
        public bool Over { get { return Hour >= EndHour; } }
        public float BagLoad { get { return Bag / (float)BagCapacity; } }
        /// <summary>Solo cuenta la basura entregada en la orilla.</summary>
        public float Clean { get { return Delivered / (float)totalVolume; } }

        public void Tick(float dt) { Hour = Math.Min(EndHour, Hour + dt * HoursPerSecond); }

        public bool CanCollect(TrashInfo t) { return Bag + t.Volume <= BagCapacity; }

        public bool Collect(TrashInfo t, bool onCamera)
        {
            if (!CanCollect(t)) return false;
            Bag += t.Volume;
            collectedToday++;
            if (onCamera) footage += t.Volume;
            return true;
        }

        public int Deliver(bool onCamera)
        {
            int amount = Bag;
            Bag = 0;
            Delivered += amount;
            if (onCamera) footage += amount / 2;
            return amount;
        }

        public void CompanionDeliver(TrashInfo t) { Delivered += t.Volume; }

        /// <summary>Publica el video y cierra la jornada. Sin grabación no hay likes.</summary>
        public DayResult Publish(bool injured)
        {
            bool had = HasCompanion;
            float gain = Clean - cleanAtDawn;
            int likes = (int)Math.Round(footage * 8f * (1f + 3f * gain));
            if (injured) likes /= 2;
            TotalLikes += likes;
            return new DayResult
            {
                Day = Day,
                Likes = likes,
                Collected = collectedToday,
                CleanBefore = cleanAtDawn,
                CleanAfter = Clean,
                Injured = injured,
                NewCompanion = !had && HasCompanion
            };
        }

        public void NextDay()
        {
            Day++;
            Hour = StartHour;
            cleanAtDawn = Clean;
            collectedToday = 0;
            footage = 0;
        }
    }
}
