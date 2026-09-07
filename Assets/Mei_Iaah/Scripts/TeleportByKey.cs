using UnityEngine;

public class TeleportByKey : MonoBehaviour
{
    [Header("순간이동 위치 (인스펙터에서 지정)")]
    public Transform point0;
    public Transform point1;
    public Transform point2;
    public Transform point3;
    public Transform point4;
    public Transform point5;

    private CharacterController controller;

    void Awake()
    {
        controller = GetComponent<CharacterController>();
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Alpha1))
            TeleportTo(point0);
        if (Input.GetKeyDown(KeyCode.Alpha2))
            TeleportTo(point1);
        if (Input.GetKeyDown(KeyCode.Alpha3))
            TeleportTo(point2);
        if (Input.GetKeyDown(KeyCode.Alpha4))
            TeleportTo(point3);
        if (Input.GetKeyDown(KeyCode.Alpha5))
            TeleportTo(point4);
        if (Input.GetKeyDown(KeyCode.Alpha6))
            TeleportTo(point5);
    }

    private void TeleportTo(Transform target)
    {
        if (target == null)
        {
            Debug.LogWarning("⚠️ 지정된 위치가 없습니다!");
            return;
        }

        // CharacterController 사용 시 순간이동 시점에 비활성화
        if (controller != null)
            controller.enabled = false;

        transform.position = target.position;

        // 다시 활성화
        if (controller != null)
            controller.enabled = true;

        Debug.Log($"✨ {target.name} 위치로 순간이동!");
    }
}
