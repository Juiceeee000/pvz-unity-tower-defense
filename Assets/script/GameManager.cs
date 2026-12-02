using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

/// <summary>
/// 管理胜负：僵尸走到最左边判失败，撑过所有波次判胜利。
/// </summary>
public class GameManager : MonoBehaviour
{
    // 单例：其他脚本用 GameManager.Instance 就能找到它
    public static GameManager Instance;

    [Header("失败线")]
    public float failLineX = -5.5f; // 僵尸 x 小于这个值就算突破防线

    [Header("结算 UI（Inspector 里拖引用）")]
    public GameObject resultPanel;     // 结算面板，平时隐藏
    public TextMeshProUGUI resultText; // 显示"胜利 / 失败"

    private bool gameOver; // 是否已经结束，防止重复触发

    private void Awake()
    {
        Instance = this;
    }

    /// <summary>其他脚本查询：游戏是否已结束</summary>
    public bool IsGameOver()
    {
        return gameOver;
    }

    /// <summary>显示结算：win=true 胜利，win=false 失败</summary>
    public void ShowResult(bool win)
    {
        if (gameOver)
            return;
        gameOver = true;

        if (resultPanel != null)
            resultPanel.SetActive(true);

        if (resultText != null)
        {
            resultText.text = win ? "胜利！" : "失败！";
            resultText.color = win ? Color.green : Color.red;
        }

        Time.timeScale = 0f; // 暂停游戏，画面定格
    }

    /// <summary>重新开始：重新加载当前场景</summary>
    public void Restart()
    {
        Time.timeScale = 1f; // 先恢复时间，否则新场景也是暂停的
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
