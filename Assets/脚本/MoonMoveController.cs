using UnityEngine;

public class MoonMoveController : MonoBehaviour
{
    public Animator moonAnimator; // 拖入月亮的Animator

    public void OnPlayClicked()
    {
        // 点击按钮后让月亮动起来
        if (moonAnimator != null)
            moonAnimator.SetTrigger("StartMove");
    }
}
