using UnityEngine;

// 强制要求挂载此脚本的对象，也必须有一个AudioSource组件
[RequireComponent(typeof(AudioSource))] 
public class ClickToPlaySound : MonoBehaviour
{
    // 私有变量，用来存放声音播放器
    private AudioSource audioSource;

    void Start()
    {
        // 在游戏开始时，获取附加在同一个对象上的AudioSource组件
        audioSource = GetComponent<AudioSource>();
    }

    // 当鼠标在这个物体的碰撞体上被按下时，Unity会自动调用这个函数
    void OnMouseDown()
    {
        // 检查一下audioSource是否存在，以防万一
        if (audioSource != null)
        {
            // 播放声音！
            audioSource.Play();
        }
    }
}