using UnityEngine;

public class LampCollider : MonoBehaviour
{
    public GameObject object1; // 꺼질 오브젝트
    public GameObject object2; // 켜질 오브젝트

    private Inventory playerInventory;

    private void Start()
    {
        // 플레이어 Inventory 자동 가져오기
        playerInventory = GameObject.FindWithTag("Player").GetComponent<Inventory>();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && playerInventory != null && playerInventory.hasVision)
        {
            object1.SetActive(false);
            object2.SetActive(true);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player") && playerInventory != null && playerInventory.hasVision)
        {
            object1.SetActive(true);
            object2.SetActive(false);
        }
    }
}
