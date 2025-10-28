using UnityEngine;

public class CatFootstepSounds : MonoBehaviour
{
    // 声明一个Audio Source变量，用来存放我们的“发声器”
    private AudioSource audioSource;

    // 创建一个公开的AudioClip变量，这样我们就能在Inspector里
    // 把“溅水声”的音效文件拖拽给它。
    public AudioClip waterSplashSound;

    void Start()
    {
        // 在游戏开始时，自动获取附加在同一个对象上的Audio Source组件
        audioSource = GetComponent<AudioSource>();
    }

    // 这是一个公开的函数，我们将让动画事件来调用它！
    // 函数名可以任意取，但要清晰易懂。
    public void PlayWaterSplashSound()
    {
        // 检查一下，确保我们已经指定了溅水声的音效文件
        if (waterSplashSound != null)
        {
            // 使用PlayOneShot来播放音效。
            // 这个方法非常适合播放脚步、枪声等短促、可能重叠的音效。
            audioSource.PlayOneShot(waterSplashSound);
        }
    }
}