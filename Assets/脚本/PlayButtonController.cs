using UnityEngine;
using System.Collections;

public class PlayButtonController : MonoBehaviour
{
    [Header("小猫动画控制（仅触发动画，不控制移动）")]
    public Animator catAnimator;

    [Header("天空元素")]
    public GameObject moon;
    public GameObject stars;
    public GameObject cloud1;
    public GameObject cloud2;
    public GameObject cloud3;
    public GameObject cloud4;

    [Header("移动参数")]
    public float moveSpeed = 2f;
    public float moveDuration = 5f;

    private bool isPlaying = false;

    public void OnPlayClicked()
    {
        if (isPlaying) return;

        isPlaying = true;

        // 小猫动画触发
        if (catAnimator != null)
        {
            catAnimator.SetTrigger("StartRun");
        }

        // 启动移动
        StartCoroutine(MoveSkyObjects());
    }

    private IEnumerator MoveSkyObjects()
    {
        // 记录初始位置
        Vector3 moonStart = moon.transform.position;
        Vector3 starStart = stars.transform.position;
        Vector3 c1Start = cloud1.transform.position;
        Vector3 c2Start = cloud2.transform.position;
        Vector3 c3Start = cloud3.transform.position;
        Vector3 c4Start = cloud4.transform.position;

        float elapsed = 0f;

        while (elapsed < moveDuration)
        {
            float moveX = moveSpeed * Time.deltaTime;

            moon.transform.Translate(moveX, 0, 0);
            stars.transform.Translate(moveX * 1.2f, 0, 0);
            cloud1.transform.Translate(moveX * 0.8f, 0, 0);
            cloud2.transform.Translate(moveX * 0.9f, 0, 0);
            cloud3.transform.Translate(moveX * 0.7f, 0, 0);
            cloud4.transform.Translate(moveX * 0.6f, 0, 0);

            elapsed += Time.deltaTime;
            yield return null;
        }

        // 回到初始位置
        moon.transform.position = moonStart;
        stars.transform.position = starStart;
        cloud1.transform.position = c1Start;
        cloud2.transform.position = c2Start;
        cloud3.transform.position = c3Start;
        cloud4.transform.position = c4Start;

        isPlaying = false;
    }
}
