using UnityEngine;

public class LockWheel : MonoBehaviour
{
    [Header("회전 설정")]
    public float rotationStep = 45f;   // 클릭 시 회전 각도
    public float rotateSpeed = 200f;   // 회전 속도

    private float targetAngleY;        // 목표 Y각도
    private bool isLocked = false;     // 잠금 여부
    private bool isRotating = false;   // 회전 중 여부
    public AudioClip ClickSound; 
    public AudioSource audioSource;

    void Start()
    {
        targetAngleY = transform.localEulerAngles.y;
    }

    void Update()
    {
        if (isRotating)
        {
            float currentY = transform.localEulerAngles.y;
            float newY = Mathf.MoveTowardsAngle(currentY, targetAngleY, rotateSpeed * Time.deltaTime);
            transform.localEulerAngles = new Vector3(transform.localEulerAngles.x, newY, transform.localEulerAngles.z);

            if (Mathf.Abs(Mathf.DeltaAngle(newY, targetAngleY)) < 0.1f)
            {
                transform.localEulerAngles = new Vector3(transform.localEulerAngles.x, targetAngleY, transform.localEulerAngles.z);
                isRotating = false; // 회전 완료 시 플래그 해제
            }
        }
    }

    public void RotateWheel()
    {
        if (isLocked || isRotating) return; // 잠금 또는 회전 중이면 무시

        targetAngleY += rotationStep;
        targetAngleY = Mathf.Repeat(targetAngleY, 360f); // 0~360 유지
        isRotating = true; // 클릭 시 회전 시작
        if (audioSource != null)
            audioSource.PlayOneShot(ClickSound);
    }

    public void LockWheelRotation()
    {
        isLocked = true;
    }

    public float CurrentAngle
    {
        get { return Mathf.Round(transform.localEulerAngles.y); }
    }

    public bool IsLocked => isLocked;
}
