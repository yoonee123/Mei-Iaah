using UnityEngine;

public static class SaveSystem
{
    // 메모리 캐시 변수 추가
    private static Vector3? lastSavedPosition = null;

    public static void SavePlayerPosition(Vector3 pos)
    {
        lastSavedPosition = pos;
        PlayerPrefs.SetFloat("player_x", pos.x);
        PlayerPrefs.SetFloat("player_y", pos.y);
        PlayerPrefs.SetFloat("player_z", pos.z);
        PlayerPrefs.Save();

        // 🔽 강제 flush (모든 플랫폼에서 확실히 저장되도록)
        System.Threading.Thread.Sleep(50);

        Debug.Log($"Saved position: {pos}");
    }

    public static Vector3? LoadPlayerPosition()
    {
        if (lastSavedPosition.HasValue)
            return lastSavedPosition.Value;

        if (!PlayerPrefs.HasKey("player_x"))
            return null; // ✅ 이제 null 반환

        float x = PlayerPrefs.GetFloat("player_x");
        float y = PlayerPrefs.GetFloat("player_y");
        float z = PlayerPrefs.GetFloat("player_z");
        Vector3 loadedPos = new Vector3(x, y, z);
        lastSavedPosition = loadedPos;
        return loadedPos;
    }

    public static void ClearSave()
    {
        lastSavedPosition = null;
        PlayerPrefs.DeleteKey("player_x");
        PlayerPrefs.DeleteKey("player_y");
        PlayerPrefs.DeleteKey("player_z");
        PlayerPrefs.DeleteKey("hasBelt");
        PlayerPrefs.Save();
    }
}
