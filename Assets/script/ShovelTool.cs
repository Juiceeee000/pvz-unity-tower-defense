using UnityEngine;
using UnityEngine.EventSystems;

public class ShovelTool : MonoBehaviour, IPointerDownHandler, IBeginDragHandler, IDragHandler, IEndDragHandler, IPointerUpHandler
{
    public LawnGrid lawnGrid;

    private Camera _camera;
    private bool _dragging;
    private RectTransform _rect;
    private Canvas _canvas;
    private Vector2 _originalPosition; // 记住铲子的原始位置，拖完放回去

    private void Awake()
    {
        _camera = Camera.main;
        if (lawnGrid == null)
            lawnGrid = FindAnyObjectByType<LawnGrid>();

        _rect = GetComponent<RectTransform>();
        _canvas = GetComponentInParent<Canvas>();
        if (_rect != null)
            _originalPosition = _rect.anchoredPosition;
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        // 只按下不拖时，靠 OnPointerUp 也能铲除
        _dragging = true;
    }

    // 关键：实现 IBeginDragHandler，Unity 才会真正进入拖拽状态
    public void OnBeginDrag(PointerEventData eventData)
    {
        _dragging = true;
    }

    public void OnDrag(PointerEventData eventData)
    {
        // 让铲子图标跟着鼠标走，给玩家视觉反馈
        if (_rect == null)
            return;

        RectTransform parent = _rect.parent as RectTransform;
        Vector2 local;
        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            parent != null ? parent : _rect,
            eventData.position,
            _canvas != null ? _canvas.worldCamera : null,
            out local);
        _rect.anchoredPosition = local;
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        EndDrag(eventData);
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        EndDrag(eventData);
    }

    private void EndDrag(PointerEventData eventData)
    {
        if (!_dragging)
            return;

        _dragging = false;

        // 把铲子图标放回原位
        if (_rect != null)
            _rect.anchoredPosition = _originalPosition;

        if (lawnGrid == null || eventData == null)
            return;

        Grid grid = lawnGrid.GetComponent<Grid>();
        if (grid == null)
            return;

        Vector3 world = ScreenToWorld(eventData.position);
        Vector3Int cell = grid.WorldToCell(world); // 把世界坐标转换成格子坐标

        if (!lawnGrid.IsInside(cell) || !lawnGrid.IsOccupied(cell))
            return;

        PlantBase plant = lawnGrid.GetPlant(cell);
        lawnGrid.Release(cell);
        if (plant != null)
            Destroy(plant.gameObject);
    }

    // 把鼠标屏幕坐标转换成游戏世界坐标
    private Vector3 ScreenToWorld(Vector2 screenPos)
    {
        Camera cam = _camera != null ? _camera : Camera.main;
        if (cam == null)
            return Vector3.zero;

        Rect pr = cam.pixelRect;
        float nx = pr.width > 0f ? (screenPos.x - pr.x) / pr.width : 0.5f;
        float ny = pr.height > 0f ? (screenPos.y - pr.y) / pr.height : 0.5f;
        Vector3 viewport = new Vector3(nx, ny, -cam.transform.position.z);
        return cam.ViewportToWorldPoint(viewport);
    }
}
