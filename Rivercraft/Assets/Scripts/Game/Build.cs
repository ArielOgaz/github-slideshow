using UnityEngine;

namespace Rivercraft.Game
{
    /// <summary>Ayudas para armar la escena con formas simples.</summary>
    static class Build
    {
        public const int BodyLayer = 8;
        public const int HandLayer = 9;

        public static Material Mat(Color color)
        {
            return new Material(Resources.Load<Shader>("RivercraftSolid")) { color = color };
        }

        public static GameObject Shape(PrimitiveType type, Transform parent, Vector3 pos, Vector3 scale, Material mat, int layer = 0)
        {
            GameObject go = GameObject.CreatePrimitive(type);
            Object.DestroyImmediate(go.GetComponent<Collider>());
            go.transform.SetParent(parent, false);
            go.transform.localPosition = pos;
            go.transform.localScale = scale;
            go.GetComponent<Renderer>().sharedMaterial = mat;
            go.layer = layer;
            return go;
        }

        public static GameObject Person(string name, Color shirt, int layer)
        {
            var root = new GameObject(name);
            Transform t = root.transform;
            Material skin = Mat(new Color(0.8f, 0.6f, 0.45f));
            Material boots = Mat(new Color(0.1f, 0.25f, 0.15f));
            Shape(PrimitiveType.Capsule, t, new Vector3(0, 1.05f, 0), new Vector3(0.5f, 0.45f, 0.35f), Mat(shirt), layer);
            Shape(PrimitiveType.Sphere, t, new Vector3(0, 1.62f, 0), Vector3.one * 0.3f, skin, layer);
            Shape(PrimitiveType.Cylinder, t, new Vector3(-0.13f, 0.35f, 0), new Vector3(0.18f, 0.35f, 0.18f), boots, layer);
            Shape(PrimitiveType.Cylinder, t, new Vector3(0.13f, 0.35f, 0), new Vector3(0.18f, 0.35f, 0.18f), boots, layer);
            return root;
        }
    }
}
