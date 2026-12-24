using UnityEngine;
using System.Collections.Generic;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

/// <summary>
/// Mission 1: "No ID, No Entry"
/// 1. Try to enter the Main Entry Gate (no ID card -> guards block & chase you out).
/// 2. Knock out an outside NPC (Left-Click or [F]) and pick up their College ID Card.
/// 3. Wear the ID card and walk through the Main Entry Gate to complete Mission 1!
/// </summary>
public class CampusMissionManager : MonoBehaviour
{
    public enum MissionState
    {
        ApproachGate,
        TakedownNPC,
        PickupIDCard,
        EnterGate,
        Completed
    }

    [Header("Gate Reference")]
    public Vector3 gatePos = new Vector3(-94f, 0f, -76f);
    public Vector3 gateForward = Vector3.forward;
    public Vector3 gateRight = Vector3.right;
    public GameObject[] npcPrefabs;

    [Header("Runtime State")]
    public MissionState state = MissionState.ApproachGate;
    public bool hasIDCard = false;

    private Transform playerTf;
    private GameObject gateBarrier;
    private GameObject beaconRoot;
    private Transform beaconRing;
    private Transform beaconBeam;
    private GameObject droppedIDCard;
    private readonly List<OutsideTargetNPC> targetNPCs = new List<OutsideTargetNPC>();

    private string guardDialogue = "";
    private float guardDialogueTimer = 0f;
    private float completeBannerTimer = 0f;
    private int campusXP = 0;

    private GUIStyle boxStyle;
    private GUIStyle titleStyle;
    private GUIStyle textStyle;
    private GUIStyle distStyle;
    private GUIStyle alertStyle;
    private GUIStyle passTitleStyle;
    private GUIStyle passSubStyle;

    private class OutsideTargetNPC
    {
        public GameObject root;
        public Animator anim;
        public GameObject marker;
        public bool knockedOut;
        public Vector3 basePos;
        public float wanderPhase;
    }

    void Start()
    {
        FindPlayer();
        BuildGateBarrier();
        BuildBeacon();
        SpawnOutsideNPCs();
        UpdateBeaconToCurrentTarget();
    }

    void Update()
    {
        if (playerTf == null)
        {
            FindPlayer();
            return;
        }

        if (guardDialogueTimer > 0f)
            guardDialogueTimer -= Time.deltaTime;

        if (completeBannerTimer > 0f)
            completeBannerTimer -= Time.deltaTime;

        AnimateBeacon();
        AnimateOutsideNPCs();

        bool attackPressed = ReadAttackInput();
        bool restartPressed = ReadRestartInput();

        Vector3 gateOutsideSpot = gatePos - gateForward * 3.5f;
        Vector3 gateInsideSpot = gatePos + gateForward * 5.0f;

        switch (state)
        {
            case MissionState.ApproachGate:
            {
                float distToGate = FlatDist(playerTf.position, gatePos);
                if (distToGate < 7.0f)
                {
                    guardDialogue = "GUARD: Hey! Where is your College ID Card? No ID, no entry! Get out!";
                    guardDialogueTimer = 4.5f;
                    state = MissionState.TakedownNPC;
                    UpdateBeaconToCurrentTarget();
                }
                break;
            }

            case MissionState.TakedownNPC:
            {
                // Keep warning if player keeps pushing against the gate without an ID
                if (FlatDist(playerTf.position, gatePos) < 5.5f && guardDialogueTimer <= 0.5f)
                {
                    guardDialogue = "GUARD: Step back! You cannot enter without an ID Card!";
                    guardDialogueTimer = 3.0f;
                }

                OutsideTargetNPC nearest = GetNearestAliveNPC(3.0f);
                if (attackPressed && nearest != null)
                {
                    KnockOutNPC(nearest);
                    SpawnDroppedIDCard(nearest.root.transform.position + Vector3.up * 0.25f);
                    state = MissionState.PickupIDCard;
                    UpdateBeaconToCurrentTarget();
                }
                break;
            }

            case MissionState.PickupIDCard:
            {
                if (droppedIDCard != null)
                {
                    droppedIDCard.transform.Rotate(0f, 90f * Time.deltaTime, 0f);
                    if (FlatDist(playerTf.position, droppedIDCard.transform.position) < 2.3f)
                    {
                        Destroy(droppedIDCard);
                        droppedIDCard = null;
                        hasIDCard = true;
                        guardDialogue = "Got the College ID Card! Now head back to the Main Gate.";
                        guardDialogueTimer = 3.5f;

                        // Unlock gate barrier so player can enter
                        if (gateBarrier != null) gateBarrier.SetActive(false);

                        state = MissionState.EnterGate;
                        UpdateBeaconToCurrentTarget();
                    }
                }
                break;
            }

            case MissionState.EnterGate:
            {
                if (FlatDist(playerTf.position, gatePos) < 5.0f && guardDialogueTimer <= 0.5f)
                {
                    guardDialogue = "GUARD: ID Card verified. Welcome to Sanskar Campus!";
                    guardDialogueTimer = 3.5f;
                }

                // Complete mission once player passes through the gate inside campus
                Vector3 toPlayer = playerTf.position - gatePos;
                float forwardProgress = Vector3.Dot(new Vector3(toPlayer.x, 0f, toPlayer.z), new Vector3(gateForward.x, 0f, gateForward.z));
                if (forwardProgress >= 4.0f && FlatDist(playerTf.position, gateInsideSpot) < 10.0f)
                {
                    state = MissionState.Completed;
                    campusXP += 100;
                    completeBannerTimer = 7.0f;
                    if (beaconRoot != null) beaconRoot.SetActive(false);
                }
                break;
            }

            case MissionState.Completed:
            {
                if (restartPressed)
                    RestartMission();
                break;
            }
        }
    }

