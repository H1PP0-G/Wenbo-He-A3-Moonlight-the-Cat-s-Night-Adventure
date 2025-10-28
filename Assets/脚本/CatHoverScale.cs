using UnityEngine;

public class CatHoverScale : MonoBehaviour
{
    private Vector3 originalScale;
    public float scaleMultiplier = 1.2f;   // 悬停时放大倍数
    public float scaleSpeed = 5f;          // 缩放速度

    private bool isHovered = false;

    void Start()
    {
        originalScale = transform.localScale;
    }

    void Update()
    {
        // 平滑缩放
        Vector3 targetScale = isHovered ? originalScale * scaleMultiplier : originalScale;
        transform.localScale = Vector3.Lerp(transform.localScale, targetScale, Time.deltaTime * scaleSpeed);
    }

    void OnMouseEnter()
    {
        isHovered = true;
    }

    void OnMouseExit()
    {
        isHovered = false;
    }
}
