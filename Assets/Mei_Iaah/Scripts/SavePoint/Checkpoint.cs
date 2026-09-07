using UnityEngine; 

public class Checkpoint : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            SaveSystem.SavePlayerPosition(transform.position);

            Debug.Log($"체크포인트 통과! 위치: {transform.position}");
        }
    }
}
