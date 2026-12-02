using UnityEngine;

/// <summary>
/// 波次刷怪：每隔一段时间从草坪右侧随机一行刷出一只僵尸。
/// 场景里原本那只僵尸保留，作为第一波；这个脚本负责后续补充。
/// 想调难度，只改 Inspector 里的 firstSpawnDelay / spawnInterval 即可。
/// </summary>
public class ZombieSpawner : MonoBehaviour
{
    [Header("Prefab")]
    public GameObject zombiePrefab;

    [Header("Timing")]
    public float firstSpawnDelay = 8f;
    public float spawnInterval = 6f;

    [Header("Position")]
    public float spawnX = 8.5f;
    public float firstRowY = -3.68f;
    public float rowSpacing = 1.72f;
    public int rowCount = 5;
    [Header("Victory")]
    public int totalSpawns = 10;//用于规定这个脚本一共刷几只僵尸
    private int spawnCount;//记录已经刷了几只
    private void Start()
    {
        if (zombiePrefab == null)
        {
            Debug.LogWarning("[ZombieSpawner] 没有指定 zombiePrefab，停止刷怪。", this);
            return;
        }

        InvokeRepeating(nameof(SpawnZombie), firstSpawnDelay, spawnInterval);
    }

    private void SpawnZombie()
    {

        if(spawnCount>=totalSpawns)
        {
            CancelInvoke(nameof(SpawnZombie));
            return;
        }
        spawnCount++;

        int row = Random.Range(0, rowCount);
        Vector3 position = new Vector3(spawnX, firstRowY + row * rowSpacing, 0f);
        Instantiate(zombiePrefab, position, Quaternion.identity);
    }

    private void Update()
    {
        if (GameManager.Instance == null || GameManager.Instance.IsGameOver())
            return;

        if (spawnCount < totalSpawns)//如果没刷完，还没结束
            return;

        if (FindAnyObjectByType<Zombie>() != null)//场上还有活着的僵尸，游戏继续
            return;

        GameManager.Instance.ShowResult(true);
    }

}
