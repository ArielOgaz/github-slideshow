using System;
using Rivercraft.Core;
using UnityEngine;

namespace Rivercraft.Game
{
    /// <summary>Voluntario que busca basura en zonas bajas y la lleva al campamento.</summary>
    public sealed class Companion : MonoBehaviour
    {
        const float Speed = 1.8f;
        RiverWorld world;
        Action<TrashInfo> delivered;
        Trash target;
        TrashInfo? carrying;

        public static Companion Create(RiverWorld world, Action<TrashInfo> delivered)
        {
            GameObject go = Build.Person("Voluntario", new Color(0.2f, 0.5f, 0.9f), 0);
            go.transform.position = world.Camp;
            var c = go.AddComponent<Companion>();
            c.world = world;
            c.delivered = delivered;
            return c;
        }

        void Update()
        {
            if (carrying.HasValue)
            {
                if (Walk(world.Camp, 2f))
                {
                    TrashInfo info = carrying.Value;
                    carrying = null;
                    delivered(info);
                }
                return;
            }
            if (target == null) target = Nearest();
            if (target != null && Walk(target.transform.position, 0.9f))
            {
                carrying = target.Info;
                world.Trash.Remove(target);
                Destroy(target.gameObject);
                target = null;
            }
        }

        Trash Nearest()
        {
            Trash best = null;
            float bestDistance = float.MaxValue;
            foreach (Trash t in world.Trash)
            {
                Vector3 p = t.transform.position;
                if (RiverShape.Depth(p.x, p.z) > 0.9f) continue;
                float d = (p - transform.position).sqrMagnitude;
                if (d < bestDistance) { bestDistance = d; best = t; }
            }
            return best;
        }

        bool Walk(Vector3 goal, float near)
        {
            Vector3 p = transform.position;
            var to = new Vector3(goal.x - p.x, 0, goal.z - p.z);
            if (to.magnitude <= near) return true;
            p += to.normalized * Speed * Time.deltaTime;
            p.y = Mathf.Max(RiverShape.GroundHeight(p.x, p.z), -RiverShape.SwimDepth);
            transform.SetPositionAndRotation(p, Quaternion.LookRotation(to));
            return false;
        }
    }
}
