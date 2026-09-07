using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PauseBlocker : MonoBehaviour
{
    public static bool blockEscape = false;

    private void Awake()
    {
        blockEscape = false;   // 씬 로드될 때마다 초기화 (가장 확실함)
    }
}