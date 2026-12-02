using UnityEngine;

public class PeaShooter:PlantBase
{
    [Header("Shoot")]
    public float ShootInterval = 1.5f;
    public GameObject BulletPrefab; 
    private float TimeCounter = 0;

    private void Update()
    {
        TimeCounter += Time.deltaTime;
        if(TimeCounter>ShootInterval)
        {
            Instantiate(BulletPrefab, transform.position + new Vector3(0.5f, 0.4f, 0), Quaternion.identity);
            TimeCounter = 0;
        }
    }
}
