using UnityEngine;

public class HoverHighlight : MonoBehaviour
{
    private SpriteRenderer spriteRenderer;
    private Color originalColor;
    public Color highlightColor = Color.yellow; // 发光颜色，可在 Inspector 调整

    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        originalColor = spriteRenderer.color;
    }

    void OnMouseEnter()
    {
        spriteRenderer.color = highlightColor; // 鼠标进入 → 发光
    }

    void OnMouseExit()
    {
        spriteRenderer.color = originalColor;  // 鼠标离开 → 还原
    }
}
