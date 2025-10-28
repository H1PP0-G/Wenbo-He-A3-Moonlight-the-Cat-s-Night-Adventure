using UnityEngine;
using UnityEngine.EventSystems; // 引入事件系统的命名空间

public class HoverScaler : MonoBehaviour
{
    // 原始大小
    private Vector3 originalScale;

    // 目标放大比例
    public float scaleMultiplier = 1.2f; // 放大到1.2倍，可以自己在Inspector里调整

    // Start is called before the first frame update
    void Start()
    {
        // 在游戏开始时，记录下自己的原始大小
        originalScale = transform.localScale;
    }

    // 当鼠标指针进入这个对象的碰撞体时，Unity会自动调用这个函数
    void OnMouseEnter()
    {
        // 将大小设置为原始大小乘以放大倍数
        transform.localScale = originalScale * scaleMultiplier;
    }

    // 当鼠标指针离开这个对象的碰撞体时，Unity会自动调用这个函数
    void OnMouseExit()
    {
        // 将大小恢复为原始大小
        transform.localScale = originalScale;
    }
}