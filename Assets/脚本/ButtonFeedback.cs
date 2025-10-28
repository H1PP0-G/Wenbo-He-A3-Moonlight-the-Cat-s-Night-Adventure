using UnityEngine;
using UnityEngine.EventSystems;

[RequireComponent(typeof(AudioSource))]
public class ButtonFeedback : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    [Header("缩放效果")]
    public Vector3 pressedScale = new Vector3(0.95f, 0.95f, 0.95f); // 点击缩小比例
    private Vector3 originalScale;

    [Header("点击音效")]
    public AudioClip clickSound; // 点击音效

    private AudioSource audioSource;

    void Awake()
    {
        originalScale = transform.localScale;
        audioSource = GetComponent<AudioSource>();
    }

    // 按下按钮时
    public void OnPointerDown(PointerEventData eventData)
    {
        transform.localScale = pressedScale;

        // 播放音效
        if (clickSound != null && audioSource != null)
        {
            audioSource.PlayOneShot(clickSound);
        }
    }

    // 松开按钮时
    public void OnPointerUp(PointerEventData eventData)
    {
        transform.localScale = originalScale;
    }
}

