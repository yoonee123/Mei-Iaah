using UnityEngine;

public class DoorInteract : MonoBehaviour
{
    private Inventory inventory;
    public Transform doorHinge;
    public float openAngle = 90f;
    public float openSpeed = 2f;

    private bool isOpening = false;
    private bool isUsed = false; // 한 번만 열리게 막는 플래그
    private Quaternion targetRotation;

    public AudioClip OpenSound;
    public AudioSource audioSource;

    private void Start()
    {
        // 플레이어 Inventory 자동 가져오기
        GameObject player = GameObject.FindWithTag("Player");
        if (player != null)
            inventory = player.GetComponent<Inventory>();
    }

    private void OnTriggerStay(Collider other)
    {
        if (isUsed) return; // 이미 사용한 문이면 무시

        if (other.CompareTag("Player") && Input.GetKeyDown(KeyCode.E))
        {
            if (inventory != null && inventory.hasKey && doorHinge != null && !isOpening)
            {
                Debug.Log("문 열기!");
                // ✅ 정답 효과음 재생
                if (audioSource != null && OpenSound != null)
                    audioSource.PlayOneShot(OpenSound);
                targetRotation = Quaternion.Euler(0, openAngle, 0) * doorHinge.rotation;
                isOpening = true;
                isUsed = true; // 이제부터 다시는 열리지 않음
            }
        }
    }

    private void Update()
    {
        if (isOpening)
        {
            doorHinge.rotation = Quaternion.Slerp(doorHinge.rotation, targetRotation, Time.deltaTime * openSpeed);

            if (Quaternion.Angle(doorHinge.rotation, targetRotation) < 0.5f)
            {
                doorHinge.rotation = targetRotation;
                isOpening = false;
            }
        }
    }
}
