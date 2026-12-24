using UnityEngine;
using UnityEngine.InputSystem;

public class Generating : MonoBehaviour
{
    public static Generating Instance;

    public Transform player;
    public float roomSize = 14f;
    public float wallThickness = 1f;

    private int roomIndex = 0;
    private int enemiesAlive = 0;
    private bool waitingClear = false;
    private bool chestSpawned = false;

    private GameObject currentRoomRoot;
    private Vector2 exitPos;

    void Awake() { Instance = this; }

    void Start()
    {
        if (player == null)
        {
            GameObject p = GameObject.FindGameObjectWithTag("Player");
            if (p != null) player = p.transform;
        }
        GenerateRoom();
    }

    void GenerateRoom()
    {
        roomIndex++;
        if (currentRoomRoot != null) Destroy(currentRoomRoot);

        currentRoomRoot = new GameObject("Room_" + roomIndex);
        CreateFloorAndWalls();
        if (player != null) player.position = Vector3.zero;

        enemiesAlive = 2 + roomIndex;
        for (int i = 0; i < enemiesAlive; i++)
        {
            Vector2 pos = new Vector2(
                Random.Range(-roomSize / 2f + 2f, roomSize / 2f - 2f),
                Random.Range(-roomSize / 2f + 2f, roomSize / 2f - 2f)
            );
            GameObject enemy = new GameObject("Enemy");
            enemy.transform.position = pos;
            enemy.AddComponent<Enemy>();
        }

        waitingClear = true;
        chestSpawned = false;
        exitPos = new Vector2(0, -roomSize / 2f);
    }

    void CreateFloorAndWalls()
    {
        GameObject floor = new GameObject("Floor");
        floor.transform.parent = currentRoomRoot.transform;
        SpriteRenderer fsr = floor.AddComponent<SpriteRenderer>();
        fsr.sprite = CreateSquareSprite(new Color(0.18f, 0.18f, 0.22f));
        fsr.drawMode = SpriteDrawMode.Sliced;
        fsr.size = new Vector2(roomSize, roomSize);
        fsr.sortingOrder = 0;

        CreateWall(new Vector2(0, roomSize / 2f), new Vector2(roomSize + wallThickness, wallThickness));
        CreateWall(new Vector2(0, -roomSize / 2f), new Vector2(roomSize + wallThickness, wallThickness));
        CreateWall(new Vector2(-roomSize / 2f, 0), new Vector2(wallThickness, roomSize));
        CreateWall(new Vector2(roomSize / 2f, 0), new Vector2(wallThickness, roomSize));
    }

    void CreateWall(Vector2 pos, Vector2 size)
    {
        GameObject wall = new GameObject("Wall");
        wall.transform.parent = currentRoomRoot.transform;
        wall.transform.position = pos;
        wall.tag = "Wall";

        BoxCollider2D col = wall.AddComponent<BoxCollider2D>();
        col.size = size;

        SpriteRenderer sr = wall.AddComponent<SpriteRenderer>();
        sr.sprite = CreateSquareSprite(new Color(0.08f, 0.08f, 0.1f));
        sr.drawMode = SpriteDrawMode.Sliced;
        sr.size = size;
        sr.sortingOrder = 1;
    }

    Sprite CreateSquareSprite(Color color)
    {
        Texture2D tex = new Texture2D(2, 2);
        for (int x = 0; x < 2; x++)
            for (int y = 0; y < 2; y++)
                tex.SetPixel(x, y, color);
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, 2, 2), new Vector2(0.5f, 0.5f), 2);
    }

    void Update()
    {
        if (Time.timeScale == 0f)
        {
            if (Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame)
            {
                SaveMeta();
                Time.timeScale = 1f;
                UnityEngine.SceneManagement.SceneManager.LoadScene(
                    UnityEngine.SceneManagement.SceneManager.GetActiveScene().buildIndex);
            }
            return;
        }

        if (waitingClear && enemiesAlive <= 0)
        {
            waitingClear = false;
            SpawnChest();
        }

        if (chestSpawned && GameObject.FindGameObjectWithTag("Chest") == null)
            SpawnExit();
    }

    public void OnEnemyKilled() { enemiesAlive--; }

    void SpawnChest()
    {
        if (chestSpawned) return;
        chestSpawned = true;

        GameObject chest = new GameObject("Chest");
        chest.transform.position = new Vector2(Random.Range(-4f, 4f), Random.Range(-4f, 4f));
        chest.AddComponent<ItemPickup>();
    }

    void SpawnExit()
    {
        if (GameObject.FindGameObjectWithTag("Exit") != null) return;

        GameObject exit = new GameObject("Exit");
        exit.transform.position = exitPos;
        exit.tag = "Exit";

        BoxCollider2D col = exit.AddComponent<BoxCollider2D>();
        col.isTrigger = true;
        col.size = new Vector2(3f, 1f);

        SpriteRenderer sr = exit.AddComponent<SpriteRenderer>();
        sr.sprite = CreateSquareSprite(new Color(0.2f, 0.9f, 0.3f));
        sr.drawMode = SpriteDrawMode.Sliced;
        sr.size = new Vector2(3f, 0.6f);
        sr.sortingOrder = 2;

        exit.AddComponent<ExitScript>();
    }

    public void OnExitEntered() => GenerateRoom();

    public void OnPlayerDied()
    {
        Time.timeScale = 0f;
        Debug.Log("Game Over");
    }

    void SaveMeta()
    {
        int souls = PlayerPrefs.GetInt("Souls", 0) + roomIndex;
        PlayerPrefs.SetInt("Souls", souls);
        PlayerPrefs.Save();
    }
}