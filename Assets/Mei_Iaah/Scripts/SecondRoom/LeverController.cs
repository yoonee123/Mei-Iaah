using UnityEngine;

public class LeverController : MonoBehaviour
{
    public float rotateSpeed = 3f;
    private bool isDown = false;
    private bool isPlayerNear = false;

    private Quaternion upRotation;
    private Quaternion downRotation;
    private Quaternion targetRotation;
    public AudioClip LeverSound; 
    public AudioSource audioSource;

    public bool IsDown => isDown; // 외부에서 상태 확인 가능

    void Start()
    {
        upRotation = Quaternion.Euler(0f, 0f, 0f);
        downRotation = Quaternion.Euler(140f, 0f, 0f);
        targetRotation = upRotation;
    }

    void Update()
    {
        if (isPlayerNear && Input.GetKeyDown(KeyCode.E))
        {
            isDown = !isDown;
            targetRotation = isDown ? downRotation : upRotation;
            
            if (audioSource != null)
                audioSource.PlayOneShot(LeverSound);
        }

        transform.localRotation = Quaternion.Lerp(transform.localRotation, targetRotation, Time.deltaTime * rotateSpeed);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player")) isPlayerNear = true;
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player")) isPlayerNear = false;
    }
}
