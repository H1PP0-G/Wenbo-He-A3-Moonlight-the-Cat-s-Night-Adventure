using UnityEngine;

public class CatClickRun : MonoBehaviour
{
    public GameObject catIdle; // 坐着的小猫
    public GameObject catRun;  // 奔跑的小猫

    private bool hasRun = false; // 防止重复点击

    void Start()
    {
        // 确保初始状态正确
        catIdle.SetActive(true);
        catRun.SetActive(false);
    }

    void OnMouseDown()
    {
        // 点击小猫时触发
        if (hasRun) return;
        hasRun = true;

        // 坐着的猫隐藏，奔跑的猫显示
        catIdle.SetActive(false);
        catRun.SetActive(true);

        // 播放奔跑动画
        Animator anim = catRun.GetComponent<Animator>();
        if (anim != null)
        {
            anim.Play("Run"); // ⚠️ “Run” 改成你的动画名字
        }
    }
}
