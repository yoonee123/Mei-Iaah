using UnityEngine;
using System.Collections;

public class RocketPickup : MonoBehaviour
{
    public KeyCode pickupKey = KeyCode.E; // 상호작용 키
    private Inventory inventory;
    private GameObject nearRocket; // 근처 로켓 참조
    public GameObject[] uiObjects; // Inspector에서 2개 UI 오브젝트 할당
    public float uiDelay = 0.5f; // UI 활성화 지연 시간
    public AudioClip CloseSound;
    public AudioSource audioSource;

    private void Start()
    {
        // 플레이어의 Inventory 자동 참조
        inventory = GetComponent<Inventory>();
    }

    private void Update()
    {
        // E 키로 로켓 상호작용
        if (nearRocket != null && Input.GetKeyDown(pickupKey))
        {
            if (inventory != null && !inventory.hasRocket)
            {
                inventory.AddRocket();
                Destroy(nearRocket);
                nearRocket = null;

                Debug.Log("로켓을 획득했습니다!");

                // UI 활성화 지연 시작
                StartCoroutine(ActivateUIWithDelay());
            }
        }
    }

    private IEnumerator ActivateUIWithDelay()
    {
        yield return new WaitForSeconds(uiDelay);

        for (int i = 0; i < uiObjects.Length; i++)
        {
            if (uiObjects[i] != null)
                uiObjects[i].SetActive(true);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        // 로켓 근처에 있을 때
        if (other.CompareTag("Rocket"))
        {
            nearRocket = other.gameObject;
        }

        // 🚪 덕트 감지 — 플레이어가 직접 감지하도록 변경
        if (other.CompareTag("Duct"))
        {
            if (inventory != null && inventory.hasRocket)
            {
                inventory.RemoveRocket();
                if (audioSource != null)
                audioSource.PlayOneShot(CloseSound);
            }

            // Rack 이동
            GameObject Rack = GameObject.FindWithTag("Rack");
            if (Rack != null)
            {
                Vector3 localPos = Rack.transform.localPosition;
                localPos.x = -5.57f;
                Rack.transform.localPosition = localPos;
            }
        }
    }

    private void OnTriggerExit(Collider other)
    {
        // 로켓 근처에서 벗어날 때
        if (other.CompareTag("Rocket") && nearRocket == other.gameObject)
        {
            nearRocket = null;
        }
    }
}
