using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseMenu : MonoBehaviour
{
    public GameObject pausePanel;
    private bool isPaused = false;

    void Start()
    {
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;
    }

    void Update()
    {
        // 🔥 엔딩 중 ESC 완전 차단
        if (PauseBlocker.blockEscape)
            return;

        if (Input.GetKeyDown(KeyCode.Escape))
        {
            TogglePause();
        }
    }

    public void TogglePause()
    {
        isPaused = !isPaused;
        pausePanel.SetActive(isPaused);

        if (isPaused)
        {
            // 게임 일시정지
            Time.timeScale = 0f;

            // 커서 표시
            Cursor.visible = true;
            Cursor.lockState = CursorLockMode.None;

            // 🔊 BGM 일시정지
            GameBGMPlayer.Instance?.PauseBGM();
        }
        else
        {
            // 게임 재개
            Time.timeScale = 1f;

            // 커서 숨김
            Cursor.visible = false;
            Cursor.lockState = CursorLockMode.Locked;

            // 🔊 BGM 다시 재생
            GameBGMPlayer.Instance?.ResumeBGM();
        }
    }

    // Resume 버튼
    public void OnResumeButton()
    {
        TogglePause();
    }

    // 메인 메뉴 버튼
    public void OnMainMenuButton()
    {
        // 시간 정상화
        Time.timeScale = 1f;

        // 커서 표시
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;

        // 🔊 BGM 완전 정지
        GameBGMPlayer.Instance?.StopBGM();

        // 메인 타이틀 이동
        SceneManager.LoadScene("MainTitle");
    }
}
