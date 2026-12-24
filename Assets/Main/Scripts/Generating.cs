using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class Generating : MonoBehaviour
{
    public static Generating Instance;

    public Transform player;
    public float cellSize = 4f;
    public float wallThickness = 0.5f;
    public int cellsCount = 8;
    public int gridLimit = 2;

    private int roomIndex = 0;
    private int enemiesAlive = 0;
    private bool waitingClear = false;
    private bool chestSpawned = false;
    private bool gameOver = false;

    private GameObject currentRoomRoot;
    private Vector2 exitPos;
    private HashSet<Vector2Int> roomCells;

    private readonly Vector2Int[] dirs = { Vector2Int.up, Vector2Int.down, Vector2Int.left, Vector2Int.right };

    void Awake() { Instance = this; }

    void Start()
    {
        Random.InitState(System.DateTime.Now.Millisecond);

        foreach (GameObject obj in FindObjectsByType<GameObject>(FindObjectsInactive.Include))
        {
            if (obj.name.StartsWith("Room_") || obj.tag == "Enemy" || obj.tag == "Chest" || obj.tag == "Exit")
                Destroy(obj);
        }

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

        roomCells = GenerateCells();
        BuildRoom(roomCells);

        Vector2 startPos = CellToWorld(Vector2Int.zero);
        if (player != null) player.position = startPos;

        Vector2Int farCell = GetFarthestCell(roomCells, Vector2Int.zero);
        exitPos = GetExitPosition(farCell, roomCells);

        enemiesAlive = 2 + roomIndex;
        List<Vector2Int> cellsList = new List<Vector2Int>(roomCells);
        for (int i = 0; i < enemiesAlive; i++)
        {
            Vector2Int c = cellsList[Random.Range(0, cellsList.Count)];
            if (c == Vector2Int.zero || c == farCell) { i--; continue; }
            GameObject enemy = new GameObject("Enemy");
            enemy.transform.position = CellToWorld(c) + new Vector2(Random.Range(-1f, 1f), Random.Range(-1f, 1f));
            enemy.AddComponent<Enemy>();
        }

        waitingClear = true;
        chestSpawned = false;
    }

    HashSet<Vector2Int> GenerateCells()
    {
        HashSet<Vector2Int> cells = new HashSet<Vector2Int>();
        Vector2Int current = Vector2Int.zero;
        cells.Add(current);
        int safety = 0;

        while (cells.Count < cellsCount && safety < 500)
        {
            safety++;
            Vector2Int next = current + dirs[Random.Range(0, dirs.Length)];
            if (Mathf.Abs(next.x) > gridLimit || Mathf.Abs(next.y) > gridLimit) continue;
            current = next;
            cells.Add(current);
        }
        return cells;
    }

    Vector2 CellToWorld(Vector2Int cell)
    {
        return new Vector2(cell.x * cellSize, cell.y * cellSize);
    }

    Vector2 GetExitPosition(Vector2Int cell, HashSet<Vector2Int> cells)
    {
        Vector2 center = CellToWorld(cell);

        if (!cells.Contains(cell + Vector2Int.down))
            return center + new Vector2(0, -cellSize / 2f + wallThickness);
        if (!cells.Contains(cell + Vector2Int.up))
            return center + new Vector2(0, cellSize / 2f - wallThickness);
        if (!cells.Contains(cell + Vector2Int.left))
            return center + new Vector2(-cellSize / 2f + wallThickness, 0);
        if (!cells.Contains(cell + Vector2Int.right))
            return center + new Vector2(cellSize / 2f - wallThickness, 0);

        return center + new Vector2(0, -cellSize / 2f + wallThickness);
    }

    Vector2Int GetFarthestCell(HashSet<Vector2Int> cells, Vector2Int from)
    {
        Vector2Int far = from;
        int maxDist = -1;
        foreach (var c in cells)
        {
            int d = Mathf.Abs(c.x - from.x) + Mathf.Abs(c.y - from.y);
            if (d > maxDist) { maxDist = d; far = c; }
        }
        return far;
    }

    void BuildRoom(HashSet<Vector2Int> cells)
    {
        foreach (var cell in cells)
        {
            Vector2 world = CellToWorld(cell);

            GameObject floor = new GameObject("Floor");
            floor.transform.parent = currentRoomRoot.transform;
            floor.transform.position = world;
            floor.transform.localScale = new Vector3(cellSize, cellSize, 1);

            SpriteRenderer fsr = floor.AddComponent<SpriteRenderer>();
            fsr.sprite = CreateSquareSprite(new Color(0.18f, 0.18f, 0.22f));
            fsr.sortingOrder = 0;

            if (!cells.Contains(cell + Vector2Int.up))
                CreateWall(world + new Vector2(0, cellSize / 2f), new Vector2(cellSize + wallThickness, wallThickness));
            if (!cells.Contains(cell + Vector2Int.down))
                CreateWall(world + new Vector2(0, -cellSize / 2f), new Vector2(cellSize + wallThickness, wallThickness));
            if (!cells.Contains(cell + Vector2Int.left))
                CreateWall(world + new Vector2(-cellSize / 2f, 0), new Vector2(wallThickness, cellSize));
            if (!cells.Contains(cell + Vector2Int.right))
                CreateWall(world + new Vector2(cellSize / 2f, 0), new Vector2(wallThickness, cellSize));
        }
    }

    void CreateWall(Vector2 pos, Vector2 size)
    {
        GameObject wall = new GameObject("Wall");
        wall.transform.parent = currentRoomRoot.transform;
        wall.transform.position = pos;
        wall.transform.localScale = new Vector3(size.x, size.y, 1);
        wall.tag = "Wall";

        BoxCollider2D col = wall.AddComponent<BoxCollider2D>();
        col.size = Vector2.one;

        SpriteRenderer sr = wall.AddComponent<SpriteRenderer>();
        sr.sprite = CreateSquareSprite(new Color(0.08f, 0.08f, 0.1f));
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
        if (gameOver)
        {
            if (Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame)
            {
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

        List<Vector2Int> cellsList = new List<Vector2Int>(roomCells);
        Vector2Int c = cellsList[Random.Range(0, cellsList.Count)];

        GameObject chest = new GameObject("Chest");
        chest.transform.position = CellToWorld(c);
        chest.AddComponent<ChestsAndItems>();
    }

    void SpawnExit()
    {
        if (GameObject.FindGameObjectWithTag("Exit") != null) return;

        GameObject exit = new GameObject("Exit");
        exit.transform.position = exitPos;
        exit.tag = "Exit";
        exit.transform.localScale = new Vector3(2.5f, 0.5f, 1);

        BoxCollider2D col = exit.AddComponent<BoxCollider2D>();
        col.isTrigger = true;
        col.size = Vector2.one;

        Rigidbody2D rb = exit.AddComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Kinematic;
        rb.gravityScale = 0f;

        SpriteRenderer sr = exit.AddComponent<SpriteRenderer>();
        sr.sprite = CreateSquareSprite(new Color(0.2f, 0.9f, 0.3f));
        sr.sortingOrder = 2;

        exit.AddComponent<ExitScript>();
    }

    public void OnExitEntered() => GenerateRoom();

    public void OnPlayerDied()
    {
        gameOver = true;
        Time.timeScale = 0f;
    }

    void OnGUI()
    {
        if (!gameOver) return;

        GUI.color = new Color(0f, 0f, 0f, 0.7f);
        GUI.DrawTexture(new Rect(0, 0, Screen.width, Screen.height), Texture2D.whiteTexture);
        GUI.color = Color.white;

        GUIStyle title = new GUIStyle(GUI.skin.label);
        title.alignment = TextAnchor.MiddleCenter;
        title.fontSize = 64;
        title.normal.textColor = Color.white;

        GUIStyle sub = new GUIStyle(GUI.skin.label);
        sub.alignment = TextAnchor.MiddleCenter;
        sub.fontSize = 28;
        sub.normal.textColor = new Color(1f, 0.9f, 0.4f);

        GUI.Label(new Rect(0, Screen.height / 2 - 80, Screen.width, 100), "GAME OVER", title);
        GUI.Label(new Rect(0, Screen.height / 2 + 30, Screen.width, 50), "Нажми SPACE для рестарта", sub);
    }
}