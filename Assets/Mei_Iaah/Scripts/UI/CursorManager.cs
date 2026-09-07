using UnityEngine;

public class CursorManager : MonoBehaviour
{
    private void Start()
    {
        // 메인타이틀 씬에서 커서 강제 활성화
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
    }
}