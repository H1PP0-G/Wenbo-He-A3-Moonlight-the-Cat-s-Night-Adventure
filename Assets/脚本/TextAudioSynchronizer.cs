using UnityEngine;
using UnityEngine.UI; // 如果使用旧版 UI Text，则需要此行
using TMPro; // 如果使用 TextMeshPro，则需要此行
using System.Collections;

public class TextAudioSynchronizer : MonoBehaviour
{
    // 关联组件
    public AudioSource audioSource;
    public TMP_Text displayText; // 或者 public Text displayText;

    // 定义文本和对应的时间点
    [System.Serializable]
    public class Subtitle
    {
        public string text;
        public float time;
    }

    public Subtitle[] subtitles;

    void Start()
    {
        // 确保有音频源和文本组件
        if (audioSource == null || displayText == null)
        {
            Debug.LogError("请在 Inspector 中设置 AudioSource 和 DisplayText。");
            return;
        }

        // 开始同步协程
        StartCoroutine(SyncTextWithAudio());
    }

    IEnumerator SyncTextWithAudio()
    {
        // 等待音频开始播放
        yield return new WaitUntil(() => audioSource.isPlaying);

        int currentSubtitleIndex = 0;
        while (currentSubtitleIndex < subtitles.Length)
        {
            // 如果当前音频播放时间超过了下一句字幕的时间点
            if (audioSource.time >= subtitles[currentSubtitleIndex].time)
            {
                displayText.text = subtitles[currentSubtitleIndex].text;
                currentSubtitleIndex++;
            }
            yield return null; // 每帧检查一次
        }
    }

    // 你可以创建一个按钮来调用这个方法，从而开始播放
    public void Play()
    {
        if (audioSource != null)
        {
            audioSource.Play();
        }
    }
}