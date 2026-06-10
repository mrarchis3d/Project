using UnityEngine;
using Project.Data;
using Project.Features.Combat;
using Project.Shared;

namespace Project.Features.Enemy
{
    /// <summary>
    /// Finite state machine AI for enemies: Idle → Patrol → Chase → Attack.
    /// Uses direct physics movement. No NavMesh dependency.
    /// </summary>
    [RequireComponent(typeof(EnemyController))]
    [RequireComponent(typeof(Rigidbody))]
    public class EnemyAI : MonoBehaviour, IAttacker
    {
        private enum AIState { Idle, Patrol, Chase, Attack }

        [Header("Visuals")]
        [Tooltip("Child transform that rotates to face movement direction. Auto-detected if left empty.")]
        [SerializeField] private Transform visuals;

        private EnemyController _controller;
        private Rigidbody       _rigidbody;
        private EnemyData       _data;

        private AIState   _state = AIState.Idle;
        private Transform _target;
        private Vector3   _patrolOrigin;
        private Vector3   _patrolTarget;
        private float     _attackTimer;
        private float     _idleTimer;

        private const float IdleDuration = 2f;

        public int AttackPower => _data != null ? _data.AttackPower : 5;

        private void Awake()
        {
            _controller = GetComponent<EnemyController>();
            _rigidbody  = GetComponent<Rigidbody>();
            _rigidbody.constraints = RigidbodyConstraints.FreezeRotation | RigidbodyConstraints.FreezePositionZ;
            _data         = _controller.GetData();
            _patrolOrigin = transform.position;

            if (visuals == null)
                visuals = transform.Find("Visuals") ?? transform.Find("Visual")
                          ?? (transform.childCount > 0 ? transform.GetChild(0) : null);

            SetNewPatrolTarget();
        }

        private void Update()
        {
            if (!_controller.IsAlive) return;

            _attackTimer -= Time.deltaTime;
            ScanForTarget();

            switch (_state)
            {
                case AIState.Idle:   TickIdle();   break;
                case AIState.Patrol: TickPatrol(); break;
                case AIState.Chase:  TickChase();  break;
                case AIState.Attack: TickAttack(); break;
            }
        }

        private void TickIdle()
        {
            _idleTimer -= Time.deltaTime;
            if (_idleTimer <= 0f) SetState(AIState.Patrol);
        }

        private void TickPatrol()
        {
            MoveTowards(_patrolTarget, (_data?.MoveSpeed ?? 2.5f) * 0.6f);

            if (Vector3.Distance(transform.position, _patrolTarget) < 0.5f)
            {
                _idleTimer = IdleDuration;
                SetNewPatrolTarget();
                SetState(AIState.Idle);
            }
        }

        private void TickChase()
        {
            if (_target == null) { SetState(AIState.Patrol); return; }

            float dist = Vector3.Distance(transform.position, _target.position);

            if (dist <= AttackRadius) SetState(AIState.Attack);
            else MoveTowards(_target.position, _data?.MoveSpeed ?? 2.5f);
        }

        private void TickAttack()
        {
            if (_target == null) { SetState(AIState.Patrol); return; }

            float dist = Vector3.Distance(transform.position, _target.position);
            if (dist > AttackRadius * 1.5f) { SetState(AIState.Chase); return; }

            Vector3 lookDir = FlatDirectionTo(_target.position);
            FaceDirection(lookDir);

            if (_attackTimer <= 0f)
            {
                PerformAttack(transform.position, lookDir);
                _attackTimer = _data?.AttackCooldown ?? 1.5f;
            }
        }

        public void PerformAttack(Vector3 origin, Vector3 direction)
        {
            if (!_target) return;
            if (_target.TryGetComponent<IDamageable>(out IDamageable damageable))
                CombatSystem.ApplyDamage(this, damageable);
        }

        private void ScanForTarget()
        {
            float radius = _data?.DetectionRadius ?? 8f;
            Collider[] hits = Physics.OverlapSphere(transform.position, radius, LayerMask.GetMask("Player"));

            if (hits.Length > 0)
            {
                _target = hits[0].transform;
                if (_state is AIState.Idle or AIState.Patrol) SetState(AIState.Chase);
            }
            else
            {
                _target = null;
                if (_state is AIState.Chase or AIState.Attack) SetState(AIState.Patrol);
            }
        }

        private void MoveTowards(Vector3 destination, float speed)
        {
            Vector3 dir = FlatDirectionTo(destination);
            if (dir.sqrMagnitude > 0.001f) FaceDirection(dir);
            _rigidbody.linearVelocity = new Vector3(dir.x * speed, _rigidbody.linearVelocity.y, 0f);
        }

        private void FaceDirection(Vector3 dir)
        {
            Quaternion rot = Quaternion.LookRotation(dir, Vector3.up);
            Transform rotTarget = visuals != null ? visuals : transform;
            rotTarget.rotation = rot;
        }

        private Vector3 FlatDirectionTo(Vector3 destination)
        {
            Vector3 dir = destination - transform.position;
            dir.y = 0f;
            dir.z = 0f;
            return dir.sqrMagnitude > 0.001f ? dir.normalized : Vector3.zero;
        }

        private float AttackRadius => _data?.AttackRadius ?? 1.5f;

        private void SetState(AIState newState) => _state = newState;

        private void SetNewPatrolTarget()
        {
            float r = _data?.PatrolRadius ?? 5f;
            _patrolTarget = _patrolOrigin + new Vector3(Random.Range(-r, r), 0f, 0f);
        }

#if UNITY_EDITOR
        private void OnDrawGizmos()
        {
            Gizmos.color = Color.cyan;
            Gizmos.DrawLine(transform.position, _patrolTarget);
        }
#endif
    }
}
