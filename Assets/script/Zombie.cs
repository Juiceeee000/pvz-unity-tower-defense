using System.Collections;
using UnityEngine;

/// <summary>
/// 普通僵尸：沿当前行向左走，撞到植物就停下啃食，植物死了继续走。
/// 用 Animator 的 Eating 布尔参数在 Walk / Eat 两个动画之间切换。
/// </summary>
public class Zombie : MonoBehaviour
{
    private enum State { Walking, Eating, Dying }

    [Header("移动")]
    public float speed = 0.6f;

    [Header("战斗")]
    public int maxHealth = 200;
    public int biteDamage = 20;
    public float biteInterval = 0.8f;
    public float stopDistance = 0.7f;

    private State state = State.Walking;
    private int health;
    private float biteTimer;
    private PlantBase target;
    private LawnGrid lawnGrid;
    private Grid grid;
    private Animator animator;
    private SpriteRenderer spriteRenderer;
    private Color originalColor;
    private Coroutine flashCoroutine;

    private void Awake()//初始化，在场景加载，对象创建时自动调用一次，且只一次
    {
        health = maxHealth;
        lawnGrid = FindAnyObjectByType<LawnGrid>();//创建一个叫lawnGrid的脚本，用于记录每一个种了什么植物
        grid = lawnGrid != null ? lawnGrid.GetComponent<Grid>() : null;//从lawngrid上指向的那个物体身上取出grid组件
        animator = GetComponent<Animator>();//这两句都是在取组件
        spriteRenderer = GetComponent<SpriteRenderer>();
        if (spriteRenderer != null)
            originalColor = spriteRenderer.color;//记下原色，闪红后要恢复成它
    }

    private void Update()
    {
        // 游戏结束后停止一切行为（不再走路、不再啃植物）
        if (GameManager.Instance != null && GameManager.Instance.IsGameOver())
            return;

        switch (state)
        {
            case State.Walking: Walk(); break;
            case State.Eating: Eat(); break;
        }
    }

    private void Walk()
    {
        // 走到失败线：通知 GameManager 判负，并停止移动
        // 加上 Instance != null 判断：即使场景还没挂 GameManager 也不会报错
        if (GameManager.Instance != null)
        {
            if (GameManager.Instance.IsGameOver())
                return;
            if (transform.position.x <= GameManager.Instance.failLineX)
            {
                GameManager.Instance.ShowResult(false);
                return;
            }
        }

        transform.position += Vector3.left * speed * Time.deltaTime;//Time.deltaTime:这一帧花了多少秒，乘上这个才是每秒0.6而不是每一帧0.6
        if (lawnGrid == null || grid == null)
            return;

        // 探测身前一格有没有植物
        Vector3Int cell = grid.WorldToCell(transform.position + Vector3.left * 0.4f);
        if (!lawnGrid.IsInside(cell))
            return;

        PlantBase plant = lawnGrid.GetPlant(cell);
        if (plant != null)
        {
            target = plant;//记住要啃的植物
            state = State.Eating;//状态从Walk切换为Eat
            biteTimer = biteInterval;//多久啃一次
            if (animator != null)
                animator.SetBool("Eating", true);
        }
    }

    private void Eat()
    {
        if (target == null)
        {
            state = State.Walking;//没检测到目标就继续走
            if (animator != null)
                animator.SetBool("Eating", false);
            return;
        }

        float stopX = target.transform.position.x + stopDistance;//eat函数的第一阶段，先算出正在啃的那一株植物的坐标 +stopdistance是为了防止植物和僵尸重合
        if (transform.position.x > stopX)
        {
            float nextX = transform.position.x - speed * Time.deltaTime;
            transform.position = new Vector3(Mathf.Max(nextX, stopX), transform.position.y, transform.position.z);
            return;//用于走位校准，防止走过头
        }

        biteTimer -= Time.deltaTime;
        if (biteTimer <= 0f)
        {
            biteTimer = biteInterval;
            target.TakeDamage(biteDamage);
        }
    }

    /// <summary>被子弹等调用；血量归零后播放一小段再销毁。</summary>
    public void TakeDamage(int amount)
    {
        if (state == State.Dying)
            return;

        health -= Mathf.Max(0, amount);

        // 受击闪红：被打中就变红一小会儿，给玩家一个直观反馈
        if (spriteRenderer != null)
        {
            if (flashCoroutine != null)
                StopCoroutine(flashCoroutine);//连续被打时，先停掉上一次的闪红
            flashCoroutine = StartCoroutine(FlashRed());
        }

        if (health <= 0)
        {
            state = State.Dying;
            if (animator != null)
            {
                animator.SetBool("Eating", false);
                animator.SetTrigger("Die");//SetBool是一个开关
            }
            Destroy(gameObject, 1.1f);
        }
    }

    /// <summary>协程：变红 → 等待 → 恢复原色。yield return 会把这段代码暂停指定的时间。</summary>
    private IEnumerator FlashRed()
    {
        spriteRenderer.color = Color.red;
        yield return new WaitForSeconds(0.1f);//暂停 0.1 秒，游戏继续跑，但这段代码停在这里
        if (spriteRenderer != null)
            spriteRenderer.color = originalColor;
        flashCoroutine = null;
    }
}
