using UnityEngine;

public class PickupKey : MonoBehaviour
{
    private Inventory inventory;
    private bool playerInRange = false;

    void Start()
    {
        // 자동으로 플레이어 Inventory 가져오기
        inventory = GameObject.FindWithTag("Player").GetComponent<Inventory>();
    }

    void Update()
    {
        if (playerInRange && Input.GetKeyDown(KeyCode.E))
        {
            Debug.Log("열쇠 획득 시도 중...");

            inventory.AddKey();  // 메서드 사용

            gameObject.SetActive(false);  // 아이템 비활성화

            Debug.Log("열쇠 획득 완료!");
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = true;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = false;
        }
    }
}
