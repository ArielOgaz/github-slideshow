namespace Rivercraft.Core
{
    public enum TrashKind { Bottle, Can, PlasticBag, Scrap, Tire }

    public struct TrashInfo
    {
        public string Name;
        public int Volume;
        public bool Floats;
        /// <summary>Daño por corte al recogerla.</summary>
        public float Cut;

        public static TrashInfo Of(TrashKind kind)
        {
            switch (kind)
            {
                case TrashKind.Bottle: return new TrashInfo { Name = "Botella", Volume = 1, Floats = true };
                case TrashKind.Can: return new TrashInfo { Name = "Lata", Volume = 1, Cut = 2f };
                case TrashKind.PlasticBag: return new TrashInfo { Name = "Bolsa plástica", Volume = 2, Floats = true };
                case TrashKind.Scrap: return new TrashInfo { Name = "Chatarra", Volume = 3, Cut = 6f };
                default: return new TrashInfo { Name = "Neumático", Volume = 5 };
            }
        }
    }
}
