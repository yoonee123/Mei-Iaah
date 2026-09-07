using System.Collections;
using UnityEngine;
using TMPro;

public class TypewriterEffect : MonoBehaviour
{
    public TextMeshProUGUI textUI;   // 타이핑될 TextMeshPro
    [TextArea] public string fullText; // 최종 출력할 문장
    public float typingSpeed = 0.05f; // 한 글자 출력 간격

    private Coroutine typingCoroutine;

    private void OnEnable()
    {
        // UI가 켜질 때 자동 실행
        StartTyping();
    }

    public void StartTyping()
    {
        if (typingCoroutine != null)
            StopCoroutine(typingCoroutine);

        typingCoroutine = StartCoroutine(TypeText());
    }

    IEnumerator TypeText()
    {
        textUI.text = ""; // 초기화

        for (int i = 0; i < fullText.Length; i++)
        {
            textUI.text += fullText[i];
            yield return new WaitForSeconds(typingSpeed);
        }
    }
}
