using UnityEngine;

public class Projectile : MonoBehaviour
{
    public Vector2 direction;
    public float speed = 18f;
    public float damage = 20f;
    public float lifetime = 2f;

    void Start() { Destroy(gameObject, lifetime); }

    void Update()
    {
        transform.position += (Vector3)direction * speed * Time.deltaTime;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        Enemy e = other.GetComponent<Enemy>();
        if (e != null)
        {
            e.TakeDamage(damage);
            Destroy(gameObject);
            return;
        }
        if (other.CompareTag("Wall"))
            Destroy(gameObject);
    }
}