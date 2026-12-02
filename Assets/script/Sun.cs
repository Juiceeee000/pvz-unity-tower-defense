using UnityEngine;

public class Sun : MonoBehaviour
{
    public float fallspeed = 3.0f;
    public float targetY = -4.57f;
    public int sunAmount = 25;

    private bool _collected;

    private void Update()
    {
        if (transform.position.y > targetY)
            transform.Translate(Vector3.down * fallspeed * Time.deltaTime);
    }

    private void OnMouseDown()
    {
        if (_collected)
            return;

        _collected = true;
        if (SkySunManager.Instance != null)
            SkySunManager.Instance.AddSun(sunAmount);

        Destroy(gameObject);
    }
}
