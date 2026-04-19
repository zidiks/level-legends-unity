using UnityEngine;

public class SimpleFollowCamera : MonoBehaviour
{
    [SerializeField] private Transform target;
    [SerializeField] private string targetName = "Player";
    [SerializeField] private Vector3 offset = new Vector3(0f, 3f, -6f);
    [SerializeField] private Vector3 lookOffset = new Vector3(0f, 1.2f, 0f);
    [SerializeField] private float followLerpSpeed = 8f;

    private void LateUpdate()
    {
        TryResolveTarget();

        if (target == null)
        {
            return;
        }

        Vector3 desiredPosition = target.position + target.TransformDirection(offset);
        transform.position = Vector3.Lerp(
            transform.position,
            desiredPosition,
            1f - Mathf.Exp(-followLerpSpeed * Time.deltaTime));

        Vector3 lookPoint = target.position + lookOffset;
        transform.rotation = Quaternion.LookRotation(lookPoint - transform.position, Vector3.up);
    }

    private void TryResolveTarget()
    {
        if (target != null)
        {
            return;
        }

        GameObject namedTarget = GameObject.Find(targetName);
        if (namedTarget != null)
        {
            target = namedTarget.transform;
            return;
        }

        SimplePlayerController playerController = FindFirstObjectByType<SimplePlayerController>();
        if (playerController != null)
        {
            target = playerController.transform;
        }
    }
}
