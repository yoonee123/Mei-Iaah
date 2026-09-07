using UnityEngine;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance;

    public MonoBehaviour playerMovementScript;
    public MonoBehaviour cameraLookScript;

    void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }

    public void OpenUI(GameObject ui)
    {
        ui.SetActive(true);
        SetPlayerControl(false);
        SetCursor(true);
    }

    public void CloseUI(GameObject ui)
    {
        ui.SetActive(false);
        SetPlayerControl(true);
        SetCursor(false);
    }

    void SetPlayerControl(bool isEnabled)
    {
        if (playerMovementScript != null)
            playerMovementScript.enabled = isEnabled;

        if (cameraLookScript != null)
            cameraLookScript.enabled = isEnabled;
    }

    void SetCursor(bool isVisible)
    {
        Cursor.visible = isVisible;
        Cursor.lockState = isVisible ? CursorLockMode.None : CursorLockMode.Locked;
    }
}
