using UnityEngine;
using UnityEngine.UI;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

/// <summary>
/// Live Top-Down Minimap HUD that follows CampusPlayer and rotates the player arrow.
/// Press M to toggle between compact Minimap and expanded Map view!
/// </summary>
public class CampusMinimapHUD : MonoBehaviour
{
    public Transform targetPlayer;
    public Camera minimapCamera;
    public RectTransform playerArrow;
    public RectTransform frameRect;

    public float followHeight = 140f;
    public float compactSize = 72f;
    public float expandedSize = 165f;

    private bool expanded = false;

    void Start()
    {
        if (targetPlayer == null)
        {
            GameObject p = GameObject.Find("CampusPlayer");
            if (p != null) targetPlayer = p.transform;
        }
    }

    void Update()
    {
#if ENABLE_INPUT_SYSTEM
        bool toggle = Keyboard.current != null && Keyboard.current.mKey.wasPressedThisFrame;
#else
        bool toggle = Input.GetKeyDown(KeyCode.M);
#endif
        if (toggle && minimapCamera != null && frameRect != null)
        {
            expanded = !expanded;
            minimapCamera.orthographicSize = expanded ? expandedSize : compactSize;
            float px = expanded ? 300f : 184f;
            frameRect.sizeDelta = new Vector2(px, px);
        }
    }

    void LateUpdate()
    {
        if (targetPlayer == null)
        {
            GameObject p = GameObject.Find("CampusPlayer");
            if (p != null) targetPlayer = p.transform;
            else return;
        }

        if (minimapCamera != null)
        {
            Vector3 p = targetPlayer.position;
            minimapCamera.transform.position = new Vector3(p.x, followHeight, p.z);
            minimapCamera.transform.rotation = Quaternion.Euler(90f, 0f, 0f);
        }

        if (playerArrow != null)
        {
            // Point arrow in player's facing direction (around Z in UI)
            float yaw = targetPlayer.eulerAngles.y;
            Transform visual = targetPlayer.Find("PlayerCharacterModel");
            if (visual != null) yaw = visual.eulerAngles.y;
            playerArrow.localRotation = Quaternion.Euler(0f, 0f, -yaw);
        }
    }
}