    public void RestartMission()
    {
        hasIDCard = false;
        state = MissionState.ApproachGate;
        completeBannerTimer = 0f;
        guardDialogue = "";
        guardDialogueTimer = 0f;

        if (droppedIDCard != null) Destroy(droppedIDCard);
        foreach (var npc in targetNPCs)
        {
            if (npc.root != null) Destroy(npc.root);
        }
        targetNPCs.Clear();

        if (gateBarrier != null) gateBarrier.SetActive(true);
        SpawnOutsideNPCs();
        UpdateBeaconToCurrentTarget();

        if (playerTf != null)
        {
            CharacterController cc = playerTf.GetComponent<CharacterController>();
            if (cc != null) cc.enabled = false;
            playerTf.position = gatePos - gateForward * 14f + Vector3.up * 0.2f;
            playerTf.rotation = Quaternion.LookRotation(gateForward, Vector3.up);
            if (cc != null) cc.enabled = true;
        }
    }

    private void KnockOutNPC(OutsideTargetNPC npc)
    {
        npc.knockedOut = true;
        if (npc.marker != null) npc.marker.SetActive(false);
        if (npc.anim != null) npc.anim.enabled = false;
        // Knock flat onto the ground
        npc.root.transform.rotation = Quaternion.Euler(85f, npc.root.transform.eulerAngles.y, 0f);
        npc.root.transform.position = new Vector3(npc.root.transform.position.x, 0.22f, npc.root.transform.position.z);
    }

    private void SpawnDroppedIDCard(Vector3 pos)
    {
        if (droppedIDCard != null) Destroy(droppedIDCard);
        droppedIDCard = new GameObject("Dropped_College_ID_Card");
        droppedIDCard.transform.position = new Vector3(pos.x, 0.35f, pos.z);

        Shader urpLit = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
        Material cardMat = MakeGlowMat(urpLit, new Color(0.15f, 0.85f, 1.0f), 2.5f);
        Material strapMat = MakeGlowMat(urpLit, new Color(0.95f, 0.78f, 0.15f), 1.5f);

        GameObject card = GameObject.CreatePrimitive(PrimitiveType.Cube);
        Destroy(card.GetComponent<Collider>());
        card.transform.SetParent(droppedIDCard.transform, false);
        card.transform.localScale = new Vector3(0.45f, 0.62f, 0.06f);
        card.GetComponent<Renderer>().sharedMaterial = cardMat;

        GameObject strip = GameObject.CreatePrimitive(PrimitiveType.Cube);
        Destroy(strip.GetComponent<Collider>());
        strip.transform.SetParent(droppedIDCard.transform, false);
        strip.transform.localPosition = new Vector3(0f, 0.20f, 0f);
        strip.transform.localScale = new Vector3(0.46f, 0.14f, 0.07f);
        strip.GetComponent<Renderer>().sharedMaterial = strapMat;
    }

