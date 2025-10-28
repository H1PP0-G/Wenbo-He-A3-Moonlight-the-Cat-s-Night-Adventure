using UnityEngine;

[RequireComponent(typeof(Animator))]
public class ClickToRun : MonoBehaviour
{
    private Animator myAnimator;
    private bool hasStartedRunning = false; // 一个开关，防止重复启动

    void Start()
    {
        myAnimator = GetComponent<Animator>();

        // 【自动启动逻辑】
        // 游戏一开始，就调用“开始奔跑”的函数
        StartRunning();
    }

    void OnMouseDown()
    {
        // 【点击启动逻辑】
        // 当被点击时，也调用“开始奔跑”的函数
        StartRunning();
    }

    // 这是一个统一的“开始奔跑”的函数
    public void StartRunning()
    {
        // 如果已经跑起来了，就没必要再执行了
        if (hasStartedRunning)
        {
            return;
        }

        // 命令自己的Animator，将IsRunning这个“开关”设为true
        myAnimator.SetBool("IsRunning", true);

        // 把我们自己的开关也打开，记录下“已经跑了”的状态
        hasStartedRunning = true;
    }
}