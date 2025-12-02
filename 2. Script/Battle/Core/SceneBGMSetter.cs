using UnityEngine;

public class SceneBGMSetter : MonoBehaviour
{
    [Header("이 씬에서 재생할 BGM")]
    public AudioClip bgmClip;
    public bool loop = true;

    private void Start()
    {
        if (SoundManager.Instance != null && bgmClip != null)
        {
            SoundManager.Instance.PlayBGM(bgmClip, loop);
        }
    }
}
