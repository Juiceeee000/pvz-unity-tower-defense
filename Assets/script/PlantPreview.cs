using UnityEngine;

[AddComponentMenu("")]
public class PlantPreview : MonoBehaviour
{
    // 显隐完全由 CardUI 控制：按下卡片显示，松手隐藏。
    // 场景里这个对象默认处于关闭状态，不再用 Start() 去关闭，
    // 否则第一次激活时会触发 Start() 马上又把自己关掉。
    public bool isDragging = false;
}
