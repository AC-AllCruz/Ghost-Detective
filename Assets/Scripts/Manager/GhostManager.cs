using System.Collections;
using UnityEngine;
using UnityEngine.AI;

public class GhostManager : MonoBehaviour
{
    public static GhostManager instance;


    [SerializeField] private GhostController ghostPrefab;
    [SerializeField] private GhostController bossGhostPrefab;


    [SerializeField] private Transform[] spawnPoints;
    [SerializeField] private float spawnInterval = 40;

    [Range(0, 100f)]
    [SerializeField] private float spawnChance = 70f;

    [SerializeField] private int maxGhostCount = 5;

    private Transform player;
    float timer;
    public void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        else Destroy(gameObject);
    }

    private void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player").transform;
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


    IEnumerator SpawnBossRountine()
    {

        yield return new WaitForSeconds(3f);
        
        AudioManager.instance.PlayBGSound(UIMamager.Instance.HuntingAudio);

        Vector3 randomPos = player.position + Random.onUnitSphere * 6f;
        randomPos.y = player.position.y;

        NavMeshHit hit;
        if (NavMesh.SamplePosition(randomPos, out hit, 10f,  NavMesh.AllAreas))
        {
            Instantiate( bossGhostPrefab, hit.position, Quaternion.identity);
        }
    }

    public IEnumerator DestroyBoss(GameObject gameObject, float delay)
    {
        yield return new WaitForSeconds(delay);
        AudioManager.instance.PlayBGSound(UIMamager.Instance.BGAudio);
        if (gameObject != null) Destroy(gameObject);
    }
    public void SpawnBossGhost()
    {
        if (player == null) return;
        StartCoroutine(SpawnBossRountine());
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
