using UnityEngine;

public class CameraCollision : MonoBehaviour
{
    [Header("Refs")]
    [SerializeField] private Transform target;
    [SerializeField] private LayerMask collisionMask;

    [Header("Distancias")]
    [SerializeField] private float minDistance = 0.5f;
    [SerializeField] private float maxDistance = 3f;
    [SerializeField] private float smooth = 10f;

    private Vector3 localDir;
    private float currentDistance;

    void Start()
    {
        Vector3 localOffset = transform.localPosition;
        float dist = localOffset.magnitude;
        if (dist <= 0.001f) dist = maxDistance > 0 ? maxDistance : 3f;

        localDir = localOffset.normalized;
        currentDistance = dist;

        if (maxDistance <= 0f) maxDistance = dist;
    }

    void LateUpdate()
    {
        if (!target) return;

        Vector3 targetPos = target.position;
        Vector3 desiredWorldPos = target.TransformPoint(localDir * maxDistance);
        Vector3 dir = (desiredWorldPos - targetPos).normalized;

        float desiredDistance = maxDistance;
        float targetDistance = desiredDistance;

        if (Physics.SphereCast(targetPos, 0.2f, dir, out RaycastHit hit, desiredDistance, collisionMask))
        {
            targetDistance = Mathf.Clamp(hit.distance, minDistance, desiredDistance);
        }

        currentDistance = Mathf.Lerp(currentDistance, targetDistance, smooth * Time.deltaTime);
        transform.localPosition = localDir * currentDistance;
    }
}


