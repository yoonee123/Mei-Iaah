using UnityEngine;
using System.Collections;

public class Inventory : MonoBehaviour
{
    // 아이템 상태
    public bool hasKey = false;
    public bool hasVision = false;
    public bool hasBelt = false;
    public bool hasRocket = false;

    [Header("UI 설정 (Vision 전용)")]
    public GameObject[] VisionUIObjects; // Inspector에서 UI 오브젝트 할당

    [Header("UI 설정 (Belt 전용)")]
    public GameObject[] BeltUIObjects; // Inspector에서 UI 오브젝트 할당
    public float uiDelay = 0.5f;       // UI 활성화 지연 시간

    [Header("비활성화 오브젝트")]
    public GameObject UnActivateFlash;
    public GameObject UnActivateBelt;

    // 키 관련
    public void AddKey()
    {
        hasKey = true;
        Debug.Log("키를 획득했습니다!");
    }

    public void RemoveKey()
    {
        hasKey = false;
        Debug.Log("키를 잃었습니다.");
    }

    // 특수 아이템 관련
    public void AddVision()
    {
        hasVision = true;
        UnActivateFlash.SetActive(false);
        Debug.Log("특수 아이템(시야)을 획득했습니다!");
        StartCoroutine(ActivateUIWithDelay(VisionUIObjects));
    }

    public void RemoveVision()
    {
        hasVision = false;
        Debug.Log("특수 아이템(시야)을 잃었습니다.");
    }

    // 벨트 관련 + UI 활성화
    public void AddBelt()
    {
        if (!hasBelt)
        {
            hasBelt = true;
            UnActivateBelt.SetActive(false);
            Debug.Log("벨트를 획득했습니다!");
            StartCoroutine(ActivateUIWithDelay(BeltUIObjects));
        }
    }

    public void RemoveBelt()
    {
        hasBelt = false;
        Debug.Log("벨트를 잃었습니다.");
    }

    private IEnumerator ActivateUIWithDelay(GameObject[] targetUI)
    {
        yield return new WaitForSeconds(uiDelay);

        foreach (var obj in targetUI)
        {
            if (obj != null)
                obj.SetActive(true);
        }
    }

    // 🚀 로켓 관련
    public void AddRocket()
    {
        hasRocket = true;
        Debug.Log("로켓을 획득했습니다! 점프력이 2배로 상승합니다!");
    }

    public void RemoveRocket()
    {
        hasRocket = false;
        Debug.Log("로켓을 잃었습니다. 점프력이 원래대로 돌아옵니다.");
    }
}
