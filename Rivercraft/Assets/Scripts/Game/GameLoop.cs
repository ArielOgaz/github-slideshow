using Rivercraft.Core;
using UnityEngine;

namespace Rivercraft.Game
{
    /// <summary>Arma el prototipo al dar Play en cualquier escena y dirige la jornada.</summary>
    public sealed class GameLoop : MonoBehaviour
    {
        const float CampRadius = 4.5f;

        RiverWorld world;
        Cleaner player;
        RecordingCamera video;
        Companion companion;
        Workday day;
        Vitals vitals;
        Trash aimed;
        DayResult? result;
        bool started, resting, won;
        float smell, messageUntil;
        string message = "";
        GUIStyle label, title, center;

        bool AtCamp { get { return (player.transform.position - world.Camp).magnitude < CampRadius; } }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Boot()
        {
            foreach (Camera c in Camera.allCameras) c.gameObject.SetActive(false);
            foreach (Light l in Object.FindObjectsOfType<Light>()) l.gameObject.SetActive(false);
            new GameObject("Rivercraft").AddComponent<GameLoop>();
        }

        void Awake()
        {
            var sun = new GameObject("Sol").AddComponent<Light>();
            sun.type = LightType.Directional;
            sun.intensity = 1.1f;
            sun.color = new Color(1f, 0.95f, 0.85f);
            sun.shadows = LightShadows.Soft;
            sun.transform.rotation = Quaternion.Euler(48f, -35f, 0);
            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(0.45f, 0.48f, 0.5f);
            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.Linear;
            RenderSettings.fogStartDistance = 30f;
            RenderSettings.fogEndDistance = 110f;

            world = new GameObject("Rio Mapocho").AddComponent<RiverWorld>();
            world.Generate();
            day = new Workday(world.TotalVolume);
            vitals = new Vitals();
            player = Cleaner.Create(world.Camp + Vector3.up * 0.2f, -90f);
            video = RecordingCamera.Create();
            video.Place(world.Camp + new Vector3(-2.5f, 0, -1f), -75f);
            player.Eyes.clearFlags = CameraClearFlags.SolidColor;
            PaintSky();
        }

        void Update()
        {
            if (!started)
            {
                if (Input.GetKeyDown(KeyCode.Return) || Input.GetMouseButtonDown(0)) { started = true; LockCursor(true); }
                return;
            }
            if (result.HasValue)
            {
                if (Input.GetKeyDown(KeyCode.Return)) StartNextDay();
                return;
            }
            if (Input.GetKeyDown(KeyCode.Escape)) LockCursor(false);
            else if (Input.GetMouseButtonDown(0) && Cursor.lockState != CursorLockMode.Locked) { LockCursor(true); return; }

            float dt = Time.deltaTime;
            resting = AtCamp && Input.GetKey(KeyCode.T);
            player.Step(resting ? new CleanerInput() : ReadInput(), day.BagLoad, vitals.Exhausted, dt);
            smell = world.SmellAt(player.transform.position);
            if (resting) vitals.Rest(dt);
            else vitals.Tick(dt, player.Effort, day.BagLoad, player.Depth, smell);
            day.Tick(resting ? dt * 3f : dt);

            aimed = player.Aim(world);
            if (Input.GetKeyDown(KeyCode.E) || Input.GetMouseButtonDown(0)) Grab();
            if (Input.GetKeyDown(KeyCode.F)) Deliver();
            if (Input.GetKeyDown(KeyCode.C)) ToggleView();
            if (Input.GetKeyDown(KeyCode.R))
            {
                video.Recording = !video.Recording;
                Say(video.Recording ? "Grabando. Trabaja frente a la cámara." : "Grabación detenida.");
            }
            if (Input.GetKeyDown(KeyCode.G))
                Say(video.Place(player.transform.position, player.Yaw) ? "Cámara instalada hacia donde miras." : "Muy profundo para el trípode.");

            if (vitals.Down) EndDay(true);
            else if (day.Over || (AtCamp && Input.GetKeyDown(KeyCode.P))) EndDay(false);
        }

