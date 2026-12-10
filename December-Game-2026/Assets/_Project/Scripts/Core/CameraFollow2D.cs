using UnityEngine;

public class CameraFollow2D : MonoBehaviour
{
    public Transform target;
    public Vector2 offset = new Vector2(4f, 1f);
    [Tooltip("Large # = harsh follow, small # = softer.")]
    public float smoothSpeed = 6f;

    private Rigidbody2D _targetRb;

    private void Start()
    {
        if (target != null) _targetRb = target.GetComponent<Rigidbody2D>();
    }

    private void LateUpdate()
    {
        if (target == null) return;

        float lead = _targetRb != null && smoothSpeed > 0f
            ? _targetRb.velocity.x / smoothSpeed
            : 0f;

        Vector3 desired = new Vector3(
            target.position.x + offset.x + lead,
            target.position.y + offset.y,
            transform.position.z);

        if (smoothSpeed <= 0f)
        {
            transform.position = desired;
            return;
        }

        float t = 1f - Mathf.Exp(-smoothSpeed * Time.deltaTime);
        transform.position = Vector3.Lerp(transform.position, desired, t);
    }
}