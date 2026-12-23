using UnityEngine;

/// <summary>
/// Lightweight procedural arm/leg swing animation for built-in stylized student characters.
/// Automatically animates based on horizontal movement speed each frame.
/// </summary>
public class CampusProceduralLimbs : MonoBehaviour
{
    public Transform leftArm;
    public Transform rightArm;
    public Transform leftLeg;
    public Transform rightLeg;
    public float swingSpeed = 8f;
    public float maxSwingAngle = 38f;

    private Vector3 lastPos;
    private float phase = 0f;

    void Start()
    {
        lastPos = transform.position;
    }

    void Update()
    {
        Vector3 delta = transform.position - lastPos;
        delta.y = 0f;
        float speed = Time.deltaTime > 0.0001f ? delta.magnitude / Time.deltaTime : 0f;
        lastPos = transform.position;

        if (speed > 0.25f)
        {
            phase += Time.deltaTime * swingSpeed * Mathf.Clamp(speed / 4.5f, 0.6f, 1.8f);
            float angle = Mathf.Sin(phase) * maxSwingAngle * Mathf.Clamp01(speed / 3.5f);
            SetLimbAngles(angle);
        }
        else
        {
            phase = 0f;
            SmoothReset();
        }
    }

    private void SetLimbAngles(float angle)
    {
        if (leftLeg != null) leftLeg.localRotation = Quaternion.Euler(angle, 0f, 0f);
        if (rightLeg != null) rightLeg.localRotation = Quaternion.Euler(-angle, 0f, 0f);
        if (leftArm != null) leftArm.localRotation = Quaternion.Euler(-angle * 0.8f, 0f, 0f);
        if (rightArm != null) rightArm.localRotation = Quaternion.Euler(angle * 0.8f, 0f, 0f);
    }

    private void SmoothReset()
    {
        float t = Time.deltaTime * 10f;
        if (leftLeg != null) leftLeg.localRotation = Quaternion.Slerp(leftLeg.localRotation, Quaternion.identity, t);
        if (rightLeg != null) rightLeg.localRotation = Quaternion.Slerp(rightLeg.localRotation, Quaternion.identity, t);
        if (leftArm != null) leftArm.localRotation = Quaternion.Slerp(leftArm.localRotation, Quaternion.identity, t);
        if (rightArm != null) rightArm.localRotation = Quaternion.Slerp(rightArm.localRotation, Quaternion.identity, t);
    }
}
