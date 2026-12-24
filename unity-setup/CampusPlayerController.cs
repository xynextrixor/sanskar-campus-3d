using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

/// <summary>
/// Smooth Third-Person (or First-Person) Controller for PC (WASD + Mouse drag)
/// and Mobile Android (right-side drag to orbit camera + mobileMoveInput hook).
/// Automatically drives Animator walk/run/jump parameters if a character model is attached!
/// </summary>
[RequireComponent(typeof(CharacterController))]
public class CampusPlayerController : MonoBehaviour
{
    public Transform playerCamera;
    public Transform characterVisual;
    public bool thirdPerson = true;
    public float cameraDistance = 4.6f;
    public float cameraHeight = 1.75f;

    public float walkSpeed = 7.5f;
    public float sprintSpeed = 14.5f;
    public float jumpHeight = 1.6f;
    public float gravity = -19.6f;
    public float lookSensitivity = 0.22f;

    // Hook a mobile UI virtual joystick into this vector!
    public Vector2 mobileMoveInput = Vector2.zero;

    private CharacterController controller;
    private Animator anim;
    private float verticalVel = 0f;
    private float yaw = 90f;
    private float pitch = 14f;
    private bool draggingLook = false;
    private Vector2 lastPointer;

    void Awake()
    {
        controller = GetComponent<CharacterController>();
        if (playerCamera == null && Camera.main != null)
            playerCamera = Camera.main.transform;
        if (characterVisual == null)
            characterVisual = transform.Find("PlayerCharacterModel");
        anim = GetComponentInChildren<Animator>();
        if (anim != null) anim.applyRootMotion = false;
        if (Time.timeScale == 0f) Time.timeScale = 1f;
        yaw = transform.eulerAngles.y;

        if (GameObject.Find("Campus_GroundSafetyCollider") == null)
        {
            GameObject safety = new GameObject("Campus_GroundSafetyCollider");
            safety.transform.position = new Vector3(0f, -5f, 0f);
            BoxCollider groundBox = safety.AddComponent<BoxCollider>();
            groundBox.size = new Vector3(1400f, 10f, 1400f);
        }
    }

    void Update()
    {
        // --- 1. Camera Orbit Look (Mouse drag OR right-half touch drag) ---
        bool handledTouch = false;
#if ENABLE_INPUT_SYSTEM
        if (Touchscreen.current != null)
        {
            foreach (var t in Touchscreen.current.touches)
            {
                if (!t.press.isPressed) continue;
                handledTouch = true;
                Vector2 pos = t.position.ReadValue();
                Vector2 delta = t.delta.ReadValue();
                if (pos.x > Screen.width * 0.4f && delta.sqrMagnitude > 0.01f)
                    ApplyLook(delta.x * lookSensitivity, delta.y * lookSensitivity);
            }
        }
        if (!handledTouch && Mouse.current != null)
        {
            if (Mouse.current.leftButton.wasPressedThisFrame || Mouse.current.rightButton.wasPressedThisFrame)
            {
                draggingLook = true;
                lastPointer = Mouse.current.position.ReadValue();
            }
            if (Mouse.current.leftButton.wasReleasedThisFrame || Mouse.current.rightButton.wasReleasedThisFrame)
                draggingLook = false;

            if (draggingLook)
            {
                Vector2 cur = Mouse.current.position.ReadValue();
                Vector2 delta = cur - lastPointer;
                lastPointer = cur;
                ApplyLook(delta.x * lookSensitivity, delta.y * lookSensitivity);
            }
        }

        // --- 2. Camera-Relative Movement ---
        float keyX = 0f, keyZ = 0f;
        bool sprinting = false;
        bool jumpPressed = false;
        var kb = Keyboard.current;
        if (kb != null)
        {
            if (kb.dKey.isPressed || kb.rightArrowKey.isPressed) keyX += 1f;
            if (kb.aKey.isPressed || kb.leftArrowKey.isPressed) keyX -= 1f;
            if (kb.wKey.isPressed || kb.upArrowKey.isPressed) keyZ += 1f;
            if (kb.sKey.isPressed || kb.downArrowKey.isPressed) keyZ -= 1f;
            sprinting = kb.leftShiftKey.isPressed || kb.rightShiftKey.isPressed;
            jumpPressed = kb.spaceKey.wasPressedThisFrame;
        }
        float moveX = keyX + mobileMoveInput.x;
        float moveZ = keyZ + mobileMoveInput.y;
#else
        if (Input.touchCount > 0)
        {
            handledTouch = true;
            for (int i = 0; i < Input.touchCount; i++)
            {
                Touch t = Input.GetTouch(i);
                if (t.position.x > Screen.width * 0.4f && t.phase == TouchPhase.Moved)
                    ApplyLook(t.deltaPosition.x * lookSensitivity, t.deltaPosition.y * lookSensitivity);
            }
        }
        if (!handledTouch)
        {
            if (Input.GetMouseButtonDown(0) || Input.GetMouseButtonDown(1))
            {
                draggingLook = true;
                lastPointer = Input.mousePosition;
            }
            if (Input.GetMouseButtonUp(0) || Input.GetMouseButtonUp(1))
                draggingLook = false;

            if (draggingLook)
            {
                Vector2 delta = (Vector2)Input.mousePosition - lastPointer;
                lastPointer = Input.mousePosition;
                ApplyLook(delta.x * lookSensitivity, delta.y * lookSensitivity);
            }
        }

        // --- 2. Camera-Relative Movement ---
        float moveX = Input.GetAxisRaw("Horizontal") + mobileMoveInput.x;
        float moveZ = Input.GetAxisRaw("Vertical") + mobileMoveInput.y;
        bool sprinting = Input.GetKey(KeyCode.LeftShift);
        bool jumpPressed = Input.GetKeyDown(KeyCode.Space);
#endif

        Quaternion camYawRot = Quaternion.Euler(0f, yaw, 0f);
        Vector3 move = Vector3.ClampMagnitude(camYawRot * new Vector3(moveX, 0f, moveZ), 1f);
        float speed = sprinting ? sprintSpeed : walkSpeed;

        // Rotate character model smoothly in movement direction in 3rd-person
        if (thirdPerson && move.sqrMagnitude > 0.01f)
        {
            Transform targetRotTf = characterVisual != null ? characterVisual : transform;
            Quaternion goal = Quaternion.LookRotation(move, Vector3.up);
            targetRotTf.rotation = Quaternion.Slerp(targetRotTf.rotation, goal, Time.deltaTime * 12f);
        }

        // --- 3. Gravity & Jump ---
        bool grounded = controller.isGrounded || transform.position.y <= 0.05f;
        if (grounded && verticalVel < 0f)
            verticalVel = -2f;

        if (grounded && jumpPressed)
            verticalVel = Mathf.Sqrt(jumpHeight * -2f * gravity);

        verticalVel += gravity * Time.deltaTime;
        Vector3 velocity = move * speed + Vector3.up * verticalVel;
        controller.Move(velocity * Time.deltaTime);

        // Hard floor at y = 0 so the player never falls through missing ground colliders
        if (transform.position.y < 0f && verticalVel <= 0f)
        {
            controller.enabled = false;
            transform.position = new Vector3(transform.position.x, 0f, transform.position.z);
            verticalVel = 0f;
            controller.enabled = true;
        }

        // --- 4. Update Animator if present ---
        float animSpeed = move.magnitude > 0.05f ? (sprinting ? 6.0f : 2.6f) : 0f;
        UpdateAnimator(animSpeed);
    }

