using UnityEngine;

public class TutorialTrigger : MonoBehaviour
{
    public GameObject uiToToggle;

    private bool isPlayerInRange = false;
    private bool isUIActive = false;

    // 🔥 이 변수: 처음 한 번만 자동으로 튜토리얼 UI를 켜기 위한 용도
    private bool tutorialShown = false;

    public AudioClip planeSound;
    public AudioSource audioSource;

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        isPlayerInRange = true;

        // 🔥 처음 들어온 순간 단 한 번만 자동으로 UI 켜기
        if (!tutorialShown)
        {
            tutorialShown = true;
            isUIActive = true;

            UIManager.Instance.OpenUI(uiToToggle);

            if (audioSource != null && planeSound != null)
                audioSource.PlayOneShot(planeSound);

            return; // 자동 실행 후 아래 상호작용 로직은 스킵
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        isPlayerInRange = false;

        // 트리거 나가면 UI 끄기
        if (isUIActive)
        {
            isUIActive = false;
            UIManager.Instance.CloseUI(uiToToggle);
        }
    }

    private void Update()
    {
        // 플레이어 범위 안 + 이미 튜토리얼을 봤을 때만 E로 열기 가능
        if (isPlayerInRange && tutorialShown)
        {
            if (Input.GetKeyDown(KeyCode.E))
            {
                isUIActive = !isUIActive;

                if (isUIActive)
                {
                    UIManager.Instance.OpenUI(uiToToggle);

                    if (audioSource != null && planeSound != null)
                        audioSource.PlayOneShot(planeSound);
                }
                else
                {
                    UIManager.Instance.CloseUI(uiToToggle);
                }
            }
        }
    }
}