        static CleanerInput ReadInput()
        {
            var input = new CleanerInput
            {
                Move = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical")),
                Sprint = Input.GetKey(KeyCode.LeftShift)
            };
            if (Cursor.lockState == CursorLockMode.Locked)
                input.Look = new Vector2(Input.GetAxis("Mouse X"), Input.GetAxis("Mouse Y")) * 2f;
            return input;
        }

        void Grab()
        {
            player.Swing();
            if (aimed == null) return;
            TrashInfo info = aimed.Info;
            bool onCamera = video.Captures(player.transform.position + Vector3.up);
            if (!day.Collect(info, onCamera)) { Say("No cabe en la bolsa. Llévala al campamento."); return; }
            vitals.Hurt(info.Cut);
            Say(info.Name + (info.Cut > 0f ? " recogida, con un corte." : " recogida.") + (onCamera ? " ¡Quedó en video!" : ""));
            world.Trash.Remove(aimed);
            Destroy(aimed.gameObject);
            aimed = null;
        }

        void Deliver()
        {
            if (!AtCamp) { Say("Las bolsas se dejan en el campamento."); return; }
            if (day.Bag == 0) { Say("La bolsa está vacía."); return; }
            day.Deliver(video.Captures(player.transform.position + Vector3.up));
            world.AddBagToPile();
            Say("Bolsa entregada. El agua se aclara.");
            Refresh();
        }

        void CompanionDelivered(TrashInfo info)
        {
            day.CompanionDeliver(info);
            Refresh();
        }

        void Refresh()
        {
            world.SetClean(day.Clean);
            PaintSky();
            if (!won && day.Clean >= 0.999f) { won = true; Say("¡Tramo limpio! Publica el video en el campamento.", 8f); }
        }

        void PaintSky()
        {
            player.Eyes.backgroundColor = RenderSettings.fogColor;
            video.SkyColor = RenderSettings.fogColor;
        }

        void ToggleView()
        {
            video.Viewing = !video.Viewing;
            player.Eyes.enabled = !video.Viewing;
        }

        void EndDay(bool injured)
        {
            if (video.Viewing) ToggleView();
            video.Recording = false;
            result = day.Publish(injured);
            if (companion != null) companion.enabled = false;
            LockCursor(false);
        }

        void StartNextDay()
        {
            result = null;
            day.NextDay();
            vitals.Sleep();
            player.MoveTo(world.Camp + Vector3.up * 0.2f);
            if (day.HasCompanion && companion == null) companion = Companion.Create(world, CompanionDelivered);
            if (companion != null) companion.enabled = true;
            LockCursor(true);
        }

        static void LockCursor(bool locked)
        {
            Cursor.lockState = locked ? CursorLockMode.Locked : CursorLockMode.None;
            Cursor.visible = !locked;
        }

        void Say(string text, float seconds = 3f)
        {
            message = text;
            messageUntil = Time.time + seconds;
        }

