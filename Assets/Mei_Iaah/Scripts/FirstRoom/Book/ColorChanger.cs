using UnityEngine;
using UnityEngine.UI;

public class ColorChanger : MonoBehaviour
{
    private Button button;
    private Image buttonImage;

    [Header("효과음 설정")]
    public AudioClip clickSound;
    public AudioSource audioSource;

    private Color[] colors = new Color[]
    {
        Color.red,
        new Color(1f, 0.5f, 0f),
        Color.yellow,
        Color.green,
        Color.blue,
        new Color(0f, 0.5f, 1f),
        new Color(0.5f, 0f, 1f),
        Color.black,
        Color.white
    };

    private int currentIndex = 0;

    void Start()
    {
        button = GetComponent<Button>();
        buttonImage = GetComponent<Image>();

        if (button != null)
            button.onClick.AddListener(ChangeColor);
    }

    void ChangeColor()
    {
        buttonImage.color = colors[currentIndex];
        currentIndex = (currentIndex + 1) % colors.Length;

        // ✅ 버튼 클릭 효과음
        if (audioSource != null && clickSound != null)
            audioSource.PlayOneShot(clickSound);
    }
}
