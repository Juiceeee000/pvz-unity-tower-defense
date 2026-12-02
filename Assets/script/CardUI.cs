using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// 卡片 UI：负责拖拽预览、扣阳光种植，以及种植后的冷却显示。
/// </summary>
public class CardUI : MonoBehaviour, IPointerDownHandler, IBeginDragHandler, IDragHandler, IEndDragHandler, IPointerUpHandler
{
    [Header("References")]
    public PlantData plantData;
    public PlantPreview previewScript;
    public GameObject plantPrefab;
    public SkySunManager sunManager;
    public LawnGrid lawnGrid;

    [Header("Fallback")]
    public int sunCost = 50;

    [Header("Cooldown")]
    public float cooldownDuration = 5f;//定义冷却时长为5s;

    private float cooldownTimer;//冷却时长，每次种下植物后该计数器就开始倒计时
    private Image cardImage;//用于让冷却中的植物卡片变灰
    private TextMeshProUGUI cooldownText;//冷却时显示剩余秒数的文字
    private Color normalColor = Color.white;//用于记住卡片原本的颜色，在变暗后靠这个恢复颜色
    private Camera _camera;
    private bool _dragging;

    private int Cost
    {
        get { return plantData != null ? plantData.sunCost : sunCost; }
    }

    private GameObject Prefab
    {
        get { return plantData != null && plantData.plantPrefab != null ? plantData.plantPrefab : plantPrefab; }
    }

    private void Awake()
    {
        _camera = Camera.main;
        if (sunManager == null)
            sunManager = SkySunManager.Instance;
        if (lawnGrid == null)
            lawnGrid = FindAnyObjectByType<LawnGrid>();

        // 拿到卡片自身的 Image，并记住原色，冷却结束后要恢复成这个颜色
        cardImage = GetComponent<Image>();
        if (cardImage != null)
            normalColor = cardImage.color;

        // 运行时准备倒计时文字子物体
        EnsureCooldownText();
    }

    // 每帧执行：冷却中让卡片变暗并显示倒数，结束后恢复
    private void Update()
    {
        // 没在冷却时什么都不做，避免每帧都去改颜色
        if (cooldownTimer <= 0f)
            return;

        // 用帧间隔时间倒数，这样不同帧率下冷却速度一样
        cooldownTimer -= Time.deltaTime;

        // 时间到：归零、恢复原色、隐藏文字
        if (cooldownTimer <= 0f)
        {
            cooldownTimer = 0f;
            if (cardImage != null)
                cardImage.color = normalColor;
            if (cooldownText != null)
                cooldownText.gameObject.SetActive(false);
            return;
        }

        // 还在冷却：RGB 乘 0.45 让卡片变暗，透明度保持不变
        if (cardImage != null)
            cardImage.color = new Color(normalColor.r * 0.45f, normalColor.g * 0.45f, normalColor.b * 0.45f, normalColor.a);

        // 显示剩余秒数；向上取整，4.9 显示 5，4.0 显示 4
        if (cooldownText != null)
        {
            cooldownText.gameObject.SetActive(true);
            cooldownText.text = Mathf.CeilToInt(cooldownTimer).ToString();
        }
    }

