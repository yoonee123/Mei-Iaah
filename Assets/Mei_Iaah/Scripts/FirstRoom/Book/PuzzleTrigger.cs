using UnityEngine;

public class PuzzleTrigger : MonoBehaviour
{
    public GameObject currentUI;
    public GameObject nextUI;

    public ColorPuzzleManager puzzleManager;

    private bool isUIActive = false;
    private bool isPlayerInRange = false;

    public AudioClip PlaneSound;  
    public AudioSource audioSource;

    void Update()
    {
        if (isPlayerInRange && Input.GetKeyDown(KeyCode.E))
        {
            isUIActive = !isUIActive;

            if (puzzleManager.IsPuzzleSolved())
            {
                // 🔥 정답 퍼즐 UI 켜질 때만 효과음 재생
                if (isUIActive)
                {
                    UIManager.Instance.OpenUI(nextUI);

                    if (audioSource != null && PlaneSound != null)
                        audioSource.PlayOneShot(PlaneSound);
                }
                else
                {
                    UIManager.Instance.CloseUI(nextUI);
                }
            }
            else
            {
                if (isUIActive)
                    UIManager.Instance.OpenUI(currentUI);
                else
                    UIManager.Instance.CloseUI(currentUI);
            }
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
            isPlayerInRange = true;
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            isPlayerInRange = false;

            if (isUIActive)
            {
                isUIActive = false;

                if (puzzleManager.IsPuzzleSolved())
                    UIManager.Instance.CloseUI(nextUI);
                else
                    UIManager.Instance.CloseUI(currentUI);
            }
        }
    }
}
