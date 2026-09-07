using UnityEngine;

public class WheelClickHandler : MonoBehaviour
{
    public Camera cam;
    public Transform player;
    public float interactDistance = 1.5f; // 자물쇠 회전 가능 거리 제한

    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            Ray ray = cam.ScreenPointToRay(Input.mousePosition);
            if (Physics.Raycast(ray, out RaycastHit hit))
            {
                float distance = Vector3.Distance(player.position, hit.point);
                if (distance > interactDistance)
                {
                    Debug.Log("❌ 너무 멀어서 자물쇠를 조작할 수 없습니다.");
                    return;
                }

                LockWheel wheel = hit.transform.GetComponentInParent<LockWheel>();
                if (wheel != null)
                    wheel.RotateWheel();
            }
        }
    }
}
