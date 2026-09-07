using UnityEngine;
using System.Collections.Generic;

namespace Controller
{
    public class PlayerBushState : MonoBehaviour
    {
        [Header("수풀 부모 오브젝트 (자동 탐색용, 선택 사항)")]
        public Transform bushParent; // ✅ 여기에 빈 부모 오브젝트를 넣으면 자동 탐색

        [Header("직접 지정 수풀 영역들 (자동 탐색이 없을 경우 사용)")]
        public BoxCollider[] bushAreas; // ✅ 수동 등록용 (선택)

        public bool IsInBush { get; private set; } = false;

        private Transform playerTransform;
        private bool previousState = false;
        private readonly HashSet<Collider> activeBushTriggers = new HashSet<Collider>();

        private void Awake()
        {
            playerTransform = transform;

            // ✅ bushParent가 설정되어 있으면 그 자식 중 BoxCollider만 자동 수집
            if (bushParent != null)
            {
                bushAreas = bushParent.GetComponentsInChildren<BoxCollider>();
                Debug.Log($"🌿 자동 탐색된 수풀 개수: {bushAreas.Length}");
            }
        }

        private void Update()
        {
            if (bushAreas == null || bushAreas.Length == 0)
            {
                IsInBush = false;
                return;
            }

            bool insideAnyBush = false;
            Vector3 playerPos = playerTransform.position;

            // ✅ 여러 박스 콜라이더 중 하나라도 안에 있으면 true
            foreach (BoxCollider bush in bushAreas)
            {
                if (bush == null)
                    continue;

                Bounds bounds = bush.bounds;
                bool inside =
                    playerPos.x >= bounds.min.x && playerPos.x <= bounds.max.x &&
                    playerPos.y >= bounds.min.y && playerPos.y <= bounds.max.y &&
                    playerPos.z >= bounds.min.z && playerPos.z <= bounds.max.z;

                if (inside)
                {
                    insideAnyBush = true;
                    break; // 하나라도 안에 있으면 더 검사 안 함
                }
            }

            IsInBush = insideAnyBush || activeBushTriggers.Count > 0;

            // ✅ 상태 변화 감지 시에만 로그 출력
            if (IsInBush != previousState)
            {
                if (IsInBush)
                    Debug.Log("🌿 수풀 안으로 들어감");
                else
                    Debug.Log("🌿 수풀 밖으로 나옴");

                previousState = IsInBush;
            }
        }

        private void OnTriggerEnter(Collider other)
        {
            if (bushParent == null)
                return;

            if (other.transform == bushParent || other.transform.IsChildOf(bushParent))
                activeBushTriggers.Add(other);
        }

        private void OnTriggerExit(Collider other)
        {
            activeBushTriggers.Remove(other);
        }
    }
}
