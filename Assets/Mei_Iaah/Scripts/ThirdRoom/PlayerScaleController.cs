using UnityEngine;
using System.Collections;
using Controller; // ThirdPersonCamera 네임스페이스가 여기라면 유지

public class PlayerScaleController : MonoBehaviour
{
    public Inventory inventory;              
    public ThirdPersonCamera playerCamera;   
    public KeyCode scaleKey = KeyCode.X;

    public Vector3 smallScale = new Vector3(0.5f, 0.5f, 0.5f);
    public Vector3 normalScale = new Vector3(1f, 1f, 1f);
    public float scaleDuration = 0.5f;
    private bool canScale = true;

    [Header("줌(휠) 누적량 설정")]
    public float totalScrollWhenShrink = +0.4f;
    public float totalScrollWhenGrow = -0.2f;

    private bool isScaling = false;
    private bool isSmall = false;
    
    public bool IsSmall => isSmall;

    // 🔹 새 변수: 수풀 안에서 작아져 숨은 상태
    private PlayerBushState bushState;
    public bool IsHiddenInBush => isSmall && bushState != null && bushState.IsInBush;

    private CharacterController controller;
    private float baseHeight;
    private float baseRadius;
    private float baseStepOffset;
    private CreatureMover mover;

    void Awake()
    {
        if (playerCamera == null)
            playerCamera = FindObjectOfType<ThirdPersonCamera>();

        controller = GetComponent<CharacterController>();
        mover = GetComponent<CreatureMover>();

        bushState = GetComponent<PlayerBushState>(); // 🔹 수풀 상태 가져오기

        if (controller != null)
        {
            float scale = transform.localScale.x; 
            baseHeight = controller.height / scale;
            baseRadius = controller.radius / scale;
            baseStepOffset = controller.stepOffset / scale;
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("NoScaleZone"))
            canScale = false;
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("NoScaleZone"))
            canScale = true;
    }

    void Update()
    {
        if (!canScale) return;

        // 🔹 숨은 상태 디버그
        if (bushState != null)
        {
            Debug.Log($"🌿 플레이어 숨은 상태: {IsHiddenInBush} (스몰: {isSmall}, 수풀안: {bushState.IsInBush})");
        }

        if (!isScaling && inventory != null && inventory.hasBelt && Input.GetKeyDown(scaleKey))
        {
            bool goingSmall = !isSmall;
            Vector3 targetScale = goingSmall ? smallScale : normalScale;
            float totalScroll = goingSmall ? totalScrollWhenShrink : totalScrollWhenGrow;

            StartCoroutine(ScaleAndSmoothScroll(targetScale, totalScroll));
            isSmall = goingSmall;
        }
    }

    private IEnumerator ScaleAndSmoothScroll(Vector3 targetScale, float totalScroll)
    {
        isScaling = true;
        Vector3 startScale = transform.localScale;

        float elapsed = 0f;
        float appliedScroll = 0f;

        while (elapsed < scaleDuration)
        {
            float dt = Time.deltaTime;
            elapsed += dt;

            float t = Mathf.Clamp01(elapsed / scaleDuration);

            transform.localScale = Vector3.Lerp(startScale, targetScale, t);

            if (controller != null)
            {
                float scaleFactor = Mathf.Lerp(startScale.x, targetScale.x, t);
                controller.height = baseHeight * scaleFactor;
                controller.radius = baseRadius * scaleFactor;
                controller.stepOffset = Mathf.Min(
                    baseStepOffset * scaleFactor,
                    controller.height * 0.5f
                );
            }

            if (playerCamera != null && Mathf.Abs(totalScroll) > 0f)
            {
                float targetApplied = totalScroll * t;
                float deltaScroll = targetApplied - appliedScroll;

                if (Mathf.Abs(deltaScroll) > Mathf.Epsilon)
                {
                    playerCamera.SetInput(Vector2.zero, deltaScroll);
                    appliedScroll += deltaScroll;
                }
            }

            yield return null;
        }

        transform.localScale = targetScale;
        if (controller != null)
        {
            float finalScale = targetScale.x;
            controller.height = baseHeight * finalScale;
            controller.radius = baseRadius * finalScale;
            controller.stepOffset = Mathf.Min(
                baseStepOffset * finalScale,
                controller.height * 0.5f
            );
        }

        if (mover != null)
        {
            mover.SetSpeedMultiplier(isSmall ? 0.4f : 1f);
        }

        if (playerCamera != null)
        {
            float remain = totalScroll - appliedScroll;
            if (Mathf.Abs(remain) > Mathf.Epsilon)
                playerCamera.SetInput(Vector2.zero, remain);
        }

        isScaling = false;
    }
}
