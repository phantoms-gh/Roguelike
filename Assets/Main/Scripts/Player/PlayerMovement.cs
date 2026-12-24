using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class PlayerMovement : MonoBehaviour
{
    public float moveSpeed = 6f;
    public float fireRate = 0.35f;
    public float maxHealth = 100f;
    public float currentHealth;

    public TMP_Text hpText;
    public TMP_Text buffsText;

    private float fireTimer;
    private Rigidbody2D rb;
    private SpriteRenderer sr;
    private Color baseColor = Color.white;
    private float damageFlashTimer = 0f;

    void Start()
    {
        maxHealth += PlayerPrefs.GetFloat("Buff_Health", 0f);
        moveSpeed += PlayerPrefs.GetFloat("Buff_Speed", 0f);
        fireRate = Mathf.Max(0.12f, fireRate - PlayerPrefs.GetFloat("Buff_FireRate", 0f));

        currentHealth = maxHealth;
        gameObject.tag = "Player";

        sr = GetComponent<SpriteRenderer>();
        if (sr == null) sr = gameObject.AddComponent<SpriteRenderer>();
        sr.sprite = CreateCircleSprite(baseColor);
        sr.sortingOrder = 10;

        CircleCollider2D col = GetComponent<CircleCollider2D>();
        if (col == null) col = gameObject.AddComponent<CircleCollider2D>();
        col.isTrigger = false;
        col.radius = 0.4f;

        rb = GetComponent<Rigidbody2D>();
        if (rb == null) rb = gameObject.AddComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Dynamic;
        rb.gravityScale = 0f;
        rb.freezeRotation = true;
        rb.mass = 100f;

        UpdateUI();
    }

    void Update()
    {
        if (damageFlashTimer > 0f)
        {
            damageFlashTimer -= Time.deltaTime;
            sr.color = Color.Lerp(baseColor, Color.red, damageFlashTimer / 0.15f);
        }

        if (Time.timeScale == 0f || Mouse.current == null) return;

        Vector3 mouseWorld = Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue());
        Vector2 dir = mouseWorld - transform.position;
        if (dir.sqrMagnitude > 0.01f)
            transform.rotation = Quaternion.Euler(0, 0, Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg);

        fireTimer -= Time.deltaTime;
        if (Mouse.current.leftButton.isPressed && fireTimer <= 0f)
        {
            fireTimer = Mathf.Max(0.12f, fireRate);
            Shoot(dir.normalized);
        }
    }

    void FixedUpdate()
    {
        if (Time.timeScale == 0f || Keyboard.current == null) return;

        Vector2 input = Vector2.zero;
        if (Keyboard.current.wKey.isPressed) input.y += 1;
        if (Keyboard.current.sKey.isPressed) input.y -= 1;
        if (Keyboard.current.dKey.isPressed) input.x += 1;
        if (Keyboard.current.aKey.isPressed) input.x -= 1;

        rb.MovePosition(rb.position + input.normalized * moveSpeed * Time.fixedDeltaTime);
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

        Rigidbody2D brb = bullet.AddComponent<Rigidbody2D>();
        brb.gravityScale = 0f;

        Projectile b = bullet.AddComponent<Projectile>();
        b.direction = dir;
        b.damage = 20f;
    }

    public void TakeDamage(float amount)
    {
        currentHealth -= amount;
        UpdateUI();

        if (currentHealth <= 0f)
        {
            currentHealth = 0f;
            damageFlashTimer = 0f;
            sr.color = baseColor;
            SaveBuffs();
            Generating.Instance.OnPlayerDied();
        }
    }

    public void FlashDamage()
    {
        damageFlashTimer = 0.15f;
        sr.color = Color.red;
    }

    public void SaveBuffs()
    {
        PlayerPrefs.SetFloat("Buff_Health", maxHealth - 100f);
        PlayerPrefs.SetFloat("Buff_Speed", moveSpeed - 6f);
        PlayerPrefs.SetFloat("Buff_FireRate", Mathf.Min(0.35f - fireRate, 0.23f));
        PlayerPrefs.Save();
        UpdateUI();
    }

    public void ResetBuffs()
    {
        moveSpeed = 6f;
        fireRate = 0.35f;
        maxHealth = 100f;

        if (currentHealth > maxHealth)
            currentHealth = maxHealth;

        PlayerPrefs.DeleteKey("Buff_Health");
        PlayerPrefs.DeleteKey("Buff_Speed");
        PlayerPrefs.DeleteKey("Buff_FireRate");
        PlayerPrefs.Save();

        UpdateUI();
    }

    public void UpdateUI()
    {
        if (hpText != null)
            hpText.text = "HP: " + Mathf.CeilToInt(currentHealth) + " / " + Mathf.CeilToInt(maxHealth);

        if (buffsText != null)
        {
            float dmgBuff = (0.35f - fireRate) / 0.35f;
            float spdBuff = (moveSpeed - 6f) / 6f;
            float hpBuff = (maxHealth - 100f) / 100f;
            buffsText.text = string.Format("Damage: +{0:0}% | Speed: +{1:0}% | Health: +{2:0}%",
                dmgBuff * 100f, spdBuff * 100f, hpBuff * 100f);
        }
    }

    void OnGUI()
    {
        if (damageFlashTimer > 0f && (Generating.Instance == null || !Generating.Instance.IsGameOver))
        {
            float alpha = Mathf.Clamp01(damageFlashTimer / 0.15f) * 0.45f;
            GUI.color = new Color(1f, 0f, 0f, alpha);
            GUI.DrawTexture(new Rect(0, 0, Screen.width, Screen.height), Texture2D.whiteTexture);
            GUI.color = Color.white;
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