using System.Collections.Generic;
using Rivercraft.Core;
using UnityEngine;

namespace Rivercraft.Game
{
    /// <summary>Terreno, agua, campamento y basura del tramo.</summary>
    public sealed class RiverWorld : MonoBehaviour
    {
        const float HalfSpan = 32f;
        static readonly Color Dirty = new Color(0.27f, 0.22f, 0.1f, 0.93f);
        static readonly Color Clear = new Color(0.2f, 0.55f, 0.62f, 0.45f);

        Material water;
        Transform pile;
        int bagsOnPile;

        public readonly List<Trash> Trash = new List<Trash>();
        public Vector3 Camp { get; private set; }
        public int TotalVolume { get; private set; }

        public void Generate()
        {
            BuildGround();
            BuildWater();
            BuildBounds();
            BuildCamp();
            BuildScenery();
            SpawnTrash(70);
            SetClean(0f);
        }

        public void SetClean(float clean)
        {
            water.color = Color.Lerp(Dirty, Clear, clean);
            RenderSettings.fogColor = Color.Lerp(new Color(0.66f, 0.63f, 0.52f), new Color(0.7f, 0.83f, 0.92f), clean);
        }

        /// <summary>Mal olor en un punto, de 0 a 1.</summary>
        public float SmellAt(Vector3 p)
        {
            float sum = 0f;
            foreach (Trash t in Trash)
            {
                float d = (t.transform.position - p).magnitude;
                if (d < 8f) sum += t.Info.Volume * (1f - d / 8f);
            }
            return Mathf.Clamp01(sum / 12f);
        }

        public void AddBagToPile()
        {
            int i = bagsOnPile++;
            var pos = new Vector3((i % 4) * 0.6f, 0.25f + (i / 12) * 0.45f, (i / 4 % 3) * 0.6f);
            Build.Shape(PrimitiveType.Sphere, pile, pos, new Vector3(0.6f, 0.55f, 0.6f), Build.Mat(new Color(0.08f, 0.08f, 0.1f)));
        }

        void BuildGround()
        {
            const float cell = 0.75f;
            int nx = Mathf.CeilToInt(HalfSpan * 2f / cell), nz = Mathf.CeilToInt(RiverShape.Length / cell);
            var verts = new Vector3[(nx + 1) * (nz + 1)];
            for (int j = 0, k = 0; j <= nz; j++)
                for (int i = 0; i <= nx; i++, k++)
                {
                    float x = -HalfSpan + i * cell, z = j * cell;
                    verts[k] = new Vector3(x, RiverShape.GroundHeight(x, z), z);
                }
            var tris = new int[nx * nz * 6];
            for (int j = 0, k = 0; j < nz; j++)
                for (int i = 0; i < nx; i++)
                {
                    int a = j * (nx + 1) + i, b = a + nx + 1;
                    tris[k++] = a; tris[k++] = b; tris[k++] = a + 1;
                    tris[k++] = a + 1; tris[k++] = b; tris[k++] = b + 1;
                }
            var mesh = new Mesh { name = "Cauce", vertices = verts, triangles = tris };
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();
            var go = new GameObject("Cauce");
            go.transform.SetParent(transform, false);
            go.AddComponent<MeshFilter>().sharedMesh = mesh;
            go.AddComponent<MeshRenderer>().sharedMaterial = new Material(Resources.Load<Shader>("RivercraftGround"));
            go.AddComponent<MeshCollider>().sharedMesh = mesh;
        }

        void BuildWater()
        {
            water = new Material(Resources.Load<Shader>("RivercraftWater"));
            GameObject go = Build.Shape(PrimitiveType.Plane, transform, new Vector3(0, 0, RiverShape.Length / 2f),
                new Vector3(HalfSpan / 5f, 1f, RiverShape.Length / 10f), water);
            go.name = "Agua";
        }

        void BuildBounds()
        {
            float mid = RiverShape.Length / 2f;
            Wall(new Vector3(-HalfSpan + 1f, 5f, mid), new Vector3(1f, 20f, RiverShape.Length));
            Wall(new Vector3(HalfSpan - 1f, 5f, mid), new Vector3(1f, 20f, RiverShape.Length));
            Wall(new Vector3(0, 5f, 1f), new Vector3(HalfSpan * 2f, 20f, 1f));
            Wall(new Vector3(0, 5f, RiverShape.Length - 2f), new Vector3(HalfSpan * 2f, 20f, 1f));
            float z = RiverShape.Length - 3f;
            GameObject log = Build.Shape(PrimitiveType.Cylinder, transform, new Vector3(RiverShape.Center(z), 0.05f, z),
                new Vector3(0.5f, 10f, 0.5f), Build.Mat(new Color(0.9f, 0.5f, 0.1f)));
            log.transform.rotation = Quaternion.Euler(0, 0, 90f);
            log.name = "Barrera";
        }

