using UnityEngine;

/// <summary>
/// Moves a car or college bus smoothly along a campus road segment or N.H. 24 highway lane.
/// </summary>
public class CampusRoadVehicle : MonoBehaviour
{
    public Vector3 pointA;
    public Vector3 pointB;
    public float speed = 10f;
    public bool loopWrap = false; // true for N.H. 24 highway one-way wrap, false for ping-pong on campus roads

    private Vector3 target;

    void Start()
    {
        target = pointB;
    }

    void Update()
    {
        Vector3 dir = target - transform.position;
        dir.y = 0f;
        float dist = dir.magnitude;

        if (dist < 0.6f)
        {
            if (loopWrap)
            {
                transform.position = pointA;
                target = pointB;
            }
            else
            {
                target = (target == pointB) ? pointA : pointB;
            }
            return;
        }

        Vector3 step = dir.normalized * (speed * Time.deltaTime);
        if (step.magnitude > dist) step = dir;
        transform.position += step;

        if (dir.sqrMagnitude > 0.001f)
        {
            Quaternion look = Quaternion.LookRotation(dir.normalized, Vector3.up);
            transform.rotation = Quaternion.Slerp(transform.rotation, look, Time.deltaTime * 10f);
        }
    }
}
