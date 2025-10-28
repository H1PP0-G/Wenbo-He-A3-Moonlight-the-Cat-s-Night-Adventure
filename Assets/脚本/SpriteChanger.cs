using UnityEngine;
using UnityEngine.UI;

public class SpriteChanger : MonoBehaviour
{
    public Image button;                 // 按钮 (可选)
    public SpriteRenderer targetSprite;  // 要改变图像的 Sprite Renderer
    public Sprite newSprite;             // 新的图片
    public AudioSource soundEffect;      // 音效

    public void ChangeImage()
    {
        if (targetSprite != null && newSprite != null)
        {
            targetSprite.sprite = newSprite;   // 改变图像
        }

        if (soundEffect != null)
        {
            soundEffect.Play();                // 播放声音
        }
    }
}