    private void SpawnOutsideNPCs()
    {
        Shader urpLit = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
        Material shirtMat = MakeGlowMat(urpLit, new Color(0.82f, 0.28f, 0.22f), 0f);
        Material pantsMat = MakeGlowMat(urpLit, new Color(0.14f, 0.16f, 0.22f), 0f);
        Material skinMat = MakeGlowMat(urpLit, new Color(0.86f, 0.68f, 0.54f), 0f);
        Material markerMat = MakeGlowMat(urpLit, new Color(1.0f, 0.25f, 0.20f), 2.0f);

        Vector3[] offsets =
        {
            new Vector3(-11f, 0f, -12f),
            new Vector3( 12f, 0f, -14f),
            new Vector3(  4f, 0f, -20f)
        };

        for (int i = 0; i < offsets.Length; i++)
        {
            Vector3 pos = gatePos + gateRight * offsets[i].x + gateForward * offsets[i].z;
            pos.y = 0f;

            GameObject go = new GameObject($"Mission1_OutsideNPC_{i + 1}");
            go.transform.position = pos;
            go.transform.rotation = Quaternion.LookRotation(-gateForward, Vector3.up);

            if (npcPrefabs != null && npcPrefabs.Length > 0 && npcPrefabs[i % npcPrefabs.Length] != null)
            {
                GameObject model = Instantiate(npcPrefabs[i % npcPrefabs.Length], go.transform);
                model.name = "NPCModel";
                model.transform.localPosition = Vector3.zero;
                model.transform.localRotation = Quaternion.identity;
                foreach (Camera c in model.GetComponentsInChildren<Camera>(true)) Destroy(c.gameObject);
                foreach (AudioListener al in model.GetComponentsInChildren<AudioListener>(true)) Destroy(al);
                foreach (CharacterController cc in model.GetComponentsInChildren<CharacterController>(true)) Destroy(cc);
                Animator a = model.GetComponentInChildren<Animator>(true);
                if (a != null) a.applyRootMotion = false;
                Renderer[] rs = model.GetComponentsInChildren<Renderer>(true);
                if (rs.Length > 0)
                {
                    Bounds b = rs[0].bounds;
                    for (int r = 1; r < rs.Length; r++) b.Encapsulate(rs[r].bounds);
                    if (b.size.y > 0.05f) model.transform.localScale *= Mathf.Clamp(1.75f / b.size.y, 0.2f, 5f);
                }
            }
            else
            {
                BuildSimpleStudent(go.transform, shirtMat, pantsMat, skinMat);
            }

            GameObject marker = GameObject.CreatePrimitive(PrimitiveType.Cube);
            marker.name = "TargetMarker";
            Destroy(marker.GetComponent<Collider>());
            marker.transform.SetParent(go.transform, false);
            marker.transform.localPosition = new Vector3(0f, 2.35f, 0f);
            marker.transform.localRotation = Quaternion.Euler(45f, 45f, 0f);
            marker.transform.localScale = new Vector3(0.28f, 0.28f, 0.28f);
            marker.GetComponent<Renderer>().sharedMaterial = markerMat;

            targetNPCs.Add(new OutsideTargetNPC
            {
                root = go,
                anim = go.GetComponentInChildren<Animator>(true),
                marker = marker,
                knockedOut = false,
                basePos = pos,
                wanderPhase = i * 1.8f
            });
        }
    }

