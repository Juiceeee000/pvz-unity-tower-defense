using UnityEngine;
using TMPro;

public class SkySunManager : MonoBehaviour
{
    public static SkySunManager Instance { get; private set; }

    public int currentSun = 50;
    public TextMeshProUGUI sunText;

    // Inspector 里拖进来的阳光预制体（Sun-Anima）
    public GameObject Prefab_Sun;

    // 阳光从画面上方随机位置落下
    private float CreateSunMinPosX = -7.5f;
    private float CreateSunMaxPosX = 7.5f;
    private float spawnMinY = 5.8f;
    private float spawnMaxY = 7.2f;

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        UpdateUI();

        // 原来这里用 Resources.Load<GameObject>("Sun") 覆盖引用，
        // 但 Assets/Resources 下没有这个名字的资源，结果是 null，导致一颗阳光都生成不出来。
        if (Prefab_Sun == null)
        {
            Debug.LogWarning("[SkySunManager] 没有指定 Prefab_Sun，请把 Sun-Anima 预制体拖到 Inspector。", this);
            return;
        }

        InvokeRepeating("CreateSun", 3.0f, 3.0f);
    }

    private void UpdateUI()
    {
        if (sunText != null)
            sunText.text = currentSun.ToString();
    }

    public void AddSun(int amount)
    {
        currentSun += Mathf.Max(0, amount);
        UpdateUI();
    }

    public bool SpendSun(int amount)
    {
        if (currentSun >= amount)
        {
            currentSun -= Mathf.Max(0, amount);
            UpdateUI();
            return true;
        }
        return false;
    }

    private void CreateSun()
    {
        if (Prefab_Sun == null)
            return;

        float randomX = Random.Range(CreateSunMinPosX, CreateSunMaxPosX);
        float randomY = Random.Range(spawnMinY, spawnMaxY);
        Vector3 spawnPos = new Vector3(randomX, randomY, 0f);
        Instantiate(Prefab_Sun, spawnPos, Quaternion.identity, transform);
    }
}