    // 准备倒计时文字：先复用已有的，没有才新建，避免重复生成
    private void EnsureCooldownText()
    {
        Transform existing = transform.Find("CooldownText");
        if (existing != null)
        {
            // 之前已经建过，直接拿来用
            cooldownText = existing.GetComponent<TextMeshProUGUI>();
            return;
        }

        // UI 文字需要 RectTransform、CanvasRenderer、TextMeshProUGUI 三个组件
        GameObject go = new GameObject("CooldownText", typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
        go.transform.SetParent(transform, false); // 挂到卡片下面，保留本地尺寸

        // 让文字铺满整张卡片
        RectTransform rect = (RectTransform)go.transform;
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;

        // 居中白字、字号 42、关闭射线检测以免挡住拖拽
        cooldownText = go.GetComponent<TextMeshProUGUI>();
        cooldownText.alignment = TextAlignmentOptions.Center;
        cooldownText.fontSize = 42;
        cooldownText.color = Color.white;
        cooldownText.raycastTarget = false;
        if (TMP_Settings.defaultFontAsset != null)
            cooldownText.font = TMP_Settings.defaultFontAsset;

        // 默认隐藏，只有冷却时才显示
        cooldownText.gameObject.SetActive(false);
    }

    // 种植成功后调用：把剩余时间设为冷却总时长
    private void StartCooldown()
    {
        if (cooldownDuration <= 0f)
            return; // 时长为 0 表示不需要冷却
        cooldownTimer = cooldownDuration;
    }

    // 按下卡片就进入拖拽状态，不再依赖 Button 的 OnClick
    public void OnPointerDown(PointerEventData eventData)
    {
        BeginDrag(eventData);
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        BeginDrag(eventData);
    }

    private void BeginDrag(PointerEventData eventData)
    {
        // 冷却中直接拦截，不显示预览、也不进入拖拽
        if (cooldownTimer > 0f)
            return;

        if (previewScript == null)
        {
            Debug.LogWarning("[CardUI] 没有指定 previewScript，无法拖拽预览。", this);
            return;
        }

        _dragging = true;
        previewScript.gameObject.SetActive(true);
        previewScript.isDragging = true;
        MovePreview(eventData.position);
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (_dragging)
            MovePreview(eventData.position);
    }

    // 没有产生拖动时也会触发，保证“点一下再松开”不会卡住预览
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
        if (previewScript != null)
        {
            previewScript.isDragging = false;
            previewScript.gameObject.SetActive(false);
        }

        TryPlant(eventData.position);
    }

    private void MovePreview(Vector2 screenPos)
    {
        RectTransform rect = previewScript.GetComponent<RectTransform>();
        RectTransform parent = rect.parent as RectTransform;
        Canvas canvas = rect.GetComponentInParent<Canvas>();

        Vector2 local;
        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            parent != null ? parent : rect,
            screenPos,
            canvas != null ? canvas.worldCamera : null,
            out local);

        rect.anchoredPosition = local;
    }

    private void TryPlant(Vector2 screenPos)
    {
        GameObject prefab = Prefab;
        if (prefab == null)
        {
            Debug.LogWarning("[CardUI] 没有指定植物预制体，已取消种植。", this);
            return;
        }

        if (lawnGrid == null)
        {
            Debug.LogWarning("[CardUI] 场景里没有带 LawnGrid 的 Grid，无法按格子种植。", this);
            return;
        }

        Grid grid = lawnGrid.GetComponent<Grid>();
        if (grid == null)
        {
            Debug.LogWarning("[CardUI] LawnGrid 必须挂在 Grid 对象上。", this);
            return;
        }

        Vector3 world = ScreenToWorld(screenPos);
        Vector3Int cell = grid.WorldToCell(world);

        if (!lawnGrid.IsInside(cell))
        {
            Debug.Log("[CardUI] 只能种在草坪的 9×5 格子里。", this);
            return;
        }

        if (lawnGrid.IsOccupied(cell))
        {
            Debug.Log("[CardUI] 这个格子已经有植物了。", this);
            return;
        }

        if (sunManager == null)
            sunManager = SkySunManager.Instance != null ? SkySunManager.Instance : FindAnyObjectByType<SkySunManager>();

        if (sunManager == null)
        {
            Debug.LogWarning("[CardUI] 场景里没有 SkySunManager，无法扣除阳光。", this);
            return;
        }

        if (!sunManager.SpendSun(Cost))
        {
            Debug.Log("[CardUI] 阳光不足，种植取消。", this);
            return;
        }

        Vector3 center = lawnGrid.GetCellCenter(cell);
        GameObject plant = Instantiate(prefab, center, Quaternion.identity);
        // 模板对象在场景里默认是隐藏的，实例化出来的克隆会继承隐藏状态，这里显式激活。
        plant.SetActive(true);
        plant.name = prefab.name + " (Planted)";

        PlantBase plantBase = plant.GetComponent<PlantBase>();
        if (plantBase != null && plantData != null)
            plantBase.Initialize(plantData);

        lawnGrid.Occupy(cell, plantBase);
        // 只有走到这里才说明种植成功，这时才启动冷却
        StartCooldown();
    }

    // 考虑相机 letterbox（分屏/不同宽高比）后的屏幕坐标 -> 世界坐标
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
