using UnityEngine;

/// <summary>
/// 豌豆子弹：沿本行向右飞，碰到僵尸就扣血并销毁自己。
/// </summary>
public class Projectile : MonoBehaviour
{
    [Header("Fly")]
    public float speed = 6f;

    [Header("Battle")]
    public int damage = 20;

    [Header("Edge")]
    public float destroyX = 9f;

    private void Update()
    {
        transform.position += Vector3.right * speed * Time.deltaTime;

        if (transform.position.x > destroyX)
        {
            Destroy(gameObject);
            return;
        }

        Zombie[] zombies = FindObjectsByType<Zombie>();
        foreach (Zombie zombie in zombies)
        {
            if (Mathf.Abs(zombie.transform.position.y - transform.position.y) > 0.5f)
                continue;

            if (Mathf.Abs(zombie.transform.position.x - transform.position.x) < 0.5f)
            {
                zombie.TakeDamage(damage);
                Destroy(gameObject);
                return;
            }
        }
    }
}
