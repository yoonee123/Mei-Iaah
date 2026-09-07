using UnityEngine;

public class CameraSwitcher : MonoBehaviour
{
    [Header("Cameras")]
    public Camera mainCamera;      // 메인 카메라
    public Camera uiCamera;        // UI 카메라

    [Header("Player Control")] 
    public MonoBehaviour playerMovementScript; // 플레이어 이동 스크립트
    public MonoBehaviour cameraLookScript;     // 카메라 회전 스크립트

    private bool usingUICamera = false; // 현재 어떤 카메라인지 상태 체크
    private bool canSwitch = false;     // 상호작용 범위 안에 있는지 체크

    void Start()
    {
        // 시작할 때 메인카메라만 켜두기
        mainCamera.enabled = true;
        uiCamera.enabled = false;
    }

    void Update()
    {
        if (canSwitch && Input.GetKeyDown(KeyCode.E))
        {
            usingUICamera = !usingUICamera; // 상태 반전

            if (usingUICamera)
                SwitchToUICamera();
            else
                SwitchToMainCamera();
        }
    }

    void SwitchToUICamera()
    {
        mainCamera.enabled = false;
        uiCamera.enabled = true;

        // 플레이어 움직임 & 카메라 회전 비활성화
        if (playerMovementScript != null) playerMovementScript.enabled = false;
        if (cameraLookScript != null) cameraLookScript.enabled = false;

        // 마우스 커서 활성화
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
    }

    void SwitchToMainCamera()
    {
        mainCamera.enabled = true;
        uiCamera.enabled = false;

        // 플레이어 움직임 & 카메라 회전 다시 켜기
        if (playerMovementScript != null) playerMovementScript.enabled = true;
        if (cameraLookScript != null) cameraLookScript.enabled = true;

        // 마우스 커서 숨기기
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            canSwitch = true;
            Debug.Log("상호작용 가능: E키를 눌러 카메라 전환");
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            canSwitch = false;
            Debug.Log("상호작용 범위를 벗어남");
        }
    }
}
