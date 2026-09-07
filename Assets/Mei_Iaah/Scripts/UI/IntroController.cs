using System.Collections;
using UnityEngine;
using UnityEngine.Video;

public class IntroController : MonoBehaviour
{
    public VideoPlayer videoPlayer;
    public GameObject mainTitleUI;

    public AudioSource mainBGM;
    public AudioSource introAudioSource;

    public event System.Action OnIntroEnd;

    private bool isPlayingIntro = false;
    private bool loadGameAfterIntro = false; // ✅ 인트로 후 씬 이동 여부

    public void PlayIntro(bool loadGame = false)
    {
        if (isPlayingIntro) return;

        loadGameAfterIntro = loadGame; // ✅ 구분 플래그 설정
        StartCoroutine(PlayIntroRoutine());
    }

    private IEnumerator PlayIntroRoutine()
    {
        isPlayingIntro = true;
        mainTitleUI.SetActive(false);

        if (mainBGM != null && mainBGM.isPlaying)
            mainBGM.Pause();

        if (introAudioSource != null)
        {
            videoPlayer.audioOutputMode = VideoAudioOutputMode.AudioSource;
            videoPlayer.SetTargetAudioSource(0, introAudioSource);
        }

        videoPlayer.Play();
        if (introAudioSource != null) introAudioSource.Play();

        videoPlayer.loopPointReached += OnVideoEnd;

        while (isPlayingIntro)
        {
            if (Input.GetKeyDown(KeyCode.Escape))
            {
                SkipIntro();
                yield break;
            }
            yield return null;
        }
    }

    private void OnVideoEnd(VideoPlayer vp)
    {
        vp.loopPointReached -= OnVideoEnd;
        EndIntro();
    }

    public void SkipIntro()
    {
        if (!isPlayingIntro) return;

        if (videoPlayer.isPlaying) videoPlayer.Stop();
        if (introAudioSource != null && introAudioSource.isPlaying) introAudioSource.Stop();

        EndIntro();
    }

    private void EndIntro()
    {
        isPlayingIntro = false;

        if (introAudioSource != null && introAudioSource.isPlaying)
            introAudioSource.Stop();

        if (mainBGM != null)
            mainBGM.Play();

        // ✅ "인트로 버튼"으로 본 경우에만 UI 복원
        if (!loadGameAfterIntro)
            mainTitleUI.SetActive(true);

        // ✅ "뉴게임"의 경우에는 UI 안 보이고 바로 게임 로드
        if (loadGameAfterIntro)
            OnIntroEnd?.Invoke();
    }
}
