using UnityEngine;
using TMPro;

[RequireComponent(typeof(AudioSource))]
public class SubtitlePlayer : MonoBehaviour
{
    public AudioSource audioSource;          // 拖入 Audio Source（也可以留空脚本自动获取）
    public TextMeshProUGUI subtitleText;     // 拖入 Canvas 下的 SubtitleText
    [Tooltip("按顺序填写每句字幕文本")]
    public string[] subtitles;               // 每句字幕
    [Tooltip("对应每句字幕出现的时间点（单位：秒），长度与 subtitles 一致")]
    public float[] subtitleTimes;            // 每句出现的时间（秒）

    public bool playOnStart = false;         // 是否在 Start 时自动播放

    private int currentIndex = 0;
    private bool isPlaying = false;

    void Reset()
    {
        // 若没有显式拖入，尝试自动获取
        audioSource = GetComponent<AudioSource>();
    }

    void Start()
    {
        if (audioSource == null) audioSource = GetComponent<AudioSource>();
        if (subtitleText != null) subtitleText.text = "";

        // 简单检查输入合法性
        if (subtitles != null && subtitleTimes != null)
        {
            if (subtitles.Length != subtitleTimes.Length)
            {
                Debug.LogWarning("SubtitlePlayer: subtitles 与 subtitleTimes 长度不一致！");
            }
        }

        if (playOnStart)
            Play();
    }

    void Update()
    {
        if (!isPlaying || audioSource == null) return;

        // 防越界检查
        if (currentIndex < subtitleTimes.Length)
        {
            if (audioSource.time >= subtitleTimes[currentIndex])
            {
                // 显示当前字幕（替换或追加按需求）
                subtitleText.text = subtitles[currentIndex];
                currentIndex++;
            }
        }
    }

    // 外部调用开始播放音频（可绑定按钮）
    public void Play()
    {
        if (audioSource == null) return;
        audioSource.Play();
        isPlaying = true;
        currentIndex = 0;
        if (subtitleText != null) subtitleText.text = "";
    }

    // 外部调用停止
    public void Stop()
    {
        if (audioSource == null) return;
        audioSource.Stop();
        isPlaying = false;
        currentIndex = 0;
        if (subtitleText != null) subtitleText.text = "";
    }
}