    void LateUpdate()
    {
        if (playerCamera == null) return;
        if (thirdPerson)
        {
            Vector3 pivot = transform.position + Vector3.up * cameraHeight;
            Quaternion rot = Quaternion.Euler(pitch, yaw, 0f);
            Vector3 desiredPos = pivot - rot * Vector3.forward * cameraDistance;
            if (desiredPos.y < 0.45f) desiredPos.y = 0.45f;
            playerCamera.position = desiredPos;
            playerCamera.LookAt(pivot + Vector3.up * 0.15f);
        }
        else
        {
            transform.rotation = Quaternion.Euler(0f, yaw, 0f);
            playerCamera.position = transform.position + Vector3.up * 1.65f;
            playerCamera.rotation = Quaternion.Euler(pitch, yaw, 0f);
        }
    }

    private void ApplyLook(float dx, float dy)
    {
        yaw += dx;
        pitch = Mathf.Clamp(pitch - dy, -25f, 65f);
    }

    private void UpdateAnimator(float moveLevel)
    {
        if (anim == null) anim = GetComponentInChildren<Animator>();
        if (anim == null || anim.runtimeAnimatorController == null) return;
        if (anim.applyRootMotion) anim.applyRootMotion = false;
        bool isGroundedNow = controller.isGrounded || (verticalVel <= 0.1f && transform.position.y < 0.35f);
        foreach (AnimatorControllerParameter p in anim.parameters)
        {
            if (p.type == AnimatorControllerParameterType.Float &&
                (p.name == "Speed" || p.name == "speed" || p.name == "MoveSpeed" || p.name == "Forward"))
            {
                anim.SetFloat(p.name, moveLevel);
            }
            else if (p.type == AnimatorControllerParameterType.Float && p.name == "MotionSpeed")
            {
                anim.SetFloat(p.name, 1f);
            }
            else if (p.type == AnimatorControllerParameterType.Bool && p.name == "Grounded")
            {
                anim.SetBool(p.name, isGroundedNow);
            }
            else if (p.type == AnimatorControllerParameterType.Bool && p.name == "Jump")
            {
                anim.SetBool(p.name, !isGroundedNow && verticalVel > 0.5f);
            }
            else if (p.type == AnimatorControllerParameterType.Bool && p.name == "FreeFall")
            {
                anim.SetBool(p.name, !isGroundedNow && verticalVel < -1.5f);
            }
            else if (p.type == AnimatorControllerParameterType.Bool &&
                     (p.name == "IsWalking" || p.name == "isWalking" || p.name == "Walk" || p.name == "isMoving"))
            {
                anim.SetBool(p.name, moveLevel > 0.1f);
            }
            else if (p.type == AnimatorControllerParameterType.Bool &&
                     (p.name == "IsRunning" || p.name == "isRunning" || p.name == "Run"))
            {
                anim.SetBool(p.name, moveLevel > 3.5f);
            }
        }
    }
}
