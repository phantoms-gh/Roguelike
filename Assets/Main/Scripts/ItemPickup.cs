using UnityEngine;

public class ItemPickup : MonoBehaviour
{
    void Start()
    {
        gameObject.tag = "Chest";

        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        if (sr == null) sr = gameObject.AddComponent<SpriteRenderer>();
        sr.sprite = CreateDiamondSprite(new Color(0.2f, 0.8f, 0.9f));
        sr.sortingOrder = 5;

        BoxCollider2D col = GetComponent<BoxCollider2D>();
        if (col == null) col = gameObject.AddComponent<BoxCollider2D>();
        col.isTrigger = true;
        col.size = new Vector2(1.2f, 1.2f);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        PlayerMovement pc = other.GetComponent<PlayerMovement>();
        if (pc != null)
        {
            ApplyRandomBuff(pc);
            Destroy(gameObject);
        }
    }

    void ApplyRandomBuff(PlayerMovement pc)
    {
        int r = Random.Range(0, 4);
        switch (r)
        {
            case 0: pc.moveSpeed += 1f; break;
            case 1: pc.fireRate = Mathf.Max(0.08f, pc.fireRate - 0.05f); break;
            case 2: pc.maxHealth += 20f; pc.currentHealth += 20f; break;
            case 3: pc.currentHealth = Mathf.Min(pc.currentHealth + 30f, pc.maxHealth); break;
        }
    }

    Sprite CreateDiamondSprite(Color color)
    {
        int size = 32;
        Texture2D tex = new Texture2D(size, size);
        Vector2 center = new Vector2(size / 2f, size / 2f);
        for (int x = 0; x < size; x++)
            for (int y = 0; y < size; y++)
            {
                float d = Mathf.Abs(x - center.x) + Mathf.Abs(y - center.y);
                if (d < 12f) tex.SetPixel(x, y, color);
                else if (d < 15f) tex.SetPixel(x, y, Color.black);
                else tex.SetPixel(x, y, Color.clear);
            }
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), size);
    }
}