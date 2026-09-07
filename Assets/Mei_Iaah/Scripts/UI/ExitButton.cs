using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ExitButton : MonoBehaviour
{
    public void OnClickExit() 
    {
        Debug.Log("게임 종료 요청됨");

        #if UNITY_EDITOR
                // 유니티 에디터에서 플레이 모드를 멈춤
                UnityEditor.EditorApplication.isPlaying = false;
        #else
                // 빌드된 실행 파일에서는 실제 게임 종료
                Application.Quit();
        #endif
    }
}