    private void BuildSimpleStudent(Transform root, Material shirt, Material pants, Material skin)
    {
        MakePart("LegL", PrimitiveType.Cube, root, new Vector3(-0.10f, 0.42f, 0f), new Vector3(0.15f, 0.84f, 0.16f), pants);
        MakePart("LegR", PrimitiveType.Cube, root, new Vector3(0.10f, 0.42f, 0f), new Vector3(0.15f, 0.84f, 0.16f), pants);
        MakePart("Torso", PrimitiveType.Cube, root, new Vector3(0f, 1.12f, 0f), new Vector3(0.40f, 0.56f, 0.22f), shirt);
        MakePart("ArmL", PrimitiveType.Cube, root, new Vector3(-0.27f, 1.10f, 0f), new Vector3(0.12f, 0.50f, 0.13f), shirt);
        MakePart("ArmR", PrimitiveType.Cube, root, new Vector3(0.27f, 1.10f, 0f), new Vector3(0.12f, 0.50f, 0.13f), shirt);
        MakePart("Head", PrimitiveType.Sphere, root, new Vector3(0f, 1.58f, 0f), new Vector3(0.25f, 0.27f, 0.25f), skin);
    }

    private void MakePart(string name, PrimitiveType type, Transform parent, Vector3 pos, Vector3 scale, Material mat)
    {
        GameObject p = GameObject.CreatePrimitive(type);
        p.name = name;
        Destroy(p.GetComponent<Collider>());
        p.transform.SetParent(parent, false);
        p.transform.localPosition = pos;
        p.transform.localScale = scale;
        p.GetComponent<Renderer>().sharedMaterial = mat;
    }

    private void AnimateOutsideNPCs()
    {
        foreach (var npc in targetNPCs)
        {
            if (npc.knockedOut || npc.root == null) continue;
            float offset = Mathf.Sin(Time.time * 1.1f + npc.wanderPhase) * 2.2f;
            npc.root.transform.position = npc.basePos + gateRight * offset;
            if (npc.marker != null)
            {
                npc.marker.SetActive(state == MissionState.TakedownNPC);
                npc.marker.transform.Rotate(0f, 90f * Time.deltaTime, 0f, Space.World);
            }
        }
    }

    private OutsideTargetNPC GetNearestAliveNPC(float maxRange)
    {
        OutsideTargetNPC best = null;
        float bestDist = maxRange;
        foreach (var npc in targetNPCs)
        {
            if (npc.knockedOut || npc.root == null) continue;
            float d = FlatDist(playerTf.position, npc.root.transform.position);
            if (d < bestDist)
            {
                bestDist = d;
                best = npc;
            }
        }
        return best;
    }

    private void BuildGateBarrier()
    {
        gateBarrier = new GameObject("Mission1_GateBarrier");
        gateBarrier.transform.position = gatePos + Vector3.up * 2f;
        gateBarrier.transform.rotation = Quaternion.LookRotation(gateForward, Vector3.up);
        BoxCollider bc = gateBarrier.AddComponent<BoxCollider>();
        bc.size = new Vector3(12f, 4f, 1.2f);
    }

    private void BuildBeacon()
    {
        beaconRoot = new GameObject("Mission_Waypoint_Beacon");
        Shader urpLit = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
        Material mat = MakeGlowMat(urpLit, new Color(1.0f, 0.78f, 0.15f), 2.2f);

        GameObject ring = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        Destroy(ring.GetComponent<Collider>());
        ring.transform.SetParent(beaconRoot.transform, false);
        ring.transform.localPosition = new Vector3(0f, 0.12f, 0f);
        ring.transform.localScale = new Vector3(3.0f, 0.08f, 3.0f);
        ring.GetComponent<Renderer>().sharedMaterial = mat;
        beaconRing = ring.transform;

        GameObject beam = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        Destroy(beam.GetComponent<Collider>());
        beam.transform.SetParent(beaconRoot.transform, false);
        beam.transform.localPosition = new Vector3(0f, 6.0f, 0f);
        beam.transform.localScale = new Vector3(0.40f, 5.5f, 0.40f);
        beam.GetComponent<Renderer>().sharedMaterial = mat;
        beaconBeam = beam.transform;
    }

