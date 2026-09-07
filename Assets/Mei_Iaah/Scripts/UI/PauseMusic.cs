using UnityEngine;

public class PauseMusic : MonoBehaviour
{
    private AudioSource audioSource; 

    void Awake()
    {
        audioSource = GetComponent<AudioSource>();
        audioSource.ignoreListenerPause = true; // Time.timeScale=0 이어도 재생되게
    }

    void OnEnable()
    {
        audioSource.Play();
    }

    void OnDisable()
    {
        audioSource.Stop();
    }
}
