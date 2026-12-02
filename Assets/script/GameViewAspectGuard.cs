using UnityEngine;

/// <summary>
/// 锁定 16:9 的游戏画面。无论 Game 视图被分屏、拉宽还是拉窄，
/// 相机视口和 UI 根节点都会保持同一个 16:9 的“安全框”，不会拉伸或错位。
/// </summary>
[ExecuteAlways]
public class GameViewAspectGuard : MonoBehaviour
{
    public Camera targetCamera;
    public RectTransform uiRoot;
    public float targetAspect = 16f / 9f;

    private int _lastWidth = -1;
    private int _lastHeight = -1;

    private void OnEnable()
    {
        Apply();
    }

    private void Update()
    {
        if (Screen.width != _lastWidth || Screen.height != _lastHeight)
            Apply();
    }

    private void Apply()
    {
        _lastWidth = Screen.width;
        _lastHeight = Screen.height;

        if (targetCamera == null)
            targetCamera = Camera.main;

        if (targetCamera != null && Screen.height > 0)
        {
            float screenAspect = (float)Screen.width / Screen.height;
            float w = 1f;
            float h = 1f;

            if (screenAspect > targetAspect)
                w = targetAspect / screenAspect;   // 左右留黑边
            else
                h = screenAspect / targetAspect;   // 上下留黑边

            Rect rect = new Rect((1f - w) * 0.5f, (1f - h) * 0.5f, w, h);
            if (targetCamera.rect != rect)
                targetCamera.rect = rect;
        }

        if (uiRoot == null)
            return;

        RectTransform canvasRect = uiRoot.parent as RectTransform;
        if (canvasRect == null)
            return;

        float cw = canvasRect.rect.width;
        float ch = canvasRect.rect.height;
        if (cw <= 0f || ch <= 0f)
            return;

        float fitW;
        float fitH;
        if (cw / ch > targetAspect)
        {
            fitH = ch;
            fitW = ch * targetAspect;
        }
        else
        {
            fitW = cw;
            fitH = cw / targetAspect;
        }

        float dx = (cw - fitW) * 0.5f;
        float dy = (ch - fitH) * 0.5f;

        uiRoot.anchorMin = Vector2.zero;
        uiRoot.anchorMax = Vector2.one;
        Vector2 newMin = new Vector2(dx, dy);
        Vector2 newMax = new Vector2(-dx, -dy);
        if (uiRoot.offsetMin != newMin || uiRoot.offsetMax != newMax)
        {
            uiRoot.offsetMin = newMin;
            uiRoot.offsetMax = newMax;
        }
    }
}
