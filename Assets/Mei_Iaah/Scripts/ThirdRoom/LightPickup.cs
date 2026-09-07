using UnityEngine;

public class LightPickup : MonoBehaviour
{
    public KeyCode pickupKey = KeyCode.E;
    public string itemName = "Vision"; // 아이템 이름 (확장 가능)

    private bool isPlayerNearby = false;
    private Inventory playerInventory;

    private void Start()
    {
        // 플레이어 Inventory 자동 가져오기
        playerInventory = GameObject.FindWithTag("Player").GetComponent<Inventory>();
    }

    private void Update()
    {
        if (isPlayerNearby && Input.GetKeyDown(pickupKey))
        {
            if (playerInventory != null)
            {
                playerInventory.AddVision();
                Destroy(gameObject); // 월드에서 아이템 제거
                Debug.Log(itemName + "을(를) 획득했습니다!");
            }
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            isPlayerNearby = true;
            Debug.Log("아이템 근처에 있습니다. " + pickupKey + "키를 눌러서 획득하세요.");
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            isPlayerNearby = false;
        }
    }
}
