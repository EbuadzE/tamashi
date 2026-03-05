using UnityEngine;

public class MainCamera : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    [SerializeField] private Transform target;
    [SerializeField] private Vector3 offset = new Vector3(0f, 15f, -5f);
    //[SerializeField] private float followSpeed = 10f;

  private Vector3 velocity = Vector3.zero;

private Rigidbody targetRb;

void FixedUpdate()
{
    Follow();
}

void Follow()
{
    Vector3 desiredPosition = target.position + offset;
    transform.position = Vector3.SmoothDamp(
        transform.position,
        desiredPosition,
        ref velocity,
        0.1f
    );
}

}
