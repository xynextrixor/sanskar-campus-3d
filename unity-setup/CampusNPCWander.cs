using UnityEngine;

/// <summary>
/// Makes campus NPC students stroll naturally between random waypoints in their zone!
/// </summary>
public class CampusNPCWander : MonoBehaviour
{
    public Vector3 homeCenter;
    public float wanderRadius = 18f;
    public float walkSpeed = 2.4f;

    private Vector3 target;
    private float waitTimer = 0f;
    private Animator anim;

    void Start()
    {
        if (homeCenter == Vector3.zero) homeCenter = transform.position;
        anim = GetComponentInChildren<Animator>();
        if (anim != null)
        {
            anim.applyRootMotion = false;
            anim.cullingMode = AnimatorCullingMode.AlwaysAnimate;
        }
        PickNextTarget();
    }

    void Update()
    {
        if (waitTimer > 0f)
        {
            waitTimer -= Time.deltaTime;
            SetAnimSpeed(0f);
            if (waitTimer <= 0f) PickNextTarget();
            return;
        }

        Vector3 flatPos = new Vector3(transform.position.x, 0f, transform.position.z);
        Vector3 flatTarget = new Vector3(target.x, 0f, target.z);
        Vector3 diff = flatTarget - flatPos;
        float dist = diff.magnitude;

        if (dist < 0.7f)
        {
            waitTimer = Random.Range(1.2f, 3.8f);
            SetAnimSpeed(0f);
            return;
        }

        Vector3 dir = diff.normalized;
        transform.position += dir * (walkSpeed * Time.deltaTime);
        transform.position = new Vector3(transform.position.x, 0f, transform.position.z);

        Quaternion targetRot = Quaternion.LookRotation(dir, Vector3.up);
        transform.rotation = Quaternion.Slerp(transform.rotation, targetRot, Time.deltaTime * 6f);
        SetAnimSpeed(2.2f);
    }

    private void PickNextTarget()
    {
        Vector2 r = Random.insideUnitCircle * wanderRadius;
        target = new Vector3(homeCenter.x + r.x, 0f, homeCenter.z + r.y);
    }

    private void SetAnimSpeed(float s)
    {
        if (anim == null || anim.runtimeAnimatorController == null) return;
        foreach (AnimatorControllerParameter p in anim.parameters)
        {
            if (p.type == AnimatorControllerParameterType.Float &&
                (p.name == "Speed" || p.name == "speed" || p.name == "MoveSpeed" || p.name == "Forward"))
            {
                anim.SetFloat(p.name, s);
            }
            else if (p.type == AnimatorControllerParameterType.Float && p.name == "MotionSpeed")
            {
                anim.SetFloat(p.name, 1f);
            }
            else if (p.type == AnimatorControllerParameterType.Bool && p.name == "Grounded")
            {
                anim.SetBool(p.name, true);
            }
            else if (p.type == AnimatorControllerParameterType.Bool &&
                     (p.name == "IsWalking" || p.name == "isWalking" || p.name == "Walk" || p.name == "isMoving"))
            {
                anim.SetBool(p.name, s > 0.1f);
            }
        }
    }
}
