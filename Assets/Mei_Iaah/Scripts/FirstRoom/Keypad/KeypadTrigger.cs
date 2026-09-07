using UnityEngine;

public class KeypadTrigger : MonoBehaviour
{
    public GameObject keypadUI;
    private bool isUIActive = false;
    private bool isPlayerInRange = false;

    void Update()
    {
        if (isPlayerInRange && Input.GetKeyDown(KeyCode.E))
        {
            isUIActive = !isUIActive;

            if (isUIActive)
                UIManager.Instance.OpenUI(keypadUI);
            else
                UIManager.Instance.CloseUI(keypadUI);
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
                UIManager.Instance.CloseUI(keypadUI);
            }
        }
    }
}
