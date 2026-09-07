using System.Collections;
using UnityEngine;
using TMPro;

public class KeypadUI : MonoBehaviour
{
    public KeyResponder keyResponder;
    public TextMeshProUGUI inputText;
    public string currentInput = "";

    [SerializeField] private string correctCode = "1646";
    private bool isSolved = false;

    private Coroutine currentCoroutine = null;

    [Header("효과음 설정")]
    public AudioSource audioSource;
    public AudioClip clickSound;     // 숫자 버튼 클릭
    public AudioClip successSound;   // 정답
    public AudioClip failSound;      // 오답

    void Start()
    {
        if (keyResponder == null)
            keyResponder = FindObjectOfType<KeyResponder>();
    }

    public void OnButtonClick(string number)
    {
        if (isSolved || string.IsNullOrEmpty(number) ||
            currentInput.Length + number.Length > correctCode.Length)
            return;

        currentInput += number;
        if (inputText != null)
            inputText.text = currentInput;

        // ✅ 버튼 클릭 효과음
        if (audioSource != null && clickSound != null)
            audioSource.PlayOneShot(clickSound);
    }

    public void OnEnter()
    {
        if (isSolved) return;

        if (currentInput == correctCode)
        {
            isSolved = true;

            if (inputText != null)
                inputText.color = Color.green;

            // ✅ 정답 효과음
            if (audioSource != null && successSound != null)
                audioSource.PlayOneShot(successSound);

            keyResponder?.Activate();
        }
        else
        {
            // ✅ 오답 효과음
            if (audioSource != null && failSound != null)
                audioSource.PlayOneShot(failSound);

            if (currentCoroutine != null)
                StopCoroutine(currentCoroutine);

            currentCoroutine = StartCoroutine(WrongInputEffect());
        }
    }

    private IEnumerator WrongInputEffect()
    {
        if (inputText != null)
            inputText.color = Color.red;
        yield return new WaitForSeconds(1f);

        currentInput = "";
        if (inputText != null)
        {
            inputText.text = currentInput;
            inputText.color = Color.black;
        }

        currentCoroutine = null;
    }

    private void OnDisable()
    {
        // UI가 꺼질 때 안전하게 초기화
        if (currentCoroutine != null)
        {
            StopCoroutine(currentCoroutine);
            currentCoroutine = null;
        }

        currentInput = "";
        if (inputText != null)
        {
            inputText.text = currentInput;
            inputText.color = Color.black;
        }
    }
}