    private void AnimateBeacon()
    {
        if (beaconRoot == null || !beaconRoot.activeSelf) return;
        if (beaconRing != null)
        {
            float pulse = 1f + Mathf.Sin(Time.time * 4f) * 0.14f;
            beaconRing.localScale = new Vector3(pulse * 3.0f, 0.08f, pulse * 3.0f);
            beaconRing.Rotate(0f, 55f * Time.deltaTime, 0f);
        }
        if (beaconBeam != null)
            beaconBeam.localPosition = new Vector3(0f, 6.0f + Mathf.Sin(Time.time * 2.5f) * 0.5f, 0f);
    }

    private void UpdateBeaconToCurrentTarget()
    {
        if (beaconRoot == null) return;
        Vector3 target = gatePos;
        if (state == MissionState.ApproachGate) target = gatePos - gateForward * 3.0f;
        else if (state == MissionState.TakedownNPC && targetNPCs.Count > 0 && targetNPCs[0].root != null)
            target = targetNPCs[0].root.transform.position;
        else if (state == MissionState.PickupIDCard && droppedIDCard != null)
            target = droppedIDCard.transform.position;
        else if (state == MissionState.EnterGate)
            target = gatePos + gateForward * 5.0f;

        target.y = 0f;
        beaconRoot.transform.position = target;
        beaconRoot.SetActive(state != MissionState.Completed);
    }

    private void FindPlayer()
    {
        GameObject p = GameObject.Find("CampusPlayer");
        if (p != null) { playerTf = p.transform; return; }
        var ctrl = Object.FindFirstObjectByType<CampusPlayerController>();
        if (ctrl != null) playerTf = ctrl.transform;
    }

    private bool ReadAttackInput()
    {
#if ENABLE_INPUT_SYSTEM
        bool key = Keyboard.current != null && Keyboard.current.fKey.wasPressedThisFrame;
        bool mouse = Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame;
        return key || mouse;
#else
        return Input.GetKeyDown(KeyCode.F) || Input.GetMouseButtonDown(0);
#endif
    }

    private bool ReadRestartInput()
    {
#if ENABLE_INPUT_SYSTEM
        return Keyboard.current != null && Keyboard.current.rKey.wasPressedThisFrame;
#else
        return Input.GetKeyDown(KeyCode.R);
#endif
    }

    private float FlatDist(Vector3 a, Vector3 b)
    {
        return Vector2.Distance(new Vector2(a.x, a.z), new Vector2(b.x, b.z));
    }

    private Material MakeGlowMat(Shader shader, Color col, float emissionStrength)
    {
        Material m = new Material(shader);
        if (m.HasProperty("_BaseColor")) m.SetColor("_BaseColor", col);
        if (m.HasProperty("_Color")) m.SetColor("_Color", col);
        if (emissionStrength > 0f && m.HasProperty("_EmissionColor"))
        {
            m.EnableKeyword("_EMISSION");
            m.SetColor("_EmissionColor", col * emissionStrength);
        }
        return m;
    }

    void OnGUI()
    {
        InitStyles();

        float boxW = 390f;
        float boxH = 122f;
        GUI.Box(new Rect(16f, 16f, boxW, boxH), GUIContent.none, boxStyle);

        string idBadge = hasIDCard ? "ID CARD: EQUIPPED (STOLEN)" : "ID CARD: MISSING (LEFT AT HOME)";
        string objective = "";
        string hint = "";

        if (state == MissionState.ApproachGate)
        {
            objective = "1/4: Walk to the Main Entry Gate to enter the college.";
            hint = $"Follow Yellow Beacon  •  {FlatDist(playerTf != null ? playerTf.position : gatePos, gatePos):F0}m";
        }
        else if (state == MissionState.TakedownNPC)
        {
            objective = "2/4: Guards blocked you! Knock out an outside NPC (with Red Diamond) to steal their ID Card.";
            bool nearNPC = playerTf != null && GetNearestAliveNPC(3.0f) != null;
            hint = nearNPC ? "PRESS [F] OR LEFT-CLICK TO KNOCK OUT NPC!" : "Go to an outside NPC near the road";
        }
        else if (state == MissionState.PickupIDCard)
        {
            objective = "3/4: Walk over the glowing College ID Card to pick it up and wear it.";
            hint = "Walk onto the glowing blue ID Card";
        }
        else if (state == MissionState.EnterGate)
        {
            objective = "4/4: ID Card equipped! Walk through the Main Entry Gate into the campus.";
            hint = $"Enter Main Gate  •  {FlatDist(playerTf != null ? playerTf.position : gatePos, gatePos):F0}m";
        }
        else
        {
            objective = $"MISSION 1 COMPLETE!  •  Campus XP: {campusXP}";
            hint = "You entered Sanskar Campus! Press [R] to replay Mission 1.";
        }

        GUI.Label(new Rect(28f, 24f, boxW - 24f, 22f), $"MISSION 1: NO ID, NO ENTRY  •  {idBadge}", titleStyle);
        GUI.Label(new Rect(28f, 48f, boxW - 24f, 48f), objective, textStyle);
        GUI.Label(new Rect(28f, 102f, boxW - 24f, 22f), hint, distStyle);

        if (guardDialogueTimer > 0f && !string.IsNullOrEmpty(guardDialogue))
        {
            float dw = 560f;
            float dh = 46f;
            Rect dRect = new Rect((Screen.width - dw) * 0.5f, Screen.height - 110f, dw, dh);
            GUI.Box(dRect, GUIContent.none, boxStyle);
            GUI.Label(dRect, guardDialogue, alertStyle);
        }

        if (state == MissionState.Completed && completeBannerTimer > 0f)
        {
            float bw = 480f;
            float bh = 100f;
            Rect bRect = new Rect((Screen.width - bw) * 0.5f, 80f, bw, bh);
            GUI.Box(bRect, GUIContent.none, boxStyle);
            GUI.Label(new Rect(bRect.x, bRect.y + 16f, bw, 38f), "MISSION PASSED!", passTitleStyle);
            GUI.Label(new Rect(bRect.x, bRect.y + 56f, bw, 28f), "Entered Sanskar Campus with Stolen ID (+100 XP)", passSubStyle);
        }
    }

    private void InitStyles()
    {
        if (boxStyle != null) return;
        Texture2D bgTex = new Texture2D(1, 1);
        bgTex.SetPixel(0, 0, new Color(0.06f, 0.08f, 0.14f, 0.86f));
        bgTex.Apply();

        boxStyle = new GUIStyle(GUI.skin.box);
        boxStyle.normal.background = bgTex;

        titleStyle = new GUIStyle(GUI.skin.label) { fontSize = 12, fontStyle = FontStyle.Bold, normal = { textColor = new Color(1.0f, 0.82f, 0.25f) } };
        textStyle = new GUIStyle(GUI.skin.label) { fontSize = 13, wordWrap = true, normal = { textColor = Color.white } };
        distStyle = new GUIStyle(GUI.skin.label) { fontSize = 12, fontStyle = FontStyle.Bold, normal = { textColor = new Color(0.45f, 0.92f, 1.0f) } };
        alertStyle = new GUIStyle(GUI.skin.label) { fontSize = 14, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter, normal = { textColor = new Color(1.0f, 0.90f, 0.40f) } };
        passTitleStyle = new GUIStyle(GUI.skin.label) { fontSize = 26, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter, normal = { textColor = new Color(1.0f, 0.84f, 0.20f) } };
        passSubStyle = new GUIStyle(GUI.skin.label) { fontSize = 14, alignment = TextAnchor.MiddleCenter, normal = { textColor = Color.white } };
    }
}
