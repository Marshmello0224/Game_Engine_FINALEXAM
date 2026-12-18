using UnityEngine;

public class Bullet : MonoBehaviour
{
    public float bulletSpeed;
    Rigidbody2D rb;
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        Transform playerTransform = GameObject.FindWithTag("Player").transform;
        rb.linearVelocity = transform.right * playerTransform.localScale.x * bulletSpeed;
    }
}