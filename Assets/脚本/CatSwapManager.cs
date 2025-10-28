using UnityEngine;

public class CatSwapManager : MonoBehaviour
{
    [Header("要操作的猫")]
    public GameObject staticCat;  // 静止的猫 (holecat)
    public GameObject runningCat; // 跑动的猫 (catrun)

    [Header("奔跑动画的触发器名字")]
    public string runTriggerName = "move"; // 【重要】这里的名字必须和您在Animator里设置的完全一样！

    // 这个函数就是“总开关”，负责执行所有操作
    public void PerformSwapAndRun()
    {
        // 安全检查，确保我们已经指定了要操作的对象
        if (staticCat == null || runningCat == null)
        {
            Debug.LogError("请在CatSwapManager上指定两只猫！");
            return;
        }

        // --- 核心逻辑开始 ---

        // 1. 让静止的猫消失
        staticCat.SetActive(false);

        // 2. 让跑动的猫出现
        runningCat.SetActive(true);

        // 3. 命令跑动的猫开始奔跑
        Animator catAnimator = runningCat.GetComponent<Animator>();
        if (catAnimator != null)
        {
            catAnimator.SetTrigger(runTriggerName);
        }
        else
        {
            Debug.LogError("跑动的猫身上没有找到Animator组件！");
        }
    }
}