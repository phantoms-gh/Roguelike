using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public enum Rarity { Common, Rare, Legendary }
public enum ItemType { Damage, Speed, Health, Heal }

[System.Serializable]
public class ItemData
{
    public ItemType type;
    public Rarity rarity;
    public float value;
}

public class ChestsAndItems : MonoBehaviour
{
    public float interactRange = 2f;
    private bool opened = false;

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

    void Update()
    {
        if (opened || Time.timeScale == 0f) return;

        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player == null) return;

        float dist = Vector2.Distance(player.transform.position, transform.position);
        if (dist <= interactRange && Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame)
        {
            OpenChest(player);
        }
    }

    void OpenChest(GameObject player)
    {
        opened = true;
        List<ItemData> items = GenerateItems(3);
        ItemSelectUI.Instance.Show(items, player);
        Destroy(gameObject);
    }

    List<ItemData> GenerateItems(int count)
    {
        List<ItemData> list = new List<ItemData>();
        for (int i = 0; i < count; i++)
        {
            int roll = Random.Range(0, 100);
            Rarity rarity;
            if (roll < 60) rarity = Rarity.Common;
            else if (roll < 90) rarity = Rarity.Rare;
            else rarity = Rarity.Legendary;

            ItemType type = (ItemType)Random.Range(0, 4);
            float value = rarity == Rarity.Common ? 1f : rarity == Rarity.Rare ? 2f : 3.5f;

            list.Add(new ItemData { type = type, rarity = rarity, value = value });
        }
        return list;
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