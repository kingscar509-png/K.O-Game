using UnityEngine;

/// <summary>Caméra simple de suivi pour le premier prototype de K.O.</summary>
public class ThirdPersonCameraFollow : MonoBehaviour
{
    [SerializeField] private Transform target;
    [SerializeField] private Vector3 offset = new Vector3(0f, 3.2f, -5.2f);
    [SerializeField] private float followSmoothness = 10f;
    [SerializeField] private float lookHeight = 1.4f;

    private void LateUpdate()
    {
        if (target == null) return;

        Vector3 desiredPosition = target.position + target.rotation * offset;
        transform.position = Vector3.Lerp(transform.position, desiredPosition,
            followSmoothness * Time.deltaTime);

        Vector3 lookPoint = target.position + Vector3.up * lookHeight;
        Quaternion desiredRotation = Quaternion.LookRotation(lookPoint - transform.position);
        transform.rotation = Quaternion.Slerp(transform.rotation, desiredRotation,
            followSmoothness * Time.deltaTime);
    }

    public void SetTarget(Transform newTarget) => target = newTarget;
}
