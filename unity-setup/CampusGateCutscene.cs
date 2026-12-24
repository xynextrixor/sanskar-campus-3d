using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

/// <summary>
/// Cinematic 4-Shot Intro Cutscene for Sanskar Campus (16.5s):
/// 1. Full College Campus aerial flyover
/// 2. Main Entry Gate & Security Guards reveal
/// 3. Main Character tries to enter -> Guards turn him away in Hindi
/// 4. Main Character steps back confused, looking left & right -> Gameplay starts!
/// </summary>
public class CampusGateCutscene : MonoBehaviour
{
    [Header("Scene Anchors")]
    public Vector3 campusCenter = new Vector3(0f, 0f, 15f);
    public Vector3 gatePos = new Vector3(-94f, 0f, -76f);
    public Vector3 gateForward = Vector3.forward;
    public Vector3 gateRight = Vector3.right;

    [Header("Timing")]
    public float duration = 16.5f;
    public bool playOnStart = true;

    [Header("Hindi Voiceover & Subtitles")]
    public AudioClip shot1Voiceover; // Full campus flyover
    public AudioClip shot2Voiceover; // Main gate reveal
    public AudioClip shot3Voiceover; // Guard Hindi dialogue
    public AudioClip shot4Voiceover; // Confused character reaction
    public Font subtitleFont;
    public bool useDevanagariSubtitles = false;

    private Camera mainCam;
    private CampusPlayerController playerCtrl;
    private CharacterController playerCC;
    private Animator playerAnim;
    private AudioSource voiceSource;

    private int currentShot = -1;
    private bool isPlaying = false;
    private float elapsed = 0f;
    private Vector3 savedPlayerPos;
    private Quaternion savedPlayerRot;

    private GUIStyle barStyle;
    private GUIStyle subStyle;
    private GUIStyle speakerStyle;
    private GUIStyle skipStyle;

    void Start()
    {
        mainCam = Camera.main;
        if (mainCam == null) mainCam = Object.FindFirstObjectByType<Camera>();
        playerCtrl = Object.FindFirstObjectByType<CampusPlayerController>();
        if (playerCtrl != null)
        {
            playerCC = playerCtrl.GetComponent<CharacterController>();
            playerAnim = playerCtrl.GetComponentInChildren<Animator>(true);
        }

        voiceSource = GetComponent<AudioSource>();
        if (voiceSource == null) voiceSource = gameObject.AddComponent<AudioSource>();
        voiceSource.playOnAwake = false;

        if (playOnStart)
            StartCutscene();
    }

    public void StartCutscene()
    {
        if (mainCam == null) mainCam = Camera.main;
        if (playerCtrl == null) playerCtrl = Object.FindFirstObjectByType<CampusPlayerController>();
        if (mainCam == null) return;

        if (playerCtrl != null)
        {
            savedPlayerPos = playerCtrl.transform.position;
            savedPlayerRot = playerCtrl.transform.rotation;
            playerCtrl.enabled = false;
            if (playerCC != null) playerCC.enabled = false;
        }

        isPlaying = true;
        elapsed = 0f;
        currentShot = -1;
    }

    public void StopCutscene()
    {
        isPlaying = false;
        if (voiceSource != null && voiceSource.isPlaying) voiceSource.Stop();
        SetPlayerAnimSpeed(0f);

        if (playerCtrl != null)
        {
            // Place player just outside the gate ready to start Mission 1
            playerCtrl.transform.position = gatePos - gateForward * 12f + Vector3.up * 0.2f;
            playerCtrl.transform.rotation = Quaternion.LookRotation(gateForward, Vector3.up);
            if (playerCC != null) playerCC.enabled = true;
            playerCtrl.enabled = true;
        }
    }

    void Update()
    {
        bool skipPressed = false;
        bool replayPressed = false;
#if ENABLE_INPUT_SYSTEM
        if (Keyboard.current != null)
        {
            skipPressed = Keyboard.current.spaceKey.wasPressedThisFrame || Keyboard.current.escapeKey.wasPressedThisFrame;
            replayPressed = Keyboard.current.cKey.wasPressedThisFrame;
        }
#else
        skipPressed = Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.Escape);
        replayPressed = Input.GetKeyDown(KeyCode.C);
#endif

        if (!isPlaying)
        {
            if (replayPressed) StartCutscene();
            return;
        }

        if (skipPressed)
        {
            StopCutscene();
            return;
        }

        elapsed += Time.deltaTime;
        if (elapsed >= duration)
        {
            StopCutscene();
            return;
        }

