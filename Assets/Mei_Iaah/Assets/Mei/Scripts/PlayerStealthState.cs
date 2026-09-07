using UnityEngine;

public class PlayerStealthState : MonoBehaviour
{
    public bool IsInBush { get; private set; } = false;
    public bool IsSmall { get; private set; } = false;

    // 수풀 감지
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Bush"))
            IsInBush = true;
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Bush"))
            IsInBush = false;
    }

    // 스케일 변경 시 호출
    public void SetSmall(bool small)
    {
        IsSmall = small;
    }

    // AI가 이걸로 “보이는지” 판단 가능
    public bool IsHidden()
    {
        return IsInBush && IsSmall;
    }
}
