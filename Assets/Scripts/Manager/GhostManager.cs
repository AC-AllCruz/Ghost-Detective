using UnityEngine;

public class GhostManager : MonoBehaviour
{
    public static GhostManager instance;


    [SerializeField] private GhostController ghostPrefab;

    [SerializeField] private Transform[] spawnPoints;
    [SerializeField] private float spawnInterval = 40;

    [Range(0, 100f)]
    [SerializeField] private float spawnChance = 70f;

    [SerializeField] private int maxGhostCount = 5;

    float timer;
    public void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        else Destroy(gameObject);
    }

    private void Update()
    {
       // Debug.Log(timer);
        if (GameManager.instance != null && GameManager.instance.CurrentState != GameState.Playing) return;

        timer += Time.deltaTime;
        if (timer >= spawnInterval)
        {
            timer = 0f;
            TrySpawnGhost();
        }
    }

    private void TrySpawnGhost()
    {
        int currentGhostCount = GameObject.FindGameObjectsWithTag("Ghost").Length;
        if (currentGhostCount >= maxGhostCount) return;

        float randomValue = Random.Range(0f, 100f);
        if (randomValue > spawnChance) return;

        SpawnGhost();
    }
    public void SpawnGhost()
    {
        if(ghostPrefab == null || spawnPoints.Length == 0) return;

        int randomIndex = Random.Range(0, spawnPoints.Length);

        Transform spawnPoint = spawnPoints[randomIndex];

        Instantiate(ghostPrefab, spawnPoint.position, spawnPoint.rotation);
    }
}
