using UnityEngine;

namespace AeroVis
{
    // Art presentation only: no vehicle dynamics, guidance or real-world telemetry.
    public sealed class AeroVisGallery : MonoBehaviour
    {
        public Transform[] exhibits;
        public Transform cameraRig;
        public Transform civilianVignette;
        public Transform civilianCapsule;
        public Transform glow;
        public Light glowLight;
        private readonly string[] names = { "WRAITH / angular sculpture", "OBSIDIAN / faceted sculpture", "VIPER / abstract monolith", "SPECTER / ceramic sculpture" };
        private int selected;
        private int view;
        private bool playing = true;
        private bool cutscene;
        private float clock;
        private float orbit = 35f;
        private GUIStyle title, label, button, panel, small;
        private Texture2D bg, active, normal, hover;
        private bool stylesReady;

        void Start() { Select(0); }

        void Select(int i)
        {
            selected = i; cutscene = false; clock = 0;
            for (int j = 0; j < exhibits.Length; j++)
                exhibits[j].gameObject.SetActive(j == i);
            civilianVignette.gameObject.SetActive(false);
        }

        void BeginVignette()
        {
            cutscene = true; clock = 0; playing = true;
            foreach (Transform item in exhibits) item.gameObject.SetActive(false);
            civilianVignette.gameObject.SetActive(true);
        }

        void LateUpdate()
        {
            if (playing)
            {
                if (cutscene) clock = Mathf.Min(1f, clock + Time.deltaTime / 12f);
                else { clock = Mathf.Repeat(clock + Time.deltaTime / 20f, 1f); orbit += Time.deltaTime * 12f; }
            }
            if (cutscene)
            {
                // Arbitrary theatrical movement of an unrelated civilian space capsule.
                float reveal = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(.25f, .9f, clock));
                civilianCapsule.localPosition = new Vector3(0, 1.1f + 4f * reveal, 0);
                float pulse = Mathf.Sin(Mathf.PI * Mathf.Clamp01(clock));
                glow.localScale = Vector3.one * (.25f + pulse * .8f);
                glowLight.intensity = 1800f * pulse;
                Vector3 focus = new Vector3(0, 1.7f + reveal * 2f, 0);
                cameraRig.position = focus + new Vector3(7f, 2f, -10f);
                cameraRig.LookAt(focus);
            }
            else
            {
                float angle = view == 1 ? 180f : view == 2 ? 90f : orbit;
                float rad = angle * Mathf.Deg2Rad;
                Vector3 focus = new Vector3(0, .8f, 0);
                cameraRig.position = focus + new Vector3(Mathf.Sin(rad) * 6.5f, 2.1f, Mathf.Cos(rad) * 6.5f);
                cameraRig.LookAt(focus);
            }
        }

        Texture2D Solid(Color color)
        {
            var t = new Texture2D(1, 1); t.SetPixel(0, 0, color); t.Apply(); return t;
        }

        void InitStyles()
        {
            if (stylesReady) return;
            bg = Solid(new Color(.025f,.04f,.065f,.96f));
            active = Solid(new Color(.03f,.28f,.39f,1));
            normal = Solid(new Color(.09f,.13f,.19f,1));
            hover = Solid(new Color(.13f,.23f,.30f,1));
            panel = new GUIStyle(GUI.skin.box); panel.normal.background = bg;
            title = new GUIStyle(GUI.skin.label) { fontSize = 20, fontStyle = FontStyle.Bold };
            title.normal.textColor = new Color(.4f,.85f,1f);
            label = new GUIStyle(GUI.skin.label) { fontSize = 13, wordWrap = true };
            label.normal.textColor = new Color(.85f,.92f,1);
            small = new GUIStyle(label) { fontSize = 11 };
            small.normal.textColor = new Color(.56f,.66f,.76f);
            button = new GUIStyle(GUI.skin.button) { fontSize = 12, alignment = TextAnchor.MiddleLeft, padding = new RectOffset(12,8,7,7) };
            button.normal.background = normal; button.hover.background = hover; button.active.background = active;
            button.normal.textColor = Color.white; button.hover.textColor = Color.white; button.active.textColor = Color.white;
            stylesReady = true;
        }

        void OnGUI()
        {
            InitStyles();
            float w = Mathf.Min(320, Screen.width * .39f);
            GUILayout.BeginArea(new Rect(12,12,w,Mathf.Max(100, Screen.height-24)),panel);
            GUILayout.Space(10);
            GUILayout.Label("  AEROVIS / LAB",title);
            GUILayout.Label("  CONCEPT ART  •  EXHIBITION 01",small);
            GUILayout.Space(14);
            GUILayout.Label("  ARTWORK LIBRARY",small);
            for (int i = 0; i < names.Length; i++)
                if (GUILayout.Button((!cutscene && selected == i ? "●  " : "○  ") + names[i],button)) Select(i);
            GUILayout.Space(12);
            GUILayout.Label("  CINEMATIC PRESENTATION",small);
            if (GUILayout.Button("Civilian space-launch vignette",button)) BeginVignette();
            GUILayout.Space(12);
            GUILayout.Label("  CAMERA / PLAYBACK",small);
            if (!cutscene)
            {
                GUILayout.BeginHorizontal();
                if (GUILayout.Button("Orbit",button)) view=0;
                if (GUILayout.Button("Rear",button)) view=1;
                if (GUILayout.Button("Side",button)) view=2;
                GUILayout.EndHorizontal();
            }
            if (GUILayout.Button(playing ? "Pause" : "Play",button)) playing = !playing;
            if (GUILayout.Button("Restart presentation",button)) { clock=0; orbit=35; playing=true; }
            if (cutscene) clock = GUILayout.HorizontalSlider(clock,0f,1f);
            GUILayout.Label(cutscene ? "  Sequence: " + Mathf.RoundToInt(clock*100f) + "%" : "  Exhibit orbit",label);
            GUILayout.FlexibleSpace();
            GUILayout.Label("  Fictional artwork / no physical scale\n  No weapon testing or predictive flight model.",small);
            GUILayout.Space(12);
            GUILayout.EndArea();
        }

        void OnDestroy()
        {
            if (bg) Destroy(bg); if (active) Destroy(active); if (normal) Destroy(normal); if (hover) Destroy(hover);
        }
    }
}