        void OnGUI()
        {
            if (label == null)
            {
                label = new GUIStyle(GUI.skin.label) { fontSize = 16 };
                title = new GUIStyle(label) { fontSize = 34, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter };
                center = new GUIStyle(label) { fontSize = 18, alignment = TextAnchor.UpperCenter, wordWrap = true };
            }
            float s = Screen.height / 720f;
            GUI.matrix = Matrix4x4.Scale(new Vector3(s, s, 1f));
            float w = Screen.width / s;

            if (!started)
            {
                Panel(w, "RIVERCRAFT", "Limpia este tramo del Mapocho y graba tu trabajo.\n\n" + Controls + "\n\nHaz clic o presiona Enter para empezar");
                return;
            }
            if (result.HasValue) { DrawResult(w, result.Value); return; }

            Bar(20, 20, "Energía", vitals.Energy / 100f, new Color(0.95f, 0.75f, 0.2f));
            Bar(20, 48, "Salud", vitals.Health / 100f, new Color(0.85f, 0.3f, 0.3f));
            Bar(20, 76, "Mal olor", smell, new Color(0.55f, 0.65f, 0.2f));
            Bar(20, 104, "Bolsa", day.BagLoad, new Color(0.5f, 0.5f, 0.6f));
            Bar(w - 320, 20, "Río limpio", day.Clean, new Color(0.25f, 0.7f, 0.8f));
            GUI.Label(new Rect(w - 320, 48, 300, 26), string.Format("Día {0}   {1:00}:{2:00}   {3} likes", day.Day, (int)day.Hour, (int)(day.Hour % 1f * 60f), day.TotalLikes), label);
            GUI.Label(new Rect(w - 320, 74, 300, 26), video.Recording ? "● REC   material: " + day.Footage : "Cámara detenida (R)", label);
            if (player.Depth > RiverShape.SwimDepth - 0.1f)
                GUI.Label(new Rect(0, 130, w, 30), "¡Zona profunda! Nadas y gastas mucha energía.", center);

            if (!video.Viewing) GUI.Label(new Rect(w / 2f - 10, 346, 20, 28), "+", center);
            if (aimed != null) GUI.Label(new Rect(0, 385, w, 30), "E: recoger " + aimed.Info.Name.ToLowerInvariant(), center);
            else if (AtCamp) GUI.Label(new Rect(0, 385, w, 30), "F: dejar bolsa    T: descansar    P: publicar y terminar el día", center);
            if (Time.time < messageUntil) GUI.Label(new Rect(0, 600, w, 30), message, center);
            GUI.Label(new Rect(20, 684, w - 40, 26), "WASD mover · Shift correr · E recoger · R grabar · G poner cámara · C ver cámara · Esc soltar mouse", label);
        }

        const string Controls =
            "WASD y mouse: moverte y mirar     Shift: correr\n" +
            "E o clic: recoger basura con el palo\n" +
            "R: grabar     G: instalar la cámara     C: ver desde la cámara\n" +
            "En el campamento: F deja la bolsa, T descansa, P publica el video";

        void DrawResult(float w, DayResult r)
        {
            string body = (r.Injured ? "Terminaste herido y el video perdió fuerza.\n\n" : "") +
                string.Format("Objetos recogidos: {0}\nRío limpio: {1:0}% → {2:0}%\nLikes del video: {3}\nLikes totales: {4}",
                    r.Collected, r.CleanBefore * 100f, r.CleanAfter * 100f, r.Likes, day.TotalLikes);
            if (r.Likes == 0) body += "\n\nSin grabación no hay likes. Presiona R y trabaja frente a la cámara.";
            if (r.NewCompanion) body += "\n\n¡Una persona vio tu video y mañana viene a ayudarte!";
            if (won) body += "\n\n¡Este tramo quedó limpio!";
            Panel(w, "Día " + r.Day + " publicado", body + "\n\nEnter: siguiente día");
        }

        void Panel(float w, string head, string body)
        {
            var r = new Rect(w / 2f - 330, 140, 660, 420);
            Fill(r, new Color(0.04f, 0.1f, 0.12f, 0.88f));
            GUI.Label(new Rect(r.x, r.y + 20, r.width, 50), head, title);
            GUI.Label(new Rect(r.x + 30, r.y + 95, r.width - 60, r.height - 105), body, center);
        }

        void Bar(float x, float y, string name, float value, Color color)
        {
            Fill(new Rect(x, y, 300, 24), new Color(0, 0, 0, 0.5f));
            Fill(new Rect(x + 2, y + 2, 296 * Mathf.Clamp01(value), 20), color);
            GUI.Label(new Rect(x + 8, y, 290, 24), name, label);
        }

        static void Fill(Rect r, Color color)
        {
            Color old = GUI.color;
            GUI.color = color;
            GUI.DrawTexture(r, Texture2D.whiteTexture);
            GUI.color = old;
        }
    }
}
