using UnityEngine;

/// <summary>
/// 向日葵：继承 PlantBase，只保留“生产阳光”这一个专属行为。
/// </summary>
public class SunFlower : PlantBase
{
    public GameObject prefab_Sun;

    private Transform sunSpawnPoint;

    protected override void Start()
    {
        base.Start();

        GameObject spawnObj = new GameObject("SunSpawnPoint");
        spawnObj.transform.SetParent(transform);
        spawnObj.transform.localPosition = new Vector3(0f, 0.5f, 0f);
        sunSpawnPoint = spawnObj.transform;

        float delay = data != null ? data.firstProductionDelay : 5f;
        float interval = data != null ? data.productionInterval : 10f;
        InvokeRepeating(nameof(SpawnSun), delay, interval);
    }

    private void SpawnSun()
    {
        if (prefab_Sun == null)
            return;

        Instantiate(prefab_Sun, sunSpawnPoint.position, Quaternion.identity);
    }

    protected override void Die()
    {
        CancelInvoke(nameof(SpawnSun));
        base.Die();
    }
}
