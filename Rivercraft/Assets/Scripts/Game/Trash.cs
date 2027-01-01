using Rivercraft.Core;
using UnityEngine;

namespace Rivercraft.Game
{
    public sealed class Trash : MonoBehaviour
    {
        float phase;

        public TrashInfo Info { get; private set; }

        public static Trash Create(TrashKind kind, float x, float z, Transform parent)
        {
            var go = new GameObject(kind.ToString());
            go.transform.SetParent(parent, false);
            Transform t = go.transform;
            switch (kind)
            {
                case TrashKind.Bottle:
                    Material green = Build.Mat(new Color(0.3f, 0.75f, 0.5f));
                    Build.Shape(PrimitiveType.Capsule, t, Vector3.zero, new Vector3(0.14f, 0.18f, 0.14f), green);
                    Build.Shape(PrimitiveType.Cylinder, t, new Vector3(0, 0.2f, 0), new Vector3(0.06f, 0.05f, 0.06f), Build.Mat(Color.red));
                    break;
                case TrashKind.Can:
                    Build.Shape(PrimitiveType.Cylinder, t, Vector3.zero, new Vector3(0.14f, 0.12f, 0.14f), Build.Mat(new Color(0.85f, 0.2f, 0.2f)));
                    break;
                case TrashKind.PlasticBag:
                    Build.Shape(PrimitiveType.Sphere, t, Vector3.zero, new Vector3(0.5f, 0.2f, 0.4f), Build.Mat(new Color(0.9f, 0.9f, 0.95f)));
                    break;
                case TrashKind.Scrap:
                    Material rust = Build.Mat(new Color(0.5f, 0.25f, 0.12f));
                    Build.Shape(PrimitiveType.Cube, t, Vector3.zero, new Vector3(0.6f, 0.06f, 0.35f), rust);
                    Build.Shape(PrimitiveType.Cube, t, new Vector3(0.1f, 0.12f, 0), new Vector3(0.08f, 0.3f, 0.3f), rust);
                    break;
                default:
                    Material rubber = Build.Mat(new Color(0.08f, 0.08f, 0.08f));
                    for (int i = 0; i < 10; i++)
                    {
                        float a = i * 36f * Mathf.Deg2Rad;
                        Vector3 p = new Vector3(Mathf.Cos(a), 0, Mathf.Sin(a)) * 0.33f;
                        GameObject part = Build.Shape(PrimitiveType.Cube, t, p, new Vector3(0.18f, 0.2f, 0.24f), rubber);
                        part.transform.localRotation = Quaternion.Euler(0, -i * 36f, 0);
                    }
                    break;
            }
            var trash = go.AddComponent<Trash>();
            trash.Info = TrashInfo.Of(kind);
            trash.phase = Random.value * 10f;
            t.rotation = Quaternion.Euler(kind == TrashKind.Bottle ? 80f : Random.Range(-15f, 15f), Random.Range(0f, 360f), 0);
            t.position = new Vector3(x, RiverShape.GroundHeight(x, z) + 0.1f, z);
            return trash;
        }

        void Update()
        {
            if (!Info.Floats) return;
            Vector3 p = transform.position;
            if (RiverShape.Depth(p.x, p.z) < 0.1f) return;
            // La corriente la arrastra hasta la barrera del final del tramo.
            float step = RiverShape.Current(p.x, p.z) * 0.12f * Time.deltaTime;
            float z = Mathf.Min(RiverShape.Length - 4f, p.z + step);
            p.x += RiverShape.Center(z) - RiverShape.Center(p.z);
            p.z = z;
            p.y = 0.03f + 0.04f * Mathf.Sin(Time.time * 1.5f + phase);
            transform.position = p;
        }
    }
}
