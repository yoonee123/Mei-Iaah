using UnityEngine;
using UnityEngine.UI;

public class ColorPuzzleManager : MonoBehaviour
{
    public Button[] buttons;
    public Button enterButton;

    public GameObject currentUI;
    public GameObject nextUI;

    [Header("효과음 설정")]
    public AudioClip successSound;  // 정답 효과음
    public AudioSource audioSource;

    private bool isSolved = false;

    private Color[] correctColors = new Color[]
    {
        Color.blue,   // 왼쪽
        Color.white,  // 가운데
        Color.red     // 오른쪽
    };

    private void Start()
    {
        if (enterButton != null)
            enterButton.onClick.AddListener(CheckAnswer);
    }

    private void CheckAnswer()
    {
        if (isSolved) return;

        bool isCorrect = buttons != null && buttons.Length == correctColors.Length;
        for (int index = 0; isCorrect && index < buttons.Length; index++)
        {
            Image buttonImage = buttons[index] != null ? buttons[index].GetComponent<Image>() : null;
            isCorrect = buttonImage != null &&
                        ApproximatelyEqual(buttonImage.color, correctColors[index]);
        }

        if (isCorrect)
        {
            Debug.Log("정답입니다");

            // ✅ 정답 효과음 재생
            if (audioSource != null && successSound != null)
                audioSource.PlayOneShot(successSound);

            isSolved = true;

            if (currentUI != null)
                currentUI.SetActive(false);
            if (nextUI != null)
                nextUI.SetActive(true);
        }
        else
        {
            Debug.Log("정답이 아닙니다");
        }
    }

    bool ApproximatelyEqual(Color a, Color b, float tolerance = 0.05f)
    {
        return Mathf.Abs(a.r - b.r) < tolerance &&
               Mathf.Abs(a.g - b.g) < tolerance &&
               Mathf.Abs(a.b - b.b) < tolerance;
    }

    public bool IsPuzzleSolved()
    {
        return isSolved;
    }
}
