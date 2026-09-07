using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuController : MonoBehaviour
{
    public IntroController introController;

    private void Start()
    {
        if (introController != null)
            introController.OnIntroEnd += LoadGameScene;
    }

    private void OnDestroy()
    {
        if (introController != null)
            introController.OnIntroEnd -= LoadGameScene;
    }

    public void OnNewGame()
    {
        SaveSystem.ClearSave();
        if (introController != null)
        {
            introController.PlayIntro(true); // ✅ 인트로 후 게임 진입
        }
        else
        {
            LoadGameScene();
        }
    }

    public void OnIntroOnly()
    {
        if (introController != null)
        {
            introController.PlayIntro(false); // ✅ 인트로만 재생
        }
    }

    private void LoadGameScene()
    {
        StartCoroutine(LoadSceneAndSetPlayer());
    }

    private System.Collections.IEnumerator LoadSceneAndSetPlayer()
    {
        AsyncOperation asyncLoad = SceneManager.LoadSceneAsync("Mei_iaah_Scene");
        while (!asyncLoad.isDone)
            yield return null;

        GameObject player = GameObject.FindWithTag("Player");
        if (player != null)
        {
            Vector3? savedPos = SaveSystem.LoadPlayerPosition();
            if (savedPos.HasValue)
            {
                player.transform.position = savedPos.Value;
                Debug.Log($"Player 위치 적용: {savedPos.Value}");
            }
            else
            {
                Debug.Log("저장된 위치 없음. 기본 스폰 유지.");
            }
        }
    }

    public void OnContinue()
    {
        Vector3? savedPos = SaveSystem.LoadPlayerPosition();
        if (!savedPos.HasValue)
        {
            Debug.Log("저장된 데이터 없음! 새 게임 시작 필요");
            return;
        }

        LoadGameScene();
    }
}
