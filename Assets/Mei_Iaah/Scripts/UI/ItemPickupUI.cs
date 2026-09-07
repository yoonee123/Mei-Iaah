using UnityEngine;
using UnityEngine.UI;

public class ItemPickupUI : MonoBehaviour
{
    [Header("UI 이미지 설정")]
    public Image itemImage; // 표시할 아이템 이미지

    [Header("이동/효과 설정")]
    public float riseSpeed = 40f;   // 위로 올라가는 속도
    public float fadeSpeed = 1.5f;  // 사라지는 속도
    public float scaleUpSpeed = 0.4f; // 커지는 속도
    public AudioClip PickupSound; 
    public AudioSource audioSource;

    private float alpha = 1f;
    private Vector3 initialScale;

    void Start()
    {
        if (itemImage == null)
            itemImage = GetComponent<Image>();

        initialScale = transform.localScale;
        if (audioSource != null)
            audioSource.PlayOneShot(PickupSound);
    }

    void Update()
    {
        // 위로 살짝 상승
        transform.Translate(Vector3.up * riseSpeed * Time.deltaTime);

        // 점점 사라짐 (투명도 감소)
        alpha -= fadeSpeed * Time.deltaTime;
        itemImage.color = new Color(1f, 1f, 1f, alpha);

        // 살짝 커지는 효과
        transform.localScale = Vector3.Lerp(transform.localScale, initialScale * 1.1f, scaleUpSpeed * Time.deltaTime);

        // 완전히 투명해지면 제거
        if (alpha <= 0f)
            Destroy(gameObject);
    }
}
