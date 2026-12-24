using UnityEngine;

/// <summary>
/// Controls a campus security guard at the Main Entry Gate:
/// either stands post with subtle look-around or patrols a short beat across the gate entrance.
/// </summary>
public class CampusSecurityGuard : MonoBehaviour
{
    public bool isPatrol = false;
    public Vector3 patrolStart;
    public Vector3 patrolEnd;
    public float patrolSpeed = 1.25f;

    private Animator anim;
    private Vector3 targetPos;
    private float waitTimer = 0f;
    private Quaternion basePostRotation;
    private float lookPhase;

    void Start()
    {
        anim = GetComponentInChildren<Animator>(true);
        if (anim != null) anim.applyRootMotion = false;
        basePostRotation = transform.rotation;
        lookPhase = Random.Range(0f, Mathf.PI * 2f);
        targetPos = patrolEnd;
    }

    void Update()
    {
        if (!isPatrol)
        {
            // Standing guard: subtle attentive head/body scan
            float yaw = Mathf.Sin(Time.time * 0.7f + lookPhase) * 14f;
            transform.rotation = basePostRotation * Quaternion.Euler(0f, yaw, 0f);
            SetAnimSpeed(0f);
            return;
        }

        if (waitTimer > 0f)
        {
            waitTimer -= Time.deltaTime;
            SetAnimSpeed(0f);
            return;
        }

        Vector3 flatPos = new Vector3(transform.position.x, 0f, transform.position.z);
        Vector3 flatTarget = new Vector3(targetPos.x, 0f, targetPos.z);
        Vector3 toTarget = flatTarget - flatPos;
        float dist = toTarget.magnitude;

        if (dist < 0.2f)
        {
            targetPos = (Vector3.Distance(targetPos, patrolEnd) < 0.5f) ? patrolStart : patrolEnd;
            waitTimer = 2.2f;
            SetAnimSpeed(0f);
            return;
        }

        Vector3 dir = toTarget / dist;
        transform.position += dir * (patrolSpeed * Time.deltaTime);
        Vector3 pos = transform.position;
        pos.y = patrolStart.y;
        transform.position = pos;

        Quaternion lookRot = Quaternion.LookRotation(dir, Vector3.up);
        transform.rotation = Quaternion.Slerp(transform.rotation, lookRot, Time.deltaTime * 6f);
        SetAnimSpeed(0.45f);
    }

    private void SetAnimSpeed(float spd)
    {
        if (anim == null || anim.runtimeAnimatorController == null) return;
        foreach (AnimatorControllerParameter p in anim.parameters)
        {
            if (p.name == "Speed" && p.type == AnimatorControllerParameterType.Float)
            {
                anim.SetFloat("Speed", spd);
                return;
            }
        }
    }
}
