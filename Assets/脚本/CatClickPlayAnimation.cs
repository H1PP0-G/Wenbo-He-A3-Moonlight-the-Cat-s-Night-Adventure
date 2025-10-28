using UnityEngine;

public class CatClickPlayAnimation : MonoBehaviour
{
    private Animator animator;
    private bool hasClicked = false;

    void Start()
    {
        animator = GetComponent<Animator>();
    }

    void OnMouseDown()
    {
        if (!hasClicked)
        {
            // 播放“Run”动画（你在 Animator 里命名的奔跑动画名）
            animator.Play("catrun Animation");  
            hasClicked = true;
        }
    }
}
