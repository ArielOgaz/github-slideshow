using Rivercraft.Core;
using UnityEngine;

namespace Rivercraft.Game
{
    /// <summary>Cámara en trípode que graba el video para redes.</summary>
    public sealed class RecordingCamera : MonoBehaviour
    {
        const float Range = 25f;
        Camera lens;

        public bool Recording { get; set; }
        public bool Viewing { get { return lens.enabled; } set { lens.enabled = value; } }

        public Color SkyColor { set { lens.backgroundColor = value; } }

        public static RecordingCamera Create()
        {
            var root = new GameObject("Camara de video");
            Material dark = Build.Mat(new Color(0.12f, 0.12f, 0.14f));
            for (int i = 0; i < 3; i++)
            {
                GameObject leg = Build.Shape(PrimitiveType.Cylinder, root.transform, new Vector3(0, 0.7f, 0), new Vector3(0.04f, 0.75f, 0.04f), dark);
                leg.transform.localRotation = Quaternion.Euler(0, i * 120f, 0) * Quaternion.Euler(14f, 0, 0);
            }
            Build.Shape(PrimitiveType.Cube, root.transform, new Vector3(0, 1.5f, 0), new Vector3(0.18f, 0.15f, 0.3f), dark);
            var rec = root.AddComponent<RecordingCamera>();
            var lensObject = new GameObject("Lente");
            lensObject.transform.SetParent(root.transform, false);
            lensObject.transform.localPosition = new Vector3(0, 1.5f, 0.25f);
            lensObject.transform.localRotation = Quaternion.Euler(6f, 0, 0);
            rec.lens = lensObject.AddComponent<Camera>();
            rec.lens.nearClipPlane = 0.05f;
            rec.lens.cullingMask = ~(1 << Build.HandLayer);
            rec.lens.clearFlags = CameraClearFlags.SolidColor;
            rec.lens.enabled = false;
            return rec;
        }

        public bool Place(Vector3 pos, float yaw)
        {
            float ground = RiverShape.GroundHeight(pos.x, pos.z);
            if (ground < -0.4f) return false;
            transform.SetPositionAndRotation(new Vector3(pos.x, ground, pos.z), Quaternion.Euler(0, yaw, 0));
            return true;
        }

        public bool Captures(Vector3 point)
        {
            if (!Recording) return false;
            Vector3 v = lens.WorldToViewportPoint(point);
            return v.z > 0.5f && v.z < Range && v.x > 0f && v.x < 1f && v.y > 0f && v.y < 1f;
        }
    }
}