        if (mainCam == null) return;

        float t = elapsed;
        int shot = t < 4.5f ? 0 : (t < 8.0f ? 1 : (t < 12.5f ? 2 : 3));
        if (shot != currentShot)
        {
            currentShot = shot;
            AudioClip clip = shot == 0 ? shot1Voiceover : (shot == 1 ? shot2Voiceover : (shot == 2 ? shot3Voiceover : shot4Voiceover));
            if (voiceSource != null && clip != null)
            {
                voiceSource.clip = clip;
                voiceSource.Play();
            }
        }

        Vector3 camPos;
        Vector3 lookTarget;

        if (shot == 0)
        {
            // Shot 1 (0 - 4.5s): Grand aerial sweep across the entire college campus
            float u = Mathf.SmoothStep(0f, 1f, t / 4.5f);
            Vector3 pA = campusCenter + new Vector3(70f, 52f, 85f);
            Vector3 pB = gatePos - gateForward * 45f + gateRight * -25f + Vector3.up * 26f;
            camPos = Vector3.Lerp(pA, pB, u);
            lookTarget = Vector3.Lerp(campusCenter + Vector3.up * 4f, gatePos + Vector3.up * 4f, u);
        }
        else if (shot == 1)
        {
            // Shot 2 (4.5 - 8.0s): Swoop down to reveal the Main Entry Gate & Security Guards
            float u = Mathf.SmoothStep(0f, 1f, (t - 4.5f) / 3.5f);
            Vector3 pA = gatePos - gateForward * 24f + gateRight * -14f + Vector3.up * 11f;
            Vector3 pB = gatePos - gateForward * 10f + gateRight * 8f + Vector3.up * 3.0f;
            camPos = Vector3.Lerp(pA, pB, u);
            lookTarget = gatePos + Vector3.up * 2.5f;
        }
        else if (shot == 2)
        {
            // Shot 3 (8.0 - 12.5s): Main character walks toward gate, guards stop & turn him away
            float u = Mathf.Clamp01((t - 8.0f) / 4.5f);
            if (playerCtrl != null)
            {
                if (u < 0.48f)
                {
                    // Walk up to gate
                    float wu = Mathf.SmoothStep(0f, 1f, u / 0.48f);
                    playerCtrl.transform.position = Vector3.Lerp(gatePos - gateForward * 14f, gatePos - gateForward * 5.2f, wu);
                    playerCtrl.transform.rotation = Quaternion.LookRotation(gateForward, Vector3.up);
                    SetPlayerAnimSpeed(0.55f);
                }
                else if (u < 0.68f)
                {
                    // Stopped by guards
                    playerCtrl.transform.position = gatePos - gateForward * 5.2f;
                    playerCtrl.transform.rotation = Quaternion.LookRotation(gateForward, Vector3.up);
                    SetPlayerAnimSpeed(0f);
                }
                else
                {
                    // Turned back away from the gate
                    float bu = Mathf.SmoothStep(0f, 1f, (u - 0.68f) / 0.32f);
                    playerCtrl.transform.position = Vector3.Lerp(gatePos - gateForward * 5.2f, gatePos - gateForward * 11.5f, bu);
                    playerCtrl.transform.rotation = Quaternion.LookRotation(-gateForward, Vector3.up);
                    SetPlayerAnimSpeed(0.45f);
                }
            }

            Vector3 pPos = playerCtrl != null ? playerCtrl.transform.position : (gatePos - gateForward * 7f);
            camPos = gatePos - gateForward * 9.5f + gateRight * 6.5f + Vector3.up * 2.3f;
            lookTarget = Vector3.Lerp(gatePos + Vector3.up * 1.6f, pPos + Vector3.up * 1.4f, 0.5f);
        }
        else
        {
            // Shot 4 (12.5 - 16.5s): Close-up on Main Character looking confused & glancing left/right
            float u = Mathf.Clamp01((t - 12.5f) / 4.0f);
            SetPlayerAnimSpeed(0f);
            Vector3 pPos = gatePos - gateForward * 11.5f;
            if (playerCtrl != null)
            {
                playerCtrl.transform.position = pPos;
                // Confused look left -> right -> forward
                float lookYaw = Mathf.Sin(u * Mathf.PI * 2.4f) * 55f;
                playerCtrl.transform.rotation = Quaternion.LookRotation(-gateForward, Vector3.up) * Quaternion.Euler(0f, lookYaw, 0f);
            }

            Vector3 closePos = pPos - gateForward * 3.8f + gateRight * 1.4f + Vector3.up * 1.8f;
            Vector3 gameplayPos = pPos - gateForward * 5.5f + Vector3.up * 2.7f;
            camPos = u < 0.72f ? closePos : Vector3.Lerp(closePos, gameplayPos, Mathf.SmoothStep(0f, 1f, (u - 0.72f) / 0.28f));
            lookTarget = pPos + Vector3.up * 1.55f;
        }

