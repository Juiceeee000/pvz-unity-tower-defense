using UnityEngine;

/// <summary>
/// 所有植物的公共基类：血量、格子注册、死亡释放格子。
/// 具体植物只需要继承它并实现自己的行为。
/// </summary>
public abstract class PlantBase : MonoBehaviour
{
    [Header("Data")]
    public PlantData data;

    public int Health { get; private set; }

    protected LawnGrid lawnGrid;
    protected Vector3Int cell;
    protected bool registered;

    protected virtual void Awake()
    {
        Health = data != null ? data.maxHealth : 100;
    }

    protected virtual void Start()
    {
        RegisterInGrid();
    }

    public void Initialize(PlantData plantData)
    {
        data = plantData;
        Health = plantData != null ? plantData.maxHealth : 100;
    }

    protected void RegisterInGrid()
    {
        if (registered)
            return;

        lawnGrid = FindAnyObjectByType<LawnGrid>();
        Grid grid = FindAnyObjectByType<Grid>();
        if (lawnGrid == null || grid == null)
            return;

        cell = grid.WorldToCell(transform.position);
        lawnGrid.Occupy(cell, this);
        registered = true;
    }

    public virtual void TakeDamage(int amount)
    {
        Health -= Mathf.Max(0, amount);
        if (Health <= 0)
            Die();
    }

    protected virtual void Die()
    {
        if (registered && lawnGrid != null)
            lawnGrid.Release(cell);

        Destroy(gameObject);
    }
}
