using UnityEngine;

public class PlayerSpawnManager : MonoBehaviour
{
    [SerializeField] private Vector3 newGameSpawnPosition = new Vector3(0, -0.5f, -0);

    private void Start()
    {
        GameObject player = GameObject.FindWithTag("Player");
        if (player == null)
        {
            Debug.LogError("씬에 Player가 없음!");
            return;
        }

        Vector3? savedPos = SaveSystem.LoadPlayerPosition();
        player.transform.position = savedPos ?? newGameSpawnPosition;
    }
}
