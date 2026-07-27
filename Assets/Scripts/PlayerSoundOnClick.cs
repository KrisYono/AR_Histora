using UnityEngine;

public class PlaySoundOnClick : MonoBehaviour
{
    private AudioSource audioSource;

    void Start()
    {
        // 获取 AudioSource 组件
        audioSource = GetComponent<AudioSource>();
    }

    void OnMouseDown()
    {
        // 检查音频是否正在播放，如果没有播放则播放音频
        if (!audioSource.isPlaying)
        {
            audioSource.Play();
        }
    }
}