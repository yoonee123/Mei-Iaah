using UnityEngine;

public class PlaneTrigger : MonoBehaviour
{
    public GameObject uiToToggle;

    private bool isPlayerInRange = false;
    private bool isUIActive = false;
    public AudioClip PlaneSound; 
    public AudioSource audioSource;

    void Update()
    {
        if (isPlayerInRange && Input.GetKeyDown(KeyCode.E))
        {
            isUIActive = !isUIActive;

            if (isUIActive)
            {
                UIManager.Instance.OpenUI(uiToToggle);
                if (audioSource != null)
                audioSource.PlayOneShot(PlaneSound);
            }
            else
                UIManager.Instance.CloseUI(uiToToggle);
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
                UIManager.Instance.CloseUI(uiToToggle);
            }
        }
    }
}
