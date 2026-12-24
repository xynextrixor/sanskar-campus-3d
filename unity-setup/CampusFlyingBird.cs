using UnityEngine;

/// <summary>
/// Animates a stylized 3D bird soaring in a smooth elliptical path with flapping wings.
/// </summary>
public class CampusFlyingBird : MonoBehaviour
{
    public Transform leftWing;
    public Transform rightWing;

    public Vector3 orbitCenter = Vector3.zero;
    public float radiusX = 65f;
    public float radiusZ = 45f;
    public float baseHeight = 36f;
    public float angularSpeed = 0.24f;
    public float phaseOffset = 0f;
    public float flapSpeed = 7.5f;
    public float flapAngle = 36f;

    private float angle;
    private float flapTimer;

    void Start()
    {
        angle = phaseOffset;
        flapTimer = phaseOffset * 3.1f;
    }

    void Update()
    {
        float dt = Time.deltaTime;
        angle += angularSpeed * dt;
        flapTimer += flapSpeed * dt;

        // Smooth soaring path with gentle vertical thermal glide
        float x = orbitCenter.x + Mathf.Cos(angle) * radiusX;
        float z = orbitCenter.z + Mathf.Sin(angle) * radiusZ;
        float y = baseHeight + Mathf.Sin(angle * 2f + phaseOffset) * 2.8f;

        Vector3 nextPos = new Vector3(x, y, z);
        Vector3 dir = nextPos - transform.position;
        if (dir.sqrMagnitude > 0.0001f)
        {
            Quaternion targetRot = Quaternion.LookRotation(dir.normalized, Vector3.up);
            // Subtle bank into turns
            float bank = Mathf.Clamp(-angularSpeed * 42f, -22f, 22f);
            targetRot *= Quaternion.Euler(0f, 0f, bank);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRot, dt * 5f);
        }
        transform.position = nextPos;

        // Periodic gliding vs flapping
        float glideBlend = Mathf.Clamp01(Mathf.Sin(flapTimer * 0.14f) * 1.4f + 0.6f);
        float wingDeg = Mathf.Sin(flapTimer) * flapAngle * glideBlend;
        if (leftWing != null) leftWing.localRotation = Quaternion.Euler(0f, 0f, wingDeg);
        if (rightWing != null) rightWing.localRotation = Quaternion.Euler(0f, 0f, -wingDeg);
    }
}