        void Wall(Vector3 center, Vector3 size)
        {
            var box = new GameObject("Limite").AddComponent<BoxCollider>();
            box.transform.SetParent(transform, false);
            box.transform.localPosition = center;
            box.size = size;
        }

        void BuildCamp()
        {
            const float z = 20f;
            float x = RiverShape.Center(z) + RiverShape.HalfWidth(z) + 6f;
            Camp = new Vector3(x, RiverShape.GroundHeight(x, z), z);
            var camp = new GameObject("Campamento").transform;
            camp.SetParent(transform, false);
            camp.position = Camp;
            Material canvas = Build.Mat(new Color(0.9f, 0.55f, 0.15f));
            GameObject left = Build.Shape(PrimitiveType.Cube, camp, new Vector3(3.3f, 0.9f, 0), new Vector3(0.08f, 2.4f, 3f), canvas);
            left.transform.localRotation = Quaternion.Euler(0, 0, -35f);
            GameObject right = Build.Shape(PrimitiveType.Cube, camp, new Vector3(4.7f, 0.9f, 0), new Vector3(0.08f, 2.4f, 3f), canvas);
            right.transform.localRotation = Quaternion.Euler(0, 0, 35f);
            Build.Shape(PrimitiveType.Cylinder, camp, new Vector3(0, 1.5f, -2.5f), new Vector3(0.1f, 1.5f, 0.1f), Build.Mat(Color.white));
            Build.Shape(PrimitiveType.Cube, camp, new Vector3(0.6f, 2.6f, -2.5f), new Vector3(1.2f, 0.7f, 0.05f), Build.Mat(new Color(0.1f, 0.6f, 0.4f)));
            pile = new GameObject("Bolsas").transform;
            pile.SetParent(camp, false);
            pile.localPosition = new Vector3(0.5f, 0, 2f);
        }

        void BuildScenery()
        {
            Material trunk = Build.Mat(new Color(0.35f, 0.24f, 0.15f));
            Material leaves = Build.Mat(new Color(0.22f, 0.42f, 0.18f));
            Material rock = Build.Mat(new Color(0.45f, 0.44f, 0.42f));
            var root = new GameObject("Entorno").transform;
            root.SetParent(transform, false);
            for (int i = 0; i < 60; i++)
            {
                float z = Random.Range(3f, RiverShape.Length - 5f);
                float side = Random.value < 0.5f ? -1f : 1f;
                float x = RiverShape.Center(z) + side * (RiverShape.HalfWidth(z) + Random.Range(5f, 14f));
                var p = new Vector3(x, RiverShape.GroundHeight(x, z), z);
                if (Mathf.Abs(x) > HalfSpan - 2f || (p - Camp).magnitude < 9f) continue;
                float s = Random.Range(0.8f, 1.5f);
                Build.Shape(PrimitiveType.Cylinder, root, p + Vector3.up * 1.2f * s, new Vector3(0.25f, 1.2f, 0.25f) * s, trunk);
                Build.Shape(PrimitiveType.Sphere, root, p + Vector3.up * 3.2f * s, new Vector3(2.4f, 2.8f, 2.4f) * s, leaves);
            }
            for (int i = 0; i < 50; i++)
            {
                float z = Random.Range(3f, RiverShape.Length - 5f);
                float x = RiverShape.Center(z) + Random.Range(-1.1f, 1.1f) * RiverShape.HalfWidth(z);
                GameObject r = Build.Shape(PrimitiveType.Sphere, root, new Vector3(x, RiverShape.GroundHeight(x, z), z),
                    new Vector3(Random.Range(0.3f, 0.9f), Random.Range(0.2f, 0.5f), Random.Range(0.3f, 0.9f)), rock);
                r.transform.rotation = Quaternion.Euler(0, Random.Range(0f, 360f), 0);
            }
        }

        void SpawnTrash(int count)
        {
            TrashKind[] mix = { TrashKind.Bottle, TrashKind.Bottle, TrashKind.Can, TrashKind.Can, TrashKind.PlasticBag, TrashKind.PlasticBag, TrashKind.Scrap, TrashKind.Tire };
            var root = new GameObject("Basura").transform;
            root.SetParent(transform, false);
            for (int i = 0; i < count; i++)
            {
                float z = Random.Range(6f, RiverShape.Length - 8f);
                float x = RiverShape.Center(z) + Random.Range(-1.05f, 1.05f) * RiverShape.HalfWidth(z);
                Trash t = Game.Trash.Create(mix[i % mix.Length], x, z, root);
                Trash.Add(t);
                TotalVolume += t.Info.Volume;
            }
        }
    }
}
