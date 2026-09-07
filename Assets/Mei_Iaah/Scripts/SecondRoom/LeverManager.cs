using UnityEngine;
using System.Collections;

public class LeverManager : MonoBehaviour
{
    public LeverController lever1;
    public LeverController lever2;
    public LeverController lever3;
    public Transform glassBox;
    public float riseSpeed = 0.4f;

    private bool shouldRise = false;
    private bool isRising = false;
    private bool hasPlayedSound = false; // ✅ 효과음 중복 방지용 플래그

    public AudioClip ElevateSound;
    public AudioSource audioSource;

    void Update()
    {
        if (!shouldRise)
        {
            // 레버 조합 조건 확인
            if (!lever1.IsDown && lever2.IsDown && lever3.IsDown)
            {
                shouldRise = true;
                isRising = true;
                hasPlayedSound = false; // 매번 초기화
            }
        }
        else if (isRising)
        {
            // ✅ 처음 상승할 때만 효과음 재생
            if (!hasPlayedSound)
            {
                if (audioSource != null && ElevateSound != null)
                    audioSource.PlayOneShot(ElevateSound);

                hasPlayedSound = true;
            }

            // 유리 상자 상승
            glassBox.position += Vector3.up * riseSpeed * Time.deltaTime;

            // 일정 높이에 도달하면 멈춤
            if (glassBox.position.y >= 4f)
            {
                glassBox.position = new Vector3(glassBox.position.x, 4f, glassBox.position.z);
                isRising = false;
                StartCoroutine(DeleteAfterDelay(1f));
            }
        }
    }

    private IEnumerator DeleteAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);
        Destroy(glassBox.gameObject);
    }
}
