using UnityEngine;

public class GameBGMPlayer : MonoBehaviour
{
    public static GameBGMPlayer Instance;

    public AudioSource bgmSource;

    private void Awake()
    {
        Instance = this;  // 싱글톤이지만 DontDestroyOnLoad를 쓰지 않는다
    }

    private void Start()
    {
        if (bgmSource != null)
        {
            bgmSource.loop = true;   // 끝나면 자동 반복
            bgmSource.Play();        // 게임 시작 시 재생
        }
    }

    public void PauseBGM()
    {
        if (bgmSource != null)
            bgmSource.Pause();
    }

    public void ResumeBGM()
    {
        if (bgmSource != null)
            bgmSource.UnPause();
    }

    public void StopBGM()
    {
        if (bgmSource != null)
            bgmSource.Stop();
    }
}
