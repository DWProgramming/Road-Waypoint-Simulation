using Unity.Hierarchy;
using UnityEngine;

public class RandomCar : MonoBehaviour
{
    public RoadWaypoint currentTarget;
    public float moveSpeed = 20f;
    public float turnSpeed = 360f;
    private RoadWaypoint previousWaypoint;
    void Start()
    {
        
    }

    void Update()
    {
        Vector3 targetPos = new Vector3(
            currentTarget.transform.position.x,
            transform.position.y,
            currentTarget.transform.position.z
        );

        Vector3 toTarget = targetPos - transform.position;

        float distance = toTarget.magnitude;

        if (distance <= 0)
        {
            RoadWaypoint next = currentTarget.GetNextRandomWaypoint();

            while (next == previousWaypoint)
            {
                next = currentTarget.GetNextRandomWaypoint();
            }

            previousWaypoint = currentTarget;
            currentTarget = next;
            //Debug.Log(currentTarget.gameObject.name);
            return;
        }

        Vector3 moveDir = toTarget / distance;

        Quaternion targetRot = Quaternion.LookRotation(moveDir, Vector3.up);
        transform.rotation = Quaternion.RotateTowards(
            transform.rotation, targetRot, turnSpeed * Time.deltaTime
            );

        transform.position = Vector3.MoveTowards(
            transform.position, targetPos, moveSpeed * Time.deltaTime
            );

    }
}
