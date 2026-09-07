using UnityEngine;
using System.Collections;

public class OutdoorTriggerHandler : MonoBehaviour
{
    [Header("필수 할당")]
    [SerializeField] private GameObject player;      // 레이어 변경할 플레이어
    [SerializeField] private GameObject targetObj;   // x 좌표 변경할 오브젝트 (Rack)

    [Header("x 좌표 이동 설정")]
    [SerializeField] private float delay = 1f;       // 이동 딜레이
    [SerializeField] private float xIncrease = 1f;   // 이동할 x 값
    [SerializeField] private float closeSpeed = 1f;  // 🔸 Rack이 닫히는 속도

    private bool hasMoved = false; // x좌표 이동 한 번만 실행

    public AudioClip CloseSound;
    public AudioSource audioSource;

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player"))
            return;

        // 1️⃣ 플레이어 레이어 Outdoor로 변경
        StartCoroutine(ChangePlayerLayerAndRefreshLight(player, "Outdoor"));

        // 2️⃣ Rack 닫기 (서서히 이동)
        if (!hasMoved && targetObj != null)
        {
            hasMoved = true;
            StartCoroutine(MoveXRackSmooth(targetObj, delay, xIncrease, closeSpeed));

            if (audioSource != null)
                audioSource.PlayOneShot(CloseSound);
        }

        // 3️⃣ 벨트 지급
        Inventory inventory = other.GetComponent<Inventory>();
        if (inventory != null && !inventory.hasBelt)
        {
            inventory.AddBelt();
            Debug.Log("OutdoorTriggerHandler: 벨트를 지급했습니다!");
        }
    }

    private void SetLayerRecursively(GameObject obj, int newLayer)
    {
        obj.layer = newLayer;
        foreach (Transform child in obj.transform)
        {
            SetLayerRecursively(child.gameObject, newLayer);
        }
    }

    private IEnumerator ChangePlayerLayerAndRefreshLight(GameObject obj, string layerName)
    {
        yield return null;

        int layer = LayerMask.NameToLayer(layerName);
        SetLayerRecursively(obj, layer);

        Renderer[] renderers = obj.GetComponentsInChildren<Renderer>();
        foreach (var rend in renderers)
        {
            rend.enabled = false;
            rend.enabled = true;
        }
    }

    // 🔸 기존 MoveXAfterDelay → Rack을 서서히 닫는 방식으로 변경
    private IEnumerator MoveXRackSmooth(GameObject obj, float delay, float xIncrease, float speed)
    {
        yield return new WaitForSeconds(delay);

        Vector3 startPos = obj.transform.position;
        Vector3 endPos = new Vector3(startPos.x + xIncrease, startPos.y, startPos.z);

        float t = 0f;
        while (t < 1f)
        {
            t += Time.deltaTime * speed;
            obj.transform.position = Vector3.Lerp(startPos, endPos, t);
            yield return null;
        }

        obj.transform.position = endPos;
    }
}
