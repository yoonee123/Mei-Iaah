using UnityEngine;

public class LockManager : MonoBehaviour
{
    [Header("휠 설정")]
    public LockWheel[] wheels;  // D, O, N, E 순서대로
    private Vector3[] correctRotations = new Vector3[]
    {
        new Vector3(0f, 180f, 0f),   // D
        new Vector3(0f, 0f, 0f),     // O
        new Vector3(0f, 315f, 0f),   // N
        new Vector3(0f, 225f, 0f)    // E
    };

    [Header("판별 설정")]
    public float angleTolerance = 1f; // 각 축 허용 오차
    private bool isUnlocked = false;

    [Header("서랍 설정")]
    public Transform drawer;          
    public float drawerOpenZ = -17.27f; 
    public float drawerOpenSpeed = 2f;  
    private bool openDrawer = false;

    [Header("카메라 설정")]
    public Camera mainCamera;
    public Camera uiCamera;

    [Header("플레이어 컨트롤")]
    public MonoBehaviour playerMovementScript;
    public MonoBehaviour cameraLookScript;

    [Header("조명 설정")]
    public Light[] roomLights; // 깜빡일 조명

    [Header("해제 시 활성화할 오브젝트")]
    public GameObject objectToActivate; // ✅ 추가된 부분
    public AudioClip SuccessSound;
    public AudioSource audioSource;

    void Update()
    {
        if (!isUnlocked)
            CheckLock();

        // 서랍 이동 처리 (z축만)
        if (openDrawer && drawer != null)
        {
            Vector3 targetPos = new Vector3(drawer.position.x, drawer.position.y, drawerOpenZ);
            drawer.position = Vector3.MoveTowards(drawer.position, targetPos, drawerOpenSpeed * Time.deltaTime);
        }
    }

    private void CheckLock()
    {
        bool allCorrect = true;

        for (int i = 0; i < wheels.Length; i++)
        {
            Vector3 current = wheels[i].transform.localEulerAngles;
            if (!IsRotationCorrect(current, correctRotations[i]))
            {
                allCorrect = false;
                break;
            }
        }

        if (allCorrect)
        {
            foreach (var wheel in wheels)
                wheel.LockWheelRotation();

            isUnlocked = true;
            Debug.Log("자물쇠 해제!");

            // 카메라 전환
            if (mainCamera != null && uiCamera != null)
            {
                uiCamera.enabled = false;
                mainCamera.enabled = true;
            }

            // 플레이어 움직임, 카메라 컨트롤 복원
            UnlockPlayerControls();

            // 서랍 열기
            if (drawer != null)
                openDrawer = true;

            // 🔴 빨간색 깜빡임 조명 실행
            if (roomLights != null && roomLights.Length > 0)
                StartCoroutine(FlickerRedLights());

            // ✅ 특정 오브젝트 활성화
            if (objectToActivate != null)
            {
                objectToActivate.SetActive(true);
                Debug.Log($"오브젝트 {objectToActivate.name} 활성화됨!");
            }
        }
    }

    private bool IsRotationCorrect(Vector3 current, Vector3 target)
    {
        float dx = Mathf.Abs(Mathf.DeltaAngle(current.x, target.x));
        float dy = Mathf.Abs(Mathf.DeltaAngle(current.y, target.y));
        float dz = Mathf.Abs(Mathf.DeltaAngle(current.z, target.z));

        return dx <= angleTolerance && dy <= angleTolerance && dz <= angleTolerance;
    }

    private void UnlockPlayerControls()
    {
        if (playerMovementScript != null)
            playerMovementScript.enabled = true;

        if (cameraLookScript != null)
            cameraLookScript.enabled = true;

        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;

        if (audioSource != null)
            audioSource.PlayOneShot(SuccessSound);
    }

    // 🔴 빨간색 깜빡임 조명
    private System.Collections.IEnumerator FlickerRedLights()
    {
        float flickerTime = 1.2f;
        float timer = 0f;

        // 원래 색상과 강도 저장
        Color[] originalColors = new Color[roomLights.Length];
        float[] originalIntensities = new float[roomLights.Length];
        for (int i = 0; i < roomLights.Length; i++)
        {
            originalColors[i] = roomLights[i].color;
            originalIntensities[i] = roomLights[i].intensity;
        }

        bool toggle = false;
        while (timer < flickerTime)
        {
            timer += Time.deltaTime;
            toggle = !toggle;

            for (int i = 0; i < roomLights.Length; i++)
            {
                roomLights[i].color = toggle ? Color.red : originalColors[i];
                roomLights[i].intensity = toggle ? 3f : originalIntensities[i];
            }

            yield return new WaitForSeconds(0.1f);
        }

        // 깜빡임 끝난 후 원래 색과 강도로 복원
        for (int i = 0; i < roomLights.Length; i++)
        {
            roomLights[i].color = Color.red;
            roomLights[i].intensity = 5.4f;
        }
    }
}
