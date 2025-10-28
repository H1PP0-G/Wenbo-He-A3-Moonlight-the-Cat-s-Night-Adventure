using UnityEngine;

public class CatBehaviour : MonoBehaviour
{
    private Animator animator;
    private Vector3 originalScale;
    private bool isRunning = false;

    void Start()
    {
        animator = GetComponent<Animator>();
        originalScale = transform.localScale;
    }

    void OnMouseEnter()
    {
        // 鼠标悬停时放大
        transform.localScale = originalScale * 1.2f;
    }

    void OnMouseExit()
    {
        // 鼠标离开时恢复
        transform.localScale = originalScale;
    }

    void OnMouseDown()
    {
        if (!isRunning)
        {
            isRunning = true;
            animator.SetTrigger("StartRunning");
        }
    }
}
