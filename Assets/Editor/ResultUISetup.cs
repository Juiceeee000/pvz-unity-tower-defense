#if UNITY_EDITOR
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;

/// <summary>
/// 一键搭建胜负结算 UI。
/// 用法：Unity 顶部菜单 → PVZ → Setup Result UI
/// 会自动创建 GameManager、ResultPanel、ResultText、RestartButton，
/// 连好引用、绑定按钮，并保存当前场景。重复运行不会重复创建。
/// </summary>
public static class ResultUISetup
{
    /// <summary>
    /// 脚本编译后自动执行一次：回 Unity 等编译完成即可，无需手动点菜单。
    /// 已经建好则跳过，所以重复编译/重开项目都不会重复创建。
    /// </summary>
    [InitializeOnLoadMethod]
    private static void AutoSetupOnCompile()
    {
        // 编译后自动执行一次
        EditorApplication.delayCall += TryAutoFix;
        // 退出 Play 时也执行一次（用户在 Play 中改脚本时，编译那次会被跳过）
        EditorApplication.playModeStateChanged -= OnPlayModeChanged;
        EditorApplication.playModeStateChanged += OnPlayModeChanged;
        Debug.Log("[ResultUISetup] 自动修复已注册（编译后 / 退出 Play 时）。");
    }

    private static void OnPlayModeChanged(PlayModeStateChange state)
    {
        if (state == PlayModeStateChange.EnteredEditMode)
            EditorApplication.delayCall += TryAutoFix;
    }

    private static void TryAutoFix()
    {
        // 只在非 Play 模式、且打开的是主场景时自动搭建
        if (EditorApplication.isPlayingOrWillChangePlaymode)
            return;
        if (!UnityEngine.SceneManagement.SceneManager.GetActiveScene().name.Contains("SampleScene"))
            return;

        // 已经建好：只刷新字体（修复中文乱码），不重建
        if (Object.FindAnyObjectByType<GameManager>() != null &&
            GameObject.Find("ResultPanel") != null)
        {
            RefreshChineseFont();
            return;
        }

        Setup();
    }

    /// <summary>
    /// 只把现有结算 UI 的文字换成中文字体并保存场景。用于修复已有面板的乱码。
    /// </summary>
    [MenuItem("PVZ/Fix Chinese Font")]
    public static void RefreshChineseFont()
    {
        TMP_FontAsset font = GetOrCreateChineseFont();
        if (font == null)
            return;

        bool changed = false;

        TextMeshProUGUI resultText = FindTMPByPath("ResultPanel/ResultText");
        if (resultText != null && resultText.font != font)
        {
            resultText.font = font;
            EditorUtility.SetDirty(resultText);
            changed = true;
        }

        TextMeshProUGUI labelText = FindTMPByPath("ResultPanel/RestartButton/Label");
        if (labelText != null && labelText.font != font)
        {
            labelText.font = font;
            EditorUtility.SetDirty(labelText);
            changed = true;
        }

        if (changed)
        {
            EditorSceneManager.MarkSceneDirty(UnityEngine.SceneManagement.SceneManager.GetActiveScene());
            EditorSceneManager.SaveOpenScenes();
            Debug.Log("[ResultUISetup] 已把结算 UI 文字换成中文字体，场景已保存。");
        }
    }

    private static TextMeshProUGUI FindTMPByPath(string path)
    {
        GameObject go = GameObject.Find(path);
        return go != null ? go.GetComponent<TextMeshProUGUI>() : null;
    }

