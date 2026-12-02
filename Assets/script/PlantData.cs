using UnityEngine;

/// <summary>
/// 植物的静态配置数据。新增植物时优先复制一份数据资产，而不是改代码。
/// </summary>
[CreateAssetMenu(menuName = "PVZ/Plant Data", fileName = "NewPlantData")]
public class PlantData : ScriptableObject
{
    public string displayName = "Plant";

    [Header("Economy")]
    public int sunCost = 50;
    public float cooldown = 5f;

    [Header("Combat")]
    public int maxHealth = 100;

    [Header("Production")]
    public float firstProductionDelay = 5f;
    public float productionInterval = 10f;
    public int productionAmount = 25;

    [Header("Prefab")]
    public GameObject plantPrefab;
}
