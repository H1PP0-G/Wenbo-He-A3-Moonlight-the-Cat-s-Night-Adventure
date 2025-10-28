using UnityEngine;

public class AnimationManager : MonoBehaviour
{
    [Header("所有需要控制的Animator")]
    public Animator[] animatorsToStart; // 动画列表

    [Header("需要交换的猫")]
    public GameObject staticCat; // 静止的猫 (holecat)
    public GameObject runningCat; // 跑动的猫 (catrun)

    [Header("动画触发器名字")]
    public string startTriggerName = "StartMove"; // 统一的触发器名字

    // 【新的总开关函数！】
    // 无论是按钮还是点击猫，最终都调用这个函数
    public void StartEverything()
    {
        // --- 1. 交换猫 ---
        if (staticCat != null) staticCat.SetActive(false);
        if (runningCat != null) runningCat.SetActive(true);

        // --- 2. 启动所有动画 ---
        foreach (Animator anim in animatorsToStart)
        {
            if (anim != null)
            {
                anim.SetTrigger(startTriggerName);
            }
        }
    }

    // (我们保留旧的函数以防万一，但现在主要用新的)
    public void StartAllAnimations()
    {
        foreach (Animator anim in animatorsToStart)
        {
            if (anim != null)
            {
                anim.SetTrigger(startTriggerName);
            }
        }
    }
}