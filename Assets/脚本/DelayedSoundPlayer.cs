using UnityEngine;

// 为了让脚本能正常工作，我们强制要求挂载这个脚本的对象
// 身上必须也要有一个AudioSource组件。
[RequireComponent(typeof(AudioSource))]
public class DelayedSoundPlayer : MonoBehaviour
{
    // 声音延迟播放的时间（单位：秒）
    // public关键字让这个变量可以在Unity的Inspector窗口中被调整
    public float delay = 1.2f;

    // 私有变量，用来存放声音播放器组件
    private AudioSource audioSource;

    // Awake函数在游戏对象被唤醒时执行一次，比Start更早
    void Awake()
    {
        // 获取附加在同一个游戏对象上的AudioSource组件
        audioSource = GetComponent<AudioSource>();
    }

    // 当鼠标在这个物体的碰撞体上被按下时，Unity会自动调用这个函数
    // 前提是物体有Collider 2D，并且摄像机有Physics 2D Raycaster
    void OnMouseDown()
    {
        // 调用Invoke函数，它会在'delay'秒后，执行名为"PlaySound"的函数
        Invoke("PlaySound", delay);
    }

    // 这是一个专门用来播放声音的函数
    void PlaySound()
    {
        // 检查一下audioSource是否存在，以防万一
        if (audioSource != null)
        {
            // 播放声音
            audioSource.Play();
        }
    }
}