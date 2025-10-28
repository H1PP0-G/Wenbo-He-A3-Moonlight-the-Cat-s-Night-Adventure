using UnityEngine;

public class ClickToAnimate : MonoBehaviour
{
    // 声明一个私有变量来存放Animator组件
    private Animator animator;

    // Start函数在游戏开始时执行一次
    void Start()
    {
        // 获取附加在同一个游戏对象上的Animator组件
        // 这样脚本就知道要去控制哪个动画控制器了
        animator = GetComponent<Animator>();
    }

    // 当鼠标在这个物体的碰撞体上被按下时，Unity会自动调用这个函数
    void OnMouseDown()
    {
        // 检查一下animator是否为空，以防万一
        if (animator != null)
        {
            // 命令animator去扣动名为"StartMove"的扳机
            animator.SetTrigger("StartMove");
        }
    }
}
