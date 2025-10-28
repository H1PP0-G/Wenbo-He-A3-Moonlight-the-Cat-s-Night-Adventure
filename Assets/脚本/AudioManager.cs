using UnityEngine;

public class AudioManager : MonoBehaviour
{
    // 在Inspector中拖入播放背景音乐的AudioSource
    public AudioSource backgroundMusicSource;

    // 在Inspector中拖入你的两个按钮对象
    public GameObject musicOnButton;
    public GameObject musicOffButton;

    // 游戏开始时调用
    void Start()
    {
        // 默认让音乐开始播放
        PlayMusic();
    }

    // =========================================================
    // ↓↓↓ 这是给 “Music On” 按钮调用的函数 ↓↓↓
    // =========================================================
    public void PlayMusic()
    {
        // 播放音乐
        if (backgroundMusicSource != null && !backgroundMusicSource.isPlaying)
        {
            backgroundMusicSource.Play();
        }

        // 显示“关”按钮，隐藏“开”按钮
        if (musicOnButton != null) musicOnButton.SetActive(false);
        if (musicOffButton != null) musicOffButton.SetActive(true);

        Debug.Log("音乐已开启");
    }

    // =========================================================
    // ↓↓↓ 这是给 “Music Off” 按钮调用的函数 ↓↓↓
    // =========================================================
    public void StopMusic()
    {
        // 停止音乐 (用Pause更好，可以从原位继续)
        if (backgroundMusicSource != null)
        {
            backgroundMusicSource.Pause();
        }

        // 显示“开”按钮，隐藏“关”按钮
        if (musicOnButton != null) musicOnButton.SetActive(true);
        if (musicOffButton != null) musicOffButton.SetActive(false);

        Debug.Log("音乐已关闭");
    }
}