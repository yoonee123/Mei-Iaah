using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;
using Controller;

public class SpaceshipEndingTrigger : MonoBehaviour
{
    public GameObject spaceship;
    public ParticleSystem rocketEffect;
    public Camera mainCamera;
    public Camera cockpitCamera;
    public Camera backViewCamera;
    public MonoBehaviour thirdPersonCam;

    [Header("Movement Settings")]
    public float liftSpeed = 5f;
    public float forwardSpeed = 30f;
    public float followSmooth = 2f;
    public float yRotateSpeed = 1f;
    public float xRotateSpeed = 1f;
    public float firstRotateAltitude = 35f;
    public float finalAltitude = 200f;
    public float cameraOrbitRadius = 10f;

    [Header("Camera Shake Settings")]
    public float shakeDuration = 2f;
    public float shakeMagnitude = 0.1f;
    public float shakeFrequency = 25f;

    [Header("Fade Settings")]
    public CanvasGroup fadeCanvas;
    public float fadeDuration = 1f;

    [Header("Space Background Settings")]
    public Material spaceSkybox;
    public float skyboxDelay = 5f;

    private bool isEnding = false;

    public AudioClip SpaceshipSound;
    public AudioClip BGMSound;
    public AudioSource audioSource;

    public static bool blockEscape = false;

    private void OnTriggerEnter(Collider other)
    {
        GameBGMPlayer.Instance?.StopBGM();
        
        if (isEnding) return;
        if (!other.CompareTag("Player")) return;

        // 🔥 1️⃣ 엔딩 돌입 즉시 모든 AI 추격 완전 정지
        CreatureAIInput[] allAI = FindObjectsOfType<CreatureAIInput>();
        foreach (var ai in allAI)
        {
            ai.AIEndingLock = true;   // <= AI 내부에서 이 플래그를 체크하게 할 것
        }

        // 🔥 2️⃣ 필요하면 AI 애니메이션까지 멈춤
        CreatureMoverAI[] allMovers = FindObjectsOfType<CreatureMoverAI>();
        foreach (var mover in allMovers)
        {
            mover.enabled = false;
        }

        // 🔉 선택: AI의 오디오도 끄고싶다면
        AudioSource[] aiAudios = FindObjectsOfType<AudioSource>();
        foreach (var a in aiAudios)
        {
            a.Stop(); // 짖는 소리 포함 모든 AI 사운드 정지
        }

        // 🎵 우주선 사운드 재생
        if (audioSource != null)
        {
            audioSource.PlayOneShot(SpaceshipSound);
            audioSource.PlayOneShot(BGMSound);
        }

        // 🚫 플레이어 비활성화
        other.gameObject.SetActive(false);

        Debug.Log("🚀 엔딩 시작!");
        isEnding = true;

        StartCoroutine(PlayEndingSequence());

        PauseBlocker.blockEscape = true;
    }