        mainCam.transform.position = camPos;
        mainCam.transform.LookAt(lookTarget);
    }

    private void SetPlayerAnimSpeed(float spd)
    {
        if (playerAnim == null || playerAnim.runtimeAnimatorController == null) return;
        foreach (AnimatorControllerParameter p in playerAnim.parameters)
        {
            if (p.name == "Speed" && p.type == AnimatorControllerParameterType.Float)
            {
                playerAnim.SetFloat("Speed", spd);
                return;
            }
        }
    }

    void OnGUI()
    {
        if (!isPlaying) return;
        InitStyles();

        // Cinematic letterbox black bars
        float barH = Mathf.Max(62f, Screen.height * 0.12f);
        GUI.Box(new Rect(0f, 0f, Screen.width, barH), GUIContent.none, barStyle);
        GUI.Box(new Rect(0f, Screen.height - barH, Screen.width, barH), GUIContent.none, barStyle);

        string speaker = "";
        string sub = "";

        if (elapsed < 4.5f)
        {
            speaker = "SANSKAR CAMPUS";
            sub = useDevanagariSubtitles
                ? "संस्कार एजुकेशनल ग्रुप — कॉलेज कैंपस"
                : "Sanskar Educational Group — Poora College Campus";
        }
        else if (elapsed < 8.0f)
        {
            speaker = "MAIN ENTRY GATE";
            sub = useDevanagariSubtitles
                ? "कॉलेज का मुख्य प्रवेश द्वार और सिक्योरिटी गार्ड्स"
                : "College ka Main Entry Gate aur Security Guards";
        }
        else if (elapsed < 12.5f)
        {
            speaker = "SECURITY GUARD";
            sub = useDevanagariSubtitles
                ? "\"रुकिए! आपका आईडी कार्ड कहाँ है? बिना आईडी कार्ड के अंदर जाना मना है, बाहर जाइए!\""
                : "\"Ruko! Tumhara ID Card kahan hai? Bina ID ke andar jaana mana hai, wapas bahar jao!\"";
        }
        else
        {
            speaker = "MAIN CHARACTER";
            sub = useDevanagariSubtitles
                ? "\"अरे यार! आईडी कार्ड तो घर ही रह गया... अब कॉलेज के अंदर कैसे जाऊँ?\""
                : "\"Are yaar! ID Card toh ghar hi reh gaya... ab college ke andar kaise jaaun?\"";
        }

        GUI.Label(new Rect(40f, Screen.height - barH + 6f, Screen.width - 80f, 22f), speaker, speakerStyle);
        GUI.Label(new Rect(40f, Screen.height - barH + 26f, Screen.width - 80f, barH - 30f), sub, subStyle);
        GUI.Label(new Rect(Screen.width - 210f, 14f, 190f, 28f), "Press [SPACE] to Skip", skipStyle);
    }

    private void InitStyles()
    {
        if (barStyle != null) return;
        Texture2D black = new Texture2D(1, 1);
        black.SetPixel(0, 0, Color.black);
        black.Apply();

        barStyle = new GUIStyle(GUI.skin.box);
        barStyle.normal.background = black;

        speakerStyle = new GUIStyle(GUI.skin.label)
        {
            font = subtitleFont,
            fontSize = 13,
            fontStyle = FontStyle.Bold,
            alignment = TextAnchor.MiddleCenter,
            normal = { textColor = new Color(1.0f, 0.78f, 0.25f) }
        };

        subStyle = new GUIStyle(GUI.skin.label)
        {
            font = subtitleFont,
            fontSize = 17,
            fontStyle = FontStyle.Bold,
            wordWrap = true,
            alignment = TextAnchor.MiddleCenter,
            normal = { textColor = Color.white }
        };

        skipStyle = new GUIStyle(GUI.skin.label)
        {
            fontSize = 13,
            alignment = TextAnchor.MiddleRight,
            normal = { textColor = new Color(0.85f, 0.85f, 0.85f) }
        };
    }
}