    [MenuItem("PVZ/Setup Result UI")]
    public static void Setup()
    {
        // 1. 找 Canvas
        Canvas canvas = Object.FindAnyObjectByType<Canvas>();
        if (canvas == null)
        {
            Debug.LogError("[ResultUISetup] 场景里没有 Canvas，终止。");
            return;
        }

        // 2. 找或建 GameManager 物体，挂脚本
        GameManager gm = Object.FindAnyObjectByType<GameManager>();
        if (gm == null)
        {
            GameObject gmGo = new GameObject("GameManager");
            gm = gmGo.AddComponent<GameManager>();
        }
        gm.failLineX = -5.5f;

        // 3. 建结算面板：半透明黑，铺满全屏，默认隐藏
        GameObject panel = FindOrCreateChild(canvas.transform, "ResultPanel");
        RectTransform panelRect = panel.GetComponent<RectTransform>();
        if (panelRect == null)
            panelRect = panel.AddComponent<RectTransform>();
        Stretch(panelRect);

        Image panelImage = panel.GetComponent<Image>();
        if (panelImage == null)
            panelImage = panel.AddComponent<Image>();
        panelImage.color = new Color(0f, 0f, 0f, 0.75f);
        panelImage.raycastTarget = true;
        panel.SetActive(false); // 默认隐藏

        // 4. 建结果文字：居中、大字
        GameObject textGo = FindOrCreateChild(panel.transform, "ResultText");
        RectTransform textRect = textGo.GetComponent<RectTransform>();
        if (textRect == null)
            textRect = textGo.AddComponent<RectTransform>();
        AnchorCenter(textRect, new Vector2(600f, 200f));

        TextMeshProUGUI resultText = textGo.GetComponent<TextMeshProUGUI>();
        if (resultText == null)
            resultText = textGo.AddComponent<TextMeshProUGUI>();
        resultText.text = "胜利！";
        resultText.fontSize = 96;
        resultText.color = Color.white;
        resultText.alignment = TextAlignmentOptions.Center;
        resultText.raycastTarget = false;
        ApplyChineseFont(resultText);

        // 5. 建重新开始按钮：面板下方
        GameObject buttonGo = FindOrCreateChild(panel.transform, "RestartButton");
        RectTransform buttonRect = buttonGo.GetComponent<RectTransform>();
        if (buttonRect == null)
            buttonRect = buttonGo.AddComponent<RectTransform>();
        AnchorCenter(buttonRect, new Vector2(320f, 90f));
        buttonRect.anchoredPosition = new Vector2(0f, -180f);

        Image buttonImage = buttonGo.GetComponent<Image>();
        if (buttonImage == null)
            buttonImage = buttonGo.AddComponent<Image>();
        buttonImage.color = new Color(0.2f, 0.6f, 0.9f, 1f);

        Button button = buttonGo.GetComponent<Button>();
        if (button == null)
            button = buttonGo.AddComponent<Button>();

        // 按钮上的文字
        GameObject labelGo = FindOrCreateChild(buttonGo.transform, "Label");
        RectTransform labelRect = labelGo.GetComponent<RectTransform>();
        if (labelRect == null)
            labelRect = labelGo.AddComponent<RectTransform>();
        Stretch(labelRect);

        TextMeshProUGUI labelText = labelGo.GetComponent<TextMeshProUGUI>();
        if (labelText == null)
            labelText = labelGo.AddComponent<TextMeshProUGUI>();
        labelText.text = "重新开始";
        labelText.fontSize = 42;
        labelText.color = Color.white;
        labelText.alignment = TextAlignmentOptions.Center;
        labelText.raycastTarget = false;
        ApplyChineseFont(labelText);

        // 6. 连线到 GameManager
        gm.resultPanel = panel;
        gm.resultText = resultText;

        // 7. 绑定按钮点击事件到 Restart()（先移除旧的，避免重复绑定）
        UnityEventTools.RemovePersistentListener(button.onClick, gm.Restart);
        UnityEventTools.AddPersistentListener(button.onClick, gm.Restart);

        // 8. 标记为脏并保存
        EditorUtility.SetDirty(gm);
        EditorSceneManager.MarkSceneDirty(canvas.gameObject.scene);
        EditorSceneManager.SaveOpenScenes();

        Debug.Log("[ResultUISetup] 结算 UI 搭建完成，场景已保存。菜单可重复运行以修复引用。");
    }

    private static GameObject FindOrCreateChild(Transform parent, string name)
    {
        Transform t = parent.Find(name);
        if (t != null)
            return t.gameObject;

        GameObject go = new GameObject(name, typeof(RectTransform));
        go.transform.SetParent(parent, false);
        return go;
    }

    private static void Stretch(RectTransform rect)
    {
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
    }

    private static void AnchorCenter(RectTransform rect, Vector2 size)
    {
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = Vector2.zero;
        rect.sizeDelta = size;
    }

    private const string ChineseFontPath = "Assets/Fonts/simhei.ttf";
    private const string ChineseFontAssetPath = "Assets/Fonts/SimHei SDF.asset";

    /// <summary>
    /// 优先用中文字体（黑体生成的 TMP 字体资产），没有就退回默认字体。
    /// 中文 TMP 字体资产不存在时自动从 simhei.ttf 生成一次。
    /// </summary>
    private static void ApplyChineseFont(TextMeshProUGUI text)
    {
        TMP_FontAsset font = GetOrCreateChineseFont();
        if (font != null)
            text.font = font;
        else if (TMP_Settings.defaultFontAsset != null)
            text.font = TMP_Settings.defaultFontAsset;
    }

    private static TMP_FontAsset GetOrCreateChineseFont()
    {
        // 已有字体资产直接返回
        TMP_FontAsset existing = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(ChineseFontAssetPath);
        if (existing != null)
            return existing;

        // 确保 ttf 已导入（刚复制进来时 Unity 可能还没识别为字体）
        AssetDatabase.ImportAsset(ChineseFontPath, ImportAssetOptions.ForceUpdate);
        Font source = AssetDatabase.LoadAssetAtPath<Font>(ChineseFontPath);
        if (source == null)
        {
            Debug.LogError("[ResultUISetup] 找不到字体 " + ChineseFontPath + "，中文会显示成方块。请确认文件存在。");
            return null;
        }

        // 生成动态字体资产：中文按需要填充字形，不需要预烘焙全部汉字
        TMP_FontAsset asset = TMP_FontAsset.CreateFontAsset(source);
        asset.name = "SimHei SDF";
        AssetDatabase.CreateAsset(asset, ChineseFontAssetPath);
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("[ResultUISetup] 已生成中文字体资产：" + ChineseFontAssetPath);
        return asset;
    }
}
#endif
