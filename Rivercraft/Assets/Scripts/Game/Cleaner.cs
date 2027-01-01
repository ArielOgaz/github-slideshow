using Rivercraft.Core;
using UnityEngine;

namespace Rivercraft.Game
{
    /// <summary>Órdenes de un jugador en un cuadro. Separadas del teclado para poder recibirlas por red o pantalla táctil.</summary>
    public struct CleanerInput
    {
        public Vector2 Move;
        public Vector2 Look;
        public bool Sprint;
    }

    /// <summary>Movimiento del recolector en primera persona.</summary>
    [RequireComponent(typeof(CharacterController))]
    public sealed class Cleaner : MonoBehaviour
    {
        const float Reach = 3.4f;
        /// <summary>Flota bajo el umbral de nado, para que la zona profunda cuente siempre como nado.</summary>
        const float FloatDepth = RiverShape.SwimDepth + 0.15f;
        CharacterController body;
        Transform stick;
        float pitch, fall, swing;

        public Camera Eyes { get; private set; }
        public float Yaw { get; private set; }
        public float Depth { get { return Mathf.Max(0f, -transform.position.y); } }
        /// <summary>Esfuerzo del último cuadro, de 0 a 2.</summary>
        public float Effort { get; private set; }

        public static Cleaner Create(Vector3 pos, float yaw)
        {
            GameObject go = Build.Person("Recolector", new Color(0.95f, 0.75f, 0.1f), Build.BodyLayer);
            go.transform.position = pos;
            var cc = go.AddComponent<CharacterController>();
            cc.height = 1.8f;
            cc.radius = 0.35f;
            cc.center = new Vector3(0, 0.93f, 0);
            cc.slopeLimit = 55f;
            var c = go.AddComponent<Cleaner>();
            c.body = cc;
            c.Yaw = yaw;
            var eyes = new GameObject("Ojos");
            eyes.transform.SetParent(go.transform, false);
            eyes.transform.localPosition = new Vector3(0, 1.65f, 0);
            c.Eyes = eyes.AddComponent<Camera>();
            c.Eyes.nearClipPlane = 0.05f;
            c.Eyes.cullingMask = ~(1 << Build.BodyLayer);
            eyes.AddComponent<AudioListener>();
            c.stick = new GameObject("Palo").transform;
            c.stick.SetParent(eyes.transform, false);
            c.stick.localPosition = new Vector3(0.35f, -0.35f, 0.5f);
            GameObject pole = Build.Shape(PrimitiveType.Cylinder, c.stick, new Vector3(0, 0, 0.7f), new Vector3(0.035f, 0.8f, 0.035f), Build.Mat(new Color(0.6f, 0.42f, 0.22f)), Build.HandLayer);
            pole.transform.localRotation = Quaternion.Euler(90f, 0, 0);
            Build.Shape(PrimitiveType.Cube, c.stick, new Vector3(0, -0.06f, 1.5f), new Vector3(0.05f, 0.14f, 0.04f), Build.Mat(new Color(0.6f, 0.6f, 0.65f)), Build.HandLayer);
            return c;
        }

        public void MoveTo(Vector3 pos)
        {
            body.enabled = false;
            transform.position = pos;
            body.enabled = true;
            fall = 0f;
        }

        public void Swing() { swing = 1f; }

        public void Step(CleanerInput input, float load, bool exhausted, float dt)
        {
            Yaw += input.Look.x;
            pitch = Mathf.Clamp(pitch - input.Look.y, -80f, 80f);
            transform.rotation = Quaternion.Euler(0, Yaw, 0);
            Eyes.transform.localRotation = Quaternion.Euler(pitch, 0, 0);

            swing = Mathf.MoveTowards(swing, 0f, dt * 3f);
            stick.localRotation = Quaternion.Euler(15f + 30f * Mathf.Sin(swing * Mathf.PI), -8f, 0);

            Vector2 move = Vector2.ClampMagnitude(input.Move, 1f);
            bool sprint = input.Sprint && !exhausted;
            Effort = move.magnitude * (sprint ? 2f : 1f);

            float speed = sprint ? 5.5f : 3.4f;
            speed *= 1f - 0.35f * load;
            speed *= 1f - 0.45f * Mathf.Clamp01(Depth / RiverShape.SwimDepth);
            if (exhausted) speed *= 0.5f;

            Vector3 v = transform.rotation * new Vector3(move.x, 0, move.y) * speed;
            Vector3 p = transform.position;
            if (Depth > 0.3f) v.z += RiverShape.Current(p.x, p.z) * Mathf.Clamp01(Depth / RiverShape.SwimDepth);

            if (RiverShape.Depth(p.x, p.z) > FloatDepth && p.y < -RiverShape.SwimDepth)
                fall = Mathf.Clamp((-FloatDepth - p.y) * 4f, -1f, 2f);
            else if (body.isGrounded)
                fall = -2f;
            else
                fall -= 15f * dt;
            v.y = fall;
            body.Move(v * dt);
        }

        /// <summary>Basura que se alcanza con el palo y está más cerca de la mira.</summary>
        public Trash Aim(RiverWorld world)
        {
            Trash best = null;
            float bestAngle = 14f;
            Vector3 eye = Eyes.transform.position, forward = Eyes.transform.forward;
            foreach (Trash t in world.Trash)
            {
                Vector3 to = t.transform.position - eye;
                if (to.magnitude > Reach) continue;
                float angle = Vector3.Angle(forward, to);
                if (angle < bestAngle) { bestAngle = angle; best = t; }
            }
            return best;
        }
    }
}
