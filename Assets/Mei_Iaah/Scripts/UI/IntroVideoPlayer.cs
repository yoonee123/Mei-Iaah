using UnityEngine;
using UnityEngine.Video;
using UnityEngine.SceneManagement;

public class IntroVideoPlayer : MonoBehaviour
{
    public VideoPlayer videoPlayer;

    void Start()
    {
        // 영상이 끝났을 때 이벤트 연결
        videoPlayer.loopPointReached += OnVideoEnd;
    }

    void Update()
    {
        // ESC 키 누르면 스킵
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            SkipVideo();
        }
    }

    void OnVideoEnd(VideoPlayer vp)
    {
        LoadMainTitle();
    }

    void SkipVideo()
    {
        // 영상 중지하고 바로 메인타이틀로
        videoPlayer.Stop();
        LoadMainTitle();
    }

    void LoadMainTitle()
    {
        SceneManager.LoadScene("MainTitle");
    }
}
