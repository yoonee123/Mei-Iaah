using UnityEngine;
namespace Controller
{
    [RequireComponent(typeof(CreatureMoverAI))]
    public class CreatureAIInput : MonoBehaviour
    {
        public Transform[] patrolPoints;
        public float waitTime = 2f;
        public float runChance = 0.33f;

        private CreatureMoverAI mover;
        private int currentIndex = 0;
        private float waitTimer = 0f;
        private bool isRunThisTurn = false;
        private bool isChasing = false;
        private Transform player;

        private void Awake()
        {
            mover = GetComponent<CreatureMoverAI>();
        }

        private void Start()
        {
            DecideRunChance();
        }

        private void Update()
        {
            if (patrolPoints == null || patrolPoints.Length == 0) return;

            if (isChasing && player != null)
            {
                // 플레이어 추적
                Vector3 dir = (player.position - transform.position).normalized;
                Vector3 lookTarget = transform.position + dir * 10f;
                Vector2 axis = new Vector2(0f, 1f);
                mover.SetInput(axis, lookTarget, true, false);
                return;
            }

            // 패트롤 로직
            Transform target = patrolPoints[currentIndex];
            Vector3 toTarget = target.position - transform.position;
            float distance = toTarget.magnitude;

            Vector3 dirPatrol = toTarget.normalized;
            Vector3 lookTargetPatrol = transform.position + dirPatrol * 10f;
            Vector2 axisPatrol = new Vector2(0f, 1f);
            mover.SetInput(axisPatrol, lookTargetPatrol, isRunThisTurn, false);

            if (distance < 1f)
            {
                waitTimer += Time.deltaTime;
                mover.SetInput(Vector2.zero, lookTargetPatrol, false, false);

                if (waitTimer >= waitTime)
                {
                    waitTimer = 0f;
                    currentIndex = (currentIndex + 1) % patrolPoints.Length;
                    DecideRunChance();
                }
            }
        }

        private void DecideRunChance()
        {
            isRunThisTurn = Random.value < runChance;
        }

        // 👇 자식 Trigger로부터 호출되는 메서드
        public void OnChildTriggerEnter(Collider other)
        {
            if (other.CompareTag("Player"))
            {
                player = other.transform;
                isChasing = true;
                Debug.Log("플레이어 감지됨!");
            }
        }

        public void OnChildTriggerExit(Collider other)
        {
            if (other.CompareTag("Player") && other.transform == player)
            {
                isChasing = false;
                player = null;
                Debug.Log("플레이어 놓침!");
            }
        }
    }
}
