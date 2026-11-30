using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class Bullet : MonoBehaviour
{
    public float speed = 15f;
    public float lifeTime = 3f;
    public int damage = 25;

    private Rigidbody rb;
    private bool launched;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    private void Start()
    {
        // Enemy ले Launch नबोलाएको अवस्थामा
        if (!launched)
        {
            Launch(transform.forward, speed);
        }
    }

    public void Launch(Vector3 direction, float launchSpeed)
    {
        if (launched)
            return;

        launched = true;

        rb.isKinematic = false;
        rb.useGravity = false;
        rb.collisionDetectionMode =
            CollisionDetectionMode.ContinuousDynamic;

        rb.linearVelocity = direction.normalized * launchSpeed;

        Destroy(gameObject, lifeTime);
    }

    private void OnCollisionEnter(Collision collision)
    {
        Destroy(gameObject);
    }
}