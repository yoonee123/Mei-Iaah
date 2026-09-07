using UnityEngine;

namespace Controller
{
    [RequireComponent(typeof(CreatureMoverAI))]
    public class CreatureAIInput : MonoBehaviour
    {
        public enum AwarenessState
        {
            Patrol,
            Chase,
            Search
        }

        [Header("Patrol Settings")]
        public Transform[] patrolPoints;
        public float waitTime = 2f;

        [Header("Run Chance")]
        [Range(0f, 1f)]
        public float runChance = 0.33f;

        [Header("Player Detection")]
        public Transform player;
        public float detectRange = 10f;
        public float loseSightTime = 3f;
        public float chaseSpeedMultiplier = 1.5f;
        public LayerMask lineOfSightMask = ~0;
        public AwarenessState CurrentState { get; private set; } = AwarenessState.Patrol;

        public bool AIEndingLock;
        public AudioClip ChaseSound;
        public AudioSource audioSource;

        private CreatureMoverAI mover;
        private int currentIndex;
        private float waitTimer;
        private float lostTimer;
        private bool isRunThisTurn;
        private Vector3 lastKnownPlayerPosition;
        private Transform pendingPlayer;
        private PlayerScaleController scaleController;
        private PlayerBushState bushState;
        private float lastPlayerContactTime = -999f;
        private const float ChaseDisableDuration = 2f;

        private void Awake()
        {
            mover = GetComponent<CreatureMoverAI>();
        }

        private void Update()
        {
            if (AIEndingLock)
            {
                mover.SetInput(Vector2.zero, transform.position, false, false);
                return;
            }

            CachePlayerState();
            if (pendingPlayer != null || player != null)
            {
                if (Time.time - lastPlayerContactTime >= ChaseDisableDuration)
                    UpdateAwarenessState();
                else
                    SetState(AwarenessState.Patrol);
            }

            switch (CurrentState)
            {
                case AwarenessState.Chase:
                    ChaseBehaviour();
                    break;
                case AwarenessState.Search:
                    SearchBehaviour();
                    break;
                default:
                    PatrolBehaviour();
                    break;
            }
        }

        private void CachePlayerState()
        {
            Transform targetPlayer = pendingPlayer ?? player;
            if (targetPlayer == null)
                return;

            player = targetPlayer;
            if (scaleController == null)
                scaleController = player.GetComponentInParent<PlayerScaleController>();
            if (bushState == null)
                bushState = player.GetComponentInParent<PlayerBushState>();
        }

        private void UpdateAwarenessState()
        {
            if (IsPlayerHidden())
            {
                lostTimer = 0f;
                SetState(AwarenessState.Patrol);
                return;
            }

            if (CanDetectPlayer())
            {
                lastKnownPlayerPosition = player.position;
                lostTimer = 0f;
                SetState(AwarenessState.Chase);
                return;
            }

            if (CurrentState != AwarenessState.Chase)
                return;

            lostTimer += Time.deltaTime;
            if (lostTimer >= loseSightTime)
            {
                lostTimer = 0f;
                SetState(AwarenessState.Search);
            }
        }

        private bool CanDetectPlayer()
        {
            if (player == null)
                return false;

            Vector3 direction = player.position - transform.position;
            if (direction.magnitude > detectRange)
                return false;

            if (IsPlayerHidden())
                return false;

            RaycastHit[] hits = Physics.RaycastAll(
                transform.position,
                direction.normalized,
                direction.magnitude,
                lineOfSightMask,
                QueryTriggerInteraction.Ignore);

            foreach (RaycastHit hit in hits)
            {
                if (hit.collider.transform != player && !hit.collider.transform.IsChildOf(player))
                    return false;
            }

            return true;
        }

        private bool IsPlayerHidden()
        {
            return scaleController != null &&
                   bushState != null &&
                   scaleController.IsSmall &&
                   bushState.IsInBush;
        }

        private void SetState(AwarenessState nextState)
        {
            if (CurrentState == nextState)
                return;

            CurrentState = nextState;
            mover.SetSpeedMultiplier(nextState == AwarenessState.Chase ? chaseSpeedMultiplier : 1f);
            if (nextState == AwarenessState.Chase)
            {
                Debug.Log($"{name} : 플레이어 추격 시작!");
                if (audioSource != null && ChaseSound != null)
                    audioSource.PlayOneShot(ChaseSound);
            }
            else if (nextState == AwarenessState.Search)
            {
                Debug.Log($"{name} : 플레이어를 놓침. 마지막 위치 조사 시작");
            }
        }

        private void PatrolBehaviour()
        {
            if (patrolPoints == null || patrolPoints.Length == 0)
                return;

            Transform target = patrolPoints[currentIndex];
            Vector3 toTarget = target.position - transform.position;
            Vector3 lookTarget = transform.position + toTarget.normalized * 10f;
            mover.SetInput(new Vector2(0f, 1f), lookTarget, isRunThisTurn, false);

            if (toTarget.magnitude >= 1f)
                return;

            waitTimer += Time.deltaTime;
            mover.SetInput(Vector2.zero, lookTarget, false, false);
            if (waitTimer >= waitTime)
            {
                waitTimer = 0f;
                currentIndex = (currentIndex + 1) % patrolPoints.Length;
                isRunThisTurn = Random.value < runChance;
            }
        }

        private void ChaseBehaviour()
        {
            if (player == null)
            {
                SetState(AwarenessState.Search);
                return;
            }

            lastKnownPlayerPosition = player.position;
            mover.SetInput(new Vector2(0f, 1f), player.position, true, false);
        }

        private void SearchBehaviour()
        {
            Vector3 toLastKnownPosition = lastKnownPlayerPosition - transform.position;
            Vector3 lookTarget = transform.position + toLastKnownPosition.normalized * 10f;
            mover.SetInput(new Vector2(0f, 1f), lookTarget, false, false);

            if (toLastKnownPosition.sqrMagnitude < 1f)
            {
                SetState(AwarenessState.Patrol);
                isRunThisTurn = Random.value < runChance;
            }
        }

        private void OnTriggerEnter(Collider other)
        {
            if (other.CompareTag("Player"))
            {
                lastPlayerContactTime = Time.time;
                SetState(AwarenessState.Patrol);
                return;
            }

            if (!other.CompareTag("ResetZone"))
                return;

            pendingPlayer = null;
            player = null;
            scaleController = null;
            bushState = null;
            lostTimer = 0f;
            SetState(AwarenessState.Patrol);

            if (patrolPoints == null || patrolPoints.Length <= 1)
                return;

            int newIndex;
            do
            {
                newIndex = Random.Range(0, patrolPoints.Length);
            }
            while (newIndex == currentIndex);

            currentIndex = newIndex;
            waitTimer = 0f;
        }

        public void OnChildTriggerEnter(Collider other)
        {
            if (other.CompareTag("Player"))
                pendingPlayer = other.transform.GetComponentInParent<PlayerScaleController>()?.transform ?? other.transform;
        }

        public void OnChildTriggerExit(Collider other)
        {
            if (!other.CompareTag("Player"))
                return;

            if (pendingPlayer == other.transform)
                pendingPlayer = null;
            if (player == other.transform)
                player = null;

            scaleController = null;
            bushState = null;
            lostTimer = 0f;
            SetState(AwarenessState.Patrol);
        }
    }
}
