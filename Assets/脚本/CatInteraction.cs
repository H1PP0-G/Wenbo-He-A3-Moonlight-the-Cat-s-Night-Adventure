using UnityEngine;

public class CatInteraction : MonoBehaviour
{
    // --- 你原来的变量放在这里 ---
    public AudioClip meowSound; // 在Inspector中拖入声音文件
    public Sprite clickedImage; // 在Inspector中拖入点击后要换的图片

    private AudioSource catAudioSource;
    private SpriteRenderer catSpriteRenderer;
    private Sprite originalImage; // 用来保存原始图片

    void Start()
    {
        // 获取组件，这是个好习惯
        catAudioSource = GetComponent<AudioSource>();
        if (catAudioSource == null)
        {
            // 如果猫身上没有AudioSource，就自动加一个
            catAudioSource = gameObject.AddComponent<AudioSource>();
        }

        catSpriteRenderer = GetComponent<SpriteRenderer>();
        if (catSpriteRenderer != null)
        {
            originalImage = catSpriteRenderer.sprite; // 保存一下原始图片
        }
    }

    // ===============================================================
    //           !!! 这是给按钮调用的关键函数 !!!
    // 1. 必须是 public
    // 2. 返回值必须是 void
    // 3. 必须没有参数 ()
    // ===============================================================
    public void TriggerCatAction()
    {
        // 播放声音
        if (meowSound != null && catAudioSource != null)
        {
            catAudioSource.PlayOneShot(meowSound);
        }

        // 更换图像
        if (clickedImage != null && catSpriteRenderer != null)
        {
            catSpriteRenderer.sprite = clickedImage;
        }

        // 在控制台打印一句话，方便我们测试按钮是否真的调用了函数
        Debug.Log("TriggerCatAction函数被成功调用！");
    }

    // 你原来点击猫身体的代码可以保留，让它也去调用上面那个新函数
    void OnMouseDown()
    {
        TriggerCatAction();
    }
}