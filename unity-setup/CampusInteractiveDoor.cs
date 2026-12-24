using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

/// <summary>
/// Hinged interactive door that smoothly swings open when the player approaches (or presses E).
/// Works automatically on both PC and Mobile!
/// </summary>
public class CampusInteractiveDoor : MonoBehaviour
{
    public Transform doorPivot;
    public float openAngle = 92f;
    public float triggerDistance = 3.4f;
    public float swingSpeed = 6f;

    private Transform playerTf;
    private Quaternion closedRot;
    private Quaternion openRot;
    private bool isOpen = false;

    void Start()
    {
        if (doorPivot == null) doorPivot = transform;
        closedRot = doorPivot.localRotation;
        openRot = closedRot * Quaternion.Euler(0f, openAngle, 0f);
        GameObject p = GameObject.Find("CampusPlayer");
        if (p != null) playerTf = p.transform;
    }

    void Update()
    {
        if (playerTf == null)
        {
            GameObject p = GameObject.Find("CampusPlayer");
            if (p != null) playerTf = p.transform;
            else return;
        }

        float dist = Vector3.Distance(transform.position, playerTf.position);
        if (dist < triggerDistance)
            isOpen = true;
        else if (dist > triggerDistance + 1.4f)
            isOpen = false;

#if ENABLE_INPUT_SYSTEM
        bool ePressed = Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame;
#else
        bool ePressed = Input.GetKeyDown(KeyCode.E);
#endif
        if (dist < triggerDistance + 1.2f && ePressed)
            isOpen = !isOpen;

        Quaternion target = isOpen ? openRot : closedRot;
        doorPivot.localRotation = Quaternion.Slerp(doorPivot.localRotation, target, Time.deltaTime * swingSpeed);
    }
}
