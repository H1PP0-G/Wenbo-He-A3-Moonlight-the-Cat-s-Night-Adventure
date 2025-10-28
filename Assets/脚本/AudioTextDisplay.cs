using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class AudioTextDisplay : MonoBehaviour
{
    public AudioSource audioSource;      // 拖入你的语音MP3
    public Text subtitleText;            // 拖入显示文字的Text
    [TextArea(3,10)]
    public string fullText;              // 要显示的全部文本
    public float typingSpeed = 0.05f;    // 每个字出现的间隔时间

    void Start()
    {
        StartCoroutine(PlayAudioWithText());
    }

    IEnumerator PlayAudioWithText()
    {
        // 播放语音
        if (audioSource != null)
            audioSource.Play();

        // 逐字显示文本
        subtitleText.text = "";
        foreach (char c in fullText)
        {
            subtitleText.text += c;
            yield return new WaitForSeconds(typingSpeed);
        }

        // 等待音频播放完
        yield return new WaitForSeconds(audioSource.clip.length);
    }
}