    private IEnumerator PlayEndingSequence()
    {
        if (thirdPersonCam != null)
            thirdPersonCam.enabled = false;

        var controller = FindObjectOfType<CharacterController>();
        if (controller != null)
            controller.enabled = false;

        Vector3 offset = new Vector3(0, 5f, -10f);
        float t = 0f;
        while (t < 1f)
        {
            t += Time.deltaTime;
            Vector3 desiredPos = spaceship.transform.position + offset;
            mainCamera.transform.position = Vector3.Lerp(mainCamera.transform.position, desiredPos, t);
            mainCamera.transform.LookAt(spaceship.transform);
            yield return null;
        }

        // 1️⃣ 고도 firstRotateAltitude까지 상승
        while (spaceship.transform.position.y < firstRotateAltitude)
        {
            spaceship.transform.Translate(Vector3.up * liftSpeed * Time.deltaTime, Space.World);
            Vector3 targetPos = spaceship.transform.position + offset;
            mainCamera.transform.position = Vector3.Lerp(mainCamera.transform.position, targetPos, followSmooth * Time.deltaTime);
            mainCamera.transform.LookAt(spaceship.transform);
            yield return null;
        }

        yield return new WaitForSeconds(1f);

        // 2️⃣ 반원 회전 (Y)
        Quaternion startRotY = spaceship.transform.rotation;
        Quaternion targetYRot = Quaternion.Euler(spaceship.transform.eulerAngles.x, -180f, spaceship.transform.eulerAngles.z);
        float yTimer = 0f;
        Vector3 camStartPos = mainCamera.transform.position;
        Vector3 center = spaceship.transform.position;
        float orbitStartAngle = Mathf.Atan2(camStartPos.z - center.z, camStartPos.x - center.x);
        float orbitEndAngle = orbitStartAngle + Mathf.PI;

        while (yTimer < 1f)
        {
            yTimer += Time.deltaTime * yRotateSpeed;
            spaceship.transform.rotation = Quaternion.Lerp(startRotY, targetYRot, yTimer);

            float angle = Mathf.Lerp(orbitStartAngle, orbitEndAngle, yTimer);
            Vector3 orbitPos = new Vector3(
                center.x + Mathf.Cos(angle) * cameraOrbitRadius,
                center.y + 5f,
                center.z + Mathf.Sin(angle) * cameraOrbitRadius
            );

            mainCamera.transform.position = orbitPos;
            mainCamera.transform.LookAt(spaceship.transform);
            yield return null;
        }

        yield return new WaitForSeconds(1f);

        // 3️⃣ X축 기울이기
        Quaternion startRotX = spaceship.transform.rotation;
        Quaternion targetXRot = Quaternion.Euler(-40f, spaceship.transform.eulerAngles.y, spaceship.transform.eulerAngles.z);
        float xTimer = 0f;
        while (xTimer < 1f)
        {
            xTimer += Time.deltaTime * xRotateSpeed;
            spaceship.transform.rotation = Quaternion.Lerp(startRotX, targetXRot, xTimer);
            mainCamera.transform.LookAt(spaceship.transform);
            yield return null;
        }

        yield return new WaitForSeconds(0.5f);

        // 4️⃣ 페이드 아웃 후 로켓 점화
        if (fadeCanvas != null)
            yield return StartCoroutine(Fade(true));

        if (rocketEffect != null)
        {
            rocketEffect.gameObject.SetActive(true);
            rocketEffect.Play();
            Debug.Log("🔥 로켓 점화!");
        }

        // 5️⃣ 조종석 카메라 전환
        if (mainCamera != null) mainCamera.enabled = false;
        if (cockpitCamera != null) cockpitCamera.enabled = true;

        // 6️⃣ 페이드 인
        if (fadeCanvas != null)
            yield return StartCoroutine(Fade(false));

        // 7️⃣ 흔들림 효과
        if (cockpitCamera != null)
            StartCoroutine(ShakeCamera(cockpitCamera.transform, shakeDuration, shakeMagnitude, shakeFrequency));

        // 8️⃣ 우주 배경 전환 예약
        StartCoroutine(DelayedSpaceEffects());

        // 9️⃣ 1초 뒤 출발
        yield return new WaitForSeconds(1f);
        while (spaceship.transform.position.y < finalAltitude)
        {
            spaceship.transform.Translate(Vector3.forward * forwardSpeed * Time.deltaTime, Space.Self);
            yield return null;
        }

        Debug.Log("🛰️ 고도 도달 → 후방 시점 전환 준비");

        // 🔟 페이드 아웃 후 후방 카메라 전환
        if (fadeCanvas != null)
            yield return StartCoroutine(Fade(true));

        if (cockpitCamera != null)
            cockpitCamera.enabled = false;
        if (backViewCamera != null)
        {
            backViewCamera.enabled = true;
            Debug.Log("🎥 후방 시점 전환 완료");
            StartCoroutine(MoveBackCamera(backViewCamera.transform));
        }

        if (fadeCanvas != null)
            yield return StartCoroutine(Fade(false));

        // 🕒 6초 후 메인 타이틀 전환
        yield return new WaitForSeconds(6f);

        if (fadeCanvas != null)
            yield return StartCoroutine(Fade(true));

        SceneManager.LoadScene("MainTitle");
    }

    private IEnumerator MoveBackCamera(Transform camTransform)
    {
        float duration = 10f;
        float distance = -80f;
        float elapsed = 0f;

        Vector3 startPos = camTransform.localPosition;
        Vector3 endPos = startPos + new Vector3(0, 0, distance);

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.SmoothStep(0f, 1f, elapsed / duration);
            camTransform.localPosition = Vector3.Lerp(startPos, endPos, t);
            yield return null;
        }
    }

    private IEnumerator DelayedSpaceEffects()
    {
        yield return new WaitForSeconds(skyboxDelay);
        yield return StartCoroutine(ApplySpaceEffects());
    }

    private IEnumerator Fade(bool fadeOut, float fadeTime = -1f)
    {
        if (fadeTime <= 0f)
            fadeTime = fadeDuration;
        if (fadeCanvas == null) yield break;

        float start = fadeOut ? 0f : 1f;
        float end = fadeOut ? 1f : 0f;
        float timer = 0f;

        while (timer < fadeTime)
        {
            timer += Time.deltaTime;
            float t = Mathf.Clamp01(timer / fadeTime);
            fadeCanvas.alpha = Mathf.Lerp(start, end, t);
            yield return null;
        }

        fadeCanvas.alpha = end;
    }

    private IEnumerator ApplySpaceEffects()
    {
        if (fadeCanvas != null)
            yield return StartCoroutine(Fade(true));

        yield return new WaitForSeconds(0.5f);

        // 🌌 우주 스카이박스 적용
        if (spaceSkybox != null)
        {
            RenderSettings.skybox = spaceSkybox;
            DynamicGI.UpdateEnvironment();
            Debug.Log("🌌 우주 배경 적용 완료!");
        }

        // 🚀 우주 진입 시 파티클 중지
        if (rocketEffect != null)
        {
            rocketEffect.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            Debug.Log("🪐 로켓 파티클 중지 (우주 진입 후)");
        }

        if (fadeCanvas != null)
            yield return StartCoroutine(Fade(false, fadeDuration * 1.5f));
    }

    private IEnumerator ShakeCamera(Transform camTransform, float duration, float magnitude, float frequency)
    {
        Vector3 originalPos = camTransform.localPosition;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float offsetX = Mathf.PerlinNoise(Time.time * frequency, 0f) * 2f - 1f;
            float offsetY = Mathf.PerlinNoise(0f, Time.time * frequency) * 2f - 1f;
            camTransform.localPosition = originalPos + new Vector3(offsetX, offsetY, 0f) * magnitude;
            yield return null;
        }

        camTransform.localPosition = originalPos;
    }
}
