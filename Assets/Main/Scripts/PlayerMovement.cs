using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    public float moveSpeed = 6f;
    public float fireRate = 0.25f;
    public float maxHealth = 100f;
    public float currentHealth;

    private float fireTimer;

    void Start()
    {
        currentHealth = maxHealth;
        gameObject.tag = "Player";

        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        if (sr == null) sr = gameObject.AddComponent<SpriteRenderer>();
        sr.sprite = CreateCircleSprite(Color.white);
        sr.sortingOrder = 10;

        if (GetComponent<CircleCollider2D>() == null)
            gameObject.AddComponent<CircleCollider2D>();
    }

    void Update()
    {
        if (Time.timeScale == 0f || Mouse.current == null) return;

        Vector2 input = Vector2.zero;
        if (Keyboard.current.wKey.isPressed) input.y += 1;
        if (Keyboard.current.sKey.isPressed) input.y -= 1;
        if (Keyboard.current.dKey.isPressed) input.x += 1;
        if (Keyboard.current.aKey.isPressed) input.x -= 1;

        transform.position += (Vector3)input.normalized * moveSpeed * Time.deltaTime;

        Vector3 mouseWorld = Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue());
        Vector2 dir = mouseWorld - transform.position;
        if (dir.sqrMagnitude > 0.01f)
            transform.rotation = Quaternion.Euler(0, 0, Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg);

        fireTimer -= Time.deltaTime;
        if (Mouse.current.leftButton.isPressed && fireTimer <= 0f)
        {
            fireTimer = fireRate;
            Shoot(dir.normalized);
        }
    }

    void Shoot(Vector2 dir)
    {
        GameObject bullet = new GameObject("Bullet");
        bullet.transform.position = transform.position + (Vector3)dir * 0.6f;
        bullet.transform.rotation = Quaternion.Euler(0, 0, Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg);

        SpriteRenderer bsr = bullet.AddComponent<SpriteRenderer>();
        bsr.sprite = CreateCircleSprite(new Color(1f, 0.9f, 0.3f));
        bsr.sortingOrder = 20;

        CircleCollider2D col = bullet.AddComponent<CircleCollider2D>();
        col.isTrigger = true;
        col.radius = 0.15f;

        Rigidbody2D rb = bullet.AddComponent<Rigidbody2D>();
        rb.gravityScale = 0f;

        Projectile b = bullet.AddComponent<Projectile>();
        b.direction = dir;
        b.damage = 20f;
    }

    public void TakeDamage(float amount)
    {
        currentHealth -= amount;
        if (currentHealth <= 0f)
        {
            currentHealth = 0f;
            Generating.Instance.OnPlayerDied();
        }
    }

    public static Sprite CreateCircleSprite(Color color, int size = 32)
    {
        Texture2D tex = new Texture2D(size, size);
        Vector2 center = new Vector2(size / 2f, size / 2f);
        for (int x = 0; x < size; x++)
            for (int y = 0; y < size; y++)
            {
                float d = Vector2.Distance(new Vector2(x, y), center);
                if (d < size / 2f - 2f) tex.SetPixel(x, y, color);
                else if (d < size / 2f) tex.SetPixel(x, y, Color.black);
                else tex.SetPixel(x, y, Color.clear);
            }
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), size);
    }
}