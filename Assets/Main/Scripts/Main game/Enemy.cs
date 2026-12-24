using UnityEngine;

public class Enemy : MonoBehaviour
{
    public float moveSpeed = 2.5f;
    public float maxHealth = 50f;
    public float damage = 15f;
    public float attackCooldown = 1f;
    public float stopDistance = 1.1f;
    public float aggroRange = 15f;

    private float health;
    private float lastAttack;
    private Transform player;
    private SpriteRenderer sr;
    private Rigidbody2D rb;
    private Color baseColor = new Color(0.85f, 0.2f, 0.2f);
    private float hitFlashTimer = 0f;

    void Start()
    {
        health = maxHealth;
        gameObject.tag = "Enemy";

        GameObject p = GameObject.FindGameObjectWithTag("Player");
        if (p != null) player = p.transform;

        sr = GetComponent<SpriteRenderer>();
        if (sr == null) sr = gameObject.AddComponent<SpriteRenderer>();
        sr.sprite = PlayerMovement.CreateCircleSprite(baseColor);
        sr.sortingOrder = 15;

        CircleCollider2D col = GetComponent<CircleCollider2D>();
        if (col == null) col = gameObject.AddComponent<CircleCollider2D>();
        col.isTrigger = false;
        col.radius = 0.45f;

        rb = GetComponent<Rigidbody2D>();
        if (rb == null) rb = gameObject.AddComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Dynamic;
        rb.gravityScale = 0f;
        rb.freezeRotation = true;
        rb.linearDamping = 0f;
        rb.angularDamping = 0f;
        rb.mass = 10f;
    }

    void Update()
    {
        if (hitFlashTimer > 0f)
        {
            hitFlashTimer -= Time.deltaTime;
            sr.color = Color.Lerp(Color.white, baseColor, 1f - hitFlashTimer / 0.15f);
        }
    }

    void FixedUpdate()
    {
        if (player == null || Time.timeScale == 0f)
        {
            rb.linearVelocity = Vector2.zero;
            return;
        }

        Vector2 dir = player.position - transform.position;
        float dist = dir.magnitude;

        if (dist > aggroRange)
        {
            rb.linearVelocity = Vector2.zero;
            return;
        }

        if (dist > stopDistance)
        {
            rb.linearVelocity = dir.normalized * moveSpeed;
        }
        else
        {
            rb.linearVelocity = Vector2.zero;

            if (Time.time - lastAttack >= attackCooldown)
            {
                PlayerMovement pm = player.GetComponent<PlayerMovement>();
                if (pm != null)
                {
                    pm.TakeDamage(damage);
                    pm.FlashDamage();
                }

                hitFlashTimer = 0.15f;
                sr.color = Color.white;

                lastAttack = Time.time;
            }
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