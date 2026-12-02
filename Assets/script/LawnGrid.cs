using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 原版风格的草坪网格：5 行 × 9 列，植物只能种在格子中心，且一格只能种一株。
/// 现在不仅记录“有没有植物”，还记录“是哪株植物”，方便死亡后自动释放。
/// </summary>
public class LawnGrid : MonoBehaviour
{
    [Tooltip("列数 × 行数（原版为 9 × 5）")]
    public Vector2Int size = new Vector2Int(9, 5);

    [Tooltip("场景里一开始就摆好的植物所占的格子")]
    public Vector3Int[] preOccupiedCells = System.Array.Empty<Vector3Int>();

    private readonly Dictionary<Vector3Int, PlantBase> _plants = new Dictionary<Vector3Int, PlantBase>();

    private Grid _grid;

    private void Awake()
    {
        _grid = GetComponent<Grid>();
        if (preOccupiedCells != null)
        {
            foreach (Vector3Int cell in preOccupiedCells)
                Occupy(cell, null);
        }
    }

    public bool IsInside(Vector3Int cell)
    {
        return cell.x >= 0 && cell.x < size.x && cell.y >= 0 && cell.y < size.y;
    }

    public bool IsOccupied(Vector3Int cell)
    {
        return _plants.ContainsKey(cell);
    }

    public PlantBase GetPlant(Vector3Int cell)
    {
        PlantBase plant;
        return _plants.TryGetValue(cell, out plant) ? plant : null;
    }

    /// <summary>
    /// 占用格子。已占用会覆盖，用于场景预置植物注册自己。
    /// </summary>
    public void Occupy(Vector3Int cell, PlantBase plant)
    {
        if (!IsInside(cell))
            return;

        _plants[cell] = plant;
    }

    /// <summary>
    /// 尝试种植：越界或已有植物都会失败。
    /// </summary>
    public bool TryOccupy(Vector3Int cell, PlantBase plant)
    {
        if (!IsInside(cell) || IsOccupied(cell))
            return false;

        _plants[cell] = plant;
        return true;
    }

    public void Release(Vector3Int cell)
    {
        _plants.Remove(cell);
    }

    public Vector3 GetCellCenter(Vector3Int cell)
    {
        if (_grid == null)
            _grid = GetComponent<Grid>();

        return _grid != null ? _grid.GetCellCenterWorld(cell) : Vector3.zero;
    }
}
