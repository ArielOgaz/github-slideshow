using System;
using Rivercraft.Core;

static class Program
{
    static int failed;

    static void Check(string name, bool ok)
    {
        Console.WriteLine((ok ? "ok   " : "FAIL ") + name);
        if (!ok) failed++;
    }

    static int Main()
    {
        float deepest = 0f, shallowest = 9f;
        bool flowOk = true;
        for (float z = 0; z <= RiverShape.Length; z += 0.5f)
        {
            float d = RiverShape.Depth(RiverShape.Center(z), z);
            deepest = Math.Max(deepest, d);
            shallowest = Math.Min(shallowest, d);
            flowOk &= RiverShape.Current(RiverShape.Center(z), z) > 0f;
        }
        Check("hay pozas donde se nada", deepest > RiverShape.SwimDepth);
        Check("hay vados para caminar", shallowest < 1f);
        Check("el centro siempre tiene corriente", flowOk);
        Check("la orilla está seca", RiverShape.Depth(RiverShape.Center(20) + 20, 20) == 0f);

        var walk = new Vitals(); walk.Tick(10, 1, 0, 0, 0);
        var loaded = new Vitals(); loaded.Tick(10, 1, 1, 0, 0);
        var smelly = new Vitals(); smelly.Tick(10, 1, 0, 0, 1);
        Check("la carga cansa más", loaded.Energy < walk.Energy);
        Check("el mal olor cansa más", smelly.Energy < walk.Energy);
        var swim = new Vitals();
        for (int i = 0; i < 200; i++) swim.Tick(1, 1, 0, 2, 0);
        Check("nadar sin energía hiere", swim.Down);
        swim.Sleep();
        Check("dormir recupera", swim.Energy == 100f && swim.Health == 70f);

        TrashInfo tire = TrashInfo.Of(TrashKind.Tire), can = TrashInfo.Of(TrashKind.Can);
        var day = new Workday(40);
        Check("caben dos neumáticos", day.Collect(tire, true) && day.Collect(tire, true));
        Check("el tercero no cabe", !day.Collect(tire, true) && day.Bag == 10);
        Check("la bolsa llena no limpia hasta entregarla", day.Clean == 0f);
        day.Deliver(false);
        Check("entregar limpia el río", day.Clean == 0.25f && day.Bag == 0);
        DayResult r = day.Publish(false);
        Check("los likes salen de lo grabado", r.Likes == 140 && day.TotalLikes == 140);
        day.NextDay();
        day.Collect(can, false);
        Check("sin grabar no hay likes", day.Publish(false).Likes == 0);

        var hurt = new Workday(40); hurt.Collect(tire, true); hurt.Collect(tire, true); hurt.Deliver(false);
        Check("herirse reduce los likes a la mitad", hurt.Publish(true).Likes == 70);

        var fame = new Workday(40);
        for (int i = 0; i < 3; i++) { fame.Collect(tire, true); fame.Collect(tire, true); fame.Deliver(true); }
        Check("los likes traen un voluntario", fame.Publish(false).NewCompanion && fame.HasCompanion);

        var clock = new Workday(1);
        for (int i = 0; i < 421; i++) clock.Tick(1);
        Check("la jornada termina", clock.Over);
        return failed;
    }
}
