using UnityEngine;
using System.Collections;
using Controller;
using UnityEngine.UI;

public class TriggerForwarderTeleport : MonoBehaviour
{
    [Header("부모 AI 참조 (Optional)")]
    public CreatureAIInput parentAI;

    [Header("이동시킬 위치")]
    public Vector3 savedPosition = new Vector3(25.18f, -4.73f, -32.8f);

    [Header("페이드 설정")]
    public CanvasGroup fadeCanvas; // 화면 어둡게 만들 CanvasGroup
    public float fadeDuration = 1f; // 어두워지는 시간
    public float blackDelay = 1f;   // 어두운 상태 유지 시간

    private bool isTeleporting = false;

    private void OnTriggerEnter(Collider other)
    {
        if (isTeleporting) return;
        if (!other.CompareTag("Player")) return;

        StartCoroutine(TeleportWithFade(other));
    }

    private IEnumerator TeleportWithFade(Collider player)
    {
        isTeleporting = true;

        // ✅ 페이드 아웃 (화면 어둡게)
        if (fadeCanvas != null)
            yield return StartCoroutine(FadeTo(1f, fadeDuration));

        // ✅ 잠시 대기 (어두운 상태 유지)
        yield return new WaitForSeconds(blackDelay);

        // ✅ 플레이어 이동
        CharacterController controller = player.GetComponent<CharacterController>();
        if (controller != null)
        {
            controller.enabled = false;
            player.transform.position = savedPosition;
            controller.enabled = true;
        }
        else
        {
            player.transform.position = savedPosition;
        }

        Debug.Log($"💀 플레이어 사망 연출 후 텔레포트: {savedPosition}");

        // ✅ 부모 AI에게 알림 (선택사항)
        if (parentAI != null)
            parentAI.OnChildTriggerExit(player);

        // ✅ 페이드 인 (화면 밝게)
        if (fadeCanvas != null)
            yield return StartCoroutine(FadeTo(0f, fadeDuration));

        isTeleporting = false;
    }

    private IEnumerator FadeTo(float targetAlpha, float duration)
    {
        float startAlpha = fadeCanvas.alpha;
        float time = 0f;

        while (time < duration)
        {
            time += Time.deltaTime;
            fadeCanvas.alpha = Mathf.Lerp(startAlpha, targetAlpha, time / duration);
            yield return null;
        }

        fadeCanvas.alpha = targetAlpha;
    }
}
