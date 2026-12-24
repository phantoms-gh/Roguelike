using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class ItemSelectUI : MonoBehaviour
{
    public static ItemSelectUI Instance;

    private List<ItemData> currentItems;
    private GameObject currentPlayer;
    private bool active = false;

    void Awake() { Instance = this; }

    public void Show(List<ItemData> items, GameObject player)
    {
        currentItems = items;
        currentPlayer = player;
        active = true;
        Time.timeScale = 0f;
    }

    void Update()
    {
        if (!active) return;

        if (Keyboard.current.digit1Key.wasPressedThisFrame) Select(0);
        if (Keyboard.current.digit2Key.wasPressedThisFrame) Select(1);
        if (Keyboard.current.digit3Key.wasPressedThisFrame) Select(2);
    }

    void Select(int index)
    {
        if (index < 0 || index >= currentItems.Count) return;

        ItemData item = currentItems[index];
        PlayerMovement pm = currentPlayer.GetComponent<PlayerMovement>();

        if (pm != null)
        {
            switch (item.type)
            {
                case ItemType.Damage:
                    pm.fireRate = Mathf.Max(0.12f, pm.fireRate - 0.05f * item.value);
                    break;
                case ItemType.Speed:
                    pm.moveSpeed += item.value;
                    break;
                case ItemType.Health:
                    pm.maxHealth += 10f * item.value;
                    pm.currentHealth += 10f * item.value;
                    break;
                case ItemType.Heal:
                    pm.currentHealth = Mathf.Min(pm.currentHealth + 25f * item.value, pm.maxHealth);
                    break;
            }
            pm.SaveBuffs();
        }

        active = false;
        Time.timeScale = 1f;
    }

    void OnGUI()
    {
        if (!active) return;

        int w = 180;
        int h = 120;
        int startX = Screen.width / 2 - (w * 3) / 2;
        int y = Screen.height / 2 - h / 2;

        for (int i = 0; i < currentItems.Count; i++)
        {
            Rect r = new Rect(startX + i * w, y, w - 10, h);

            Color old = GUI.color;
            GUI.color = new Color(0f, 0f, 0f, 0.8f);
            GUI.DrawTexture(r, Texture2D.whiteTexture);
            GUI.color = old;

            ItemData item = currentItems[i];

            string typeName;
            switch (item.type)
            {
                case ItemType.Damage: typeName = "Урон"; break;
                case ItemType.Speed: typeName = "Скорость"; break;
                case ItemType.Health: typeName = "Макс. HP"; break;
                case ItemType.Heal: typeName = "Лечение"; break;
                default: typeName = item.type.ToString(); break;
            }

            string rarityName;
            switch (item.rarity)
            {
                case Rarity.Common: rarityName = "Обычное"; break;
                case Rarity.Rare: rarityName = "Редкое"; break;
                case Rarity.Legendary: rarityName = "Легендарное"; break;
                default: rarityName = item.rarity.ToString(); break;
            }

            string label = "[" + (i + 1) + "] " + typeName + "\n" + rarityName;

            GUIStyle style = new GUIStyle(GUI.skin.label);
            style.alignment = TextAnchor.MiddleCenter;
            style.fontSize = 18;
            style.normal.textColor = GetColor(item.rarity);
            style.hover = style.normal;
            style.active = style.normal;

            GUI.Label(r, label, style);
        }
    }

    Color GetColor(Rarity rarity)
    {
        switch (rarity)
        {
            case Rarity.Common: return Color.white;
            case Rarity.Rare: return new Color(0.3f, 0.6f, 1f);
            case Rarity.Legendary: return new Color(1f, 0.6f, 0.1f);
        }
        return Color.white;
    }
}