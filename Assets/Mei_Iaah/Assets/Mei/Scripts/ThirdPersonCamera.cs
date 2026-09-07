using UnityEngine;

namespace Controller
{
    public class ThirdPersonCamera : PlayerCamera
    {
        [SerializeField, Range(0f, 2f)]
        private float m_Offset = 1.5f;
        [SerializeField]
        private LayerMask wallMask;

        private Vector3 m_LookPoint;
        private Vector3 m_TargetPos;
        private Vector3 m_CurrentPos; // 실제 카메라 위치 (보간용)

        protected override void Awake()
        {
            base.Awake();
            m_CurrentPos = m_Transform.position;
        }

        private void LateUpdate()
        {
            Move(Time.deltaTime);
        }

        public override void SetInput(in Vector2 delta, float scroll)
        {
            float mouseSensitivity = 7.5f;

            Vector2 adjustedDelta = new Vector2(
                delta.x * mouseSensitivity,
                delta.y * -mouseSensitivity
            );

            base.SetInput(adjustedDelta, scroll);

            var dir = new Vector3(0, 0, -m_Distance);
            var rot = Quaternion.Euler(m_Angles.x, m_Angles.y, 0f);

            var playerPos = (m_Player == null) ? Vector3.zero : m_Player.position;
            m_LookPoint = playerPos + m_Offset * Vector3.up;
            m_TargetPos = m_LookPoint + rot * dir;
        }

        private void Move(float deltaTime)
        {
            Vector3 adjustedTarget = AdjustCameraForObstacles();

            // 덜덜거림 최소화: 벽 충돌이 없으면 바로 위치 적용
            if ((adjustedTarget - m_CurrentPos).sqrMagnitude > 0.0001f)
                m_CurrentPos = adjustedTarget;

            m_Transform.position = m_CurrentPos;
            m_Transform.LookAt(m_LookPoint);

            if (m_Target != null)
                m_Target.position = m_Transform.position + m_Transform.forward * TargetDistance;
        }

        private Vector3 AdjustCameraForObstacles()
        {
            if (m_Player == null)
                return m_TargetPos;

            Vector3 desiredPos = m_TargetPos;
            Vector3 direction = desiredPos - m_LookPoint;
            float distance = direction.magnitude;

            const float cameraRadius = 0.3f;
            const float cameraBuffer = 0.2f;
            const float minDistance = 0.5f; // 플레이어와 카메라 간 최소 거리 확보

            // 🔹 Ray 시작점을 플레이어 머리에서 약간 뒤쪽으로 이동
            Vector3 castOrigin = m_LookPoint - direction.normalized * 0.1f;

            // 🔹 구체 캐스트로 벽 감지
            if (Physics.SphereCast(castOrigin, cameraRadius, direction.normalized, out RaycastHit hit, distance + 0.1f, wallMask))
            {
                // 벽 표면보다 살짝 앞으로 위치
                Vector3 safePos = hit.point + hit.normal * (cameraBuffer + cameraRadius);

                // 🔸 플레이어와 너무 가까워지면 최소 거리 유지
                float currentDist = Vector3.Distance(m_LookPoint, safePos);
                if (currentDist < minDistance)
                    safePos = m_LookPoint - direction.normalized * minDistance;

                // 부드럽게 보간
                return Vector3.Lerp(desiredPos, safePos, 0.7f);
            }

            // 벽이 없을 경우에도 최소 거리 보장
            float desiredDist = Vector3.Distance(m_LookPoint, desiredPos);
            if (desiredDist < minDistance)
                desiredPos = m_LookPoint - direction.normalized * minDistance;

            return desiredPos;
        }
    }
}
