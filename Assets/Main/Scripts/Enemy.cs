using UnityEngine;

public class Enemy : MonoBehaviour
{
    public float moveSpeed = 2.5f;
    public float maxHealth = 50f;
    public float damage = 15f;
    public float attackCooldown = 1f;
    public float stopDistance = 1.1f;

    private float health;
    private float lastAttack;
    private Transform player;

    void Start()
    {
        health = maxHealth;
        gameObject.tag = "Enemy";

        GameObject p = GameObject.FindGameObjectWithTag("Player");
        if (p != null) player = p.transform;

        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        if (sr == null) sr = gameObject.AddComponent<SpriteRenderer>();
        sr.sprite = PlayerMovement.CreateCircleSprite(new Color(0.85f, 0.2f, 0.2f));
        sr.sortingOrder = 15;

        if (GetComponent<CircleCollider2D>() == null)
            gameObject.AddComponent<CircleCollider2D>().radius = 0.5f;

        if (GetComponent<Rigidbody2D>() == null)
        {
            Rigidbody2D rb = gameObject.AddComponent<Rigidbody2D>();
            rb.gravityScale = 0f;
            rb.freezeRotation = true;
        }
    }

    void Update()
    {
        if (player == null || Time.timeScale == 0f) return;

        Vector2 dir = player.position - transform.position;
        float dist = dir.magnitude;

        if (dist > stopDistance)
            transform.position += (Vector3)dir.normalized * moveSpeed * Time.deltaTime;
        else if (Time.time - lastAttack >= attackCooldown)
        {
            PlayerMovement pm = player.GetComponent<PlayerMovement>();
            if (pm != null) pm.TakeDamage(damage);
            lastAttack = Time.time;
        }
    }

    public void TakeDamage(float amount)
    {
        health -= amount;
        if (health <= 0f)
        {
            Generating.Instance.OnEnemyKilled();
            Destroy(gameObject);
        }
    }
}