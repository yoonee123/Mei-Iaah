using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;

public class PuzzleManager : MonoBehaviour
{
    public List<Button> pieces;
    public Transform drawer;

    [Header("💡 방 안 조명")]
    public Light[] roomLights;
    private float[] originalIntensities;

    public AudioClip ClickSound;
    public AudioClip completeSound;
    public AudioSource audioSource;
    

    [Header("🎯 퍼즐 완성 시 활성화할 오브젝트")]
    public GameObject objectToActivate; // ✅ 인스펙터에 연결해둘 오브젝트

    private Vector2[] slotPositions = new Vector2[]
    {
        new Vector2(206f, 172f),
        new Vector2(551f, 172f),
        new Vector2(206f, -168f),
        new Vector2(551f, -168f)
    };

    private Vector2[] originalPositions = new Vector2[]
    {
        new Vector2(1100f, 200f),
        new Vector2(1500f, 200f),
        new Vector2(1100f, -200f),
        new Vector2(1500f, -200f)
    };

    private Image[] slots = new Image[4];
    private int[] correctOrder = { 3, 1, 0, 2 };

    private bool isLocked = false;
    private bool openDrawer = false;
    private Vector3 drawerTargetPos;
    private float drawerOpenSpeed = 0.3f;

    void Start()
    {
        for (int i = 0; i < pieces.Count; i++)
        {
            int index = i;
            pieces[i].onClick.AddListener(() => OnPieceClicked(index));
            pieces[i].GetComponent<RectTransform>().anchoredPosition = originalPositions[i];
        }

        if (drawer != null)
            drawerTargetPos = drawer.position;

        if (roomLights != null && roomLights.Length > 0)
        {
            originalIntensities = new float[roomLights.Length];
            for (int i = 0; i < roomLights.Length; i++)
            {
                originalIntensities[i] = roomLights[i].intensity;
            }
        }

        // ✅ 퍼즐 시작 시 오브젝트는 꺼두기
        if (objectToActivate != null)
            objectToActivate.SetActive(false);
    }

    void Update()
    {
        if (openDrawer && drawer != null)
        {
            drawer.position = Vector3.MoveTowards(drawer.position, drawerTargetPos, drawerOpenSpeed * Time.deltaTime);

            if (Vector3.Distance(drawer.position, drawerTargetPos) < 0.01f)
            {
                drawer.position = drawerTargetPos;
                openDrawer = false;
            }
        }
    }

    void OnPieceClicked(int pieceIndex)
    {
        if (isLocked) return;

        if (audioSource != null)
            audioSource.PlayOneShot(ClickSound);

        for (int i = 0; i < slots.Length; i++)
        {
            if (slots[i] != null && slots[i] == pieces[pieceIndex].GetComponent<Image>())
            {
                slots[i] = null;
                StartCoroutine(MoveSmooth(pieces[pieceIndex].GetComponent<RectTransform>(), originalPositions[pieceIndex], pieceIndex));
                return;
            }
        }

        int emptySlot = GetNextEmptySlot();
        if (emptySlot != -1)
        {
            slots[emptySlot] = pieces[pieceIndex].GetComponent<Image>();
            StartCoroutine(MoveSmooth(pieces[pieceIndex].GetComponent<RectTransform>(), slotPositions[emptySlot], pieceIndex));
        }
    }

    int GetNextEmptySlot()
    {
        for (int i = 0; i < slots.Length; i++)
        {
            if (slots[i] == null) return i;
        }
        return -1;
    }

    IEnumerator MoveSmooth(RectTransform obj, Vector2 targetPos, int pieceIndex)
    {
        Vector2 startPos = obj.anchoredPosition;
        float duration = 0.5f;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.SmoothStep(0, 1, elapsed / duration);
            obj.anchoredPosition = Vector2.Lerp(startPos, targetPos, t);
            yield return null;
        }

        obj.anchoredPosition = targetPos;
        CheckPuzzle();
    }

    void CheckPuzzle()
    {
        for (int i = 0; i < slots.Length; i++)
        {
            if (slots[i] == null) return;
            if (slots[i] != pieces[correctOrder[i]].GetComponent<Image>())
                return;
        }

        Debug.Log("퍼즐 완성!");
        isLocked = true;

        // ✅ 퍼즐 완성 사운드 재생
        if (audioSource != null)
            audioSource.PlayOneShot(completeSound);

        if (drawer != null)
        {
            drawerTargetPos = new Vector3(18.9f, drawer.position.y, drawer.position.z);
            openDrawer = true;
        }

        // 💡 퍼즐 완성 시 조명 깜빡임 시작
        if (roomLights != null && roomLights.Length > 0)
            StartCoroutine(FlickerLights());

        // ✅ 퍼즐 완성 시 오브젝트 활성화
        if (objectToActivate != null)
        {
            objectToActivate.SetActive(true);
            Debug.Log($"🎯 오브젝트 '{objectToActivate.name}' 활성화됨!");
        }
    }

    IEnumerator FlickerLights()
    {
        float flickerTime = 1.2f;
        float timer = 0f;

        while (timer < flickerTime)
        {
            timer += Time.deltaTime;
            for (int i = 0; i < roomLights.Length; i++)
            {
                roomLights[i].intensity = Random.Range(0f, originalIntensities[i]);
            }
            yield return new WaitForSeconds(0.05f);
        }

        for (int i = 0; i < roomLights.Length; i++)
        {
            roomLights[i].intensity = 2.2f;
        }
    }
}
