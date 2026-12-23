using UnityEngine;
using UnityEngine.AI;
using Unity.Entities;
using Unity.Transforms;
using Unity.Mathematics;

[RequireComponent(typeof(NavMeshAgent))]
public class EnemyUtilityAI : MonoBehaviour
{
    public float DetectionRadius = 15f;
    public float AttackRange = 2.0f;
    public float AttackDamage = 15f;
    public float AttackCooldown = 1.5f;
    public AnimationCurve ChaseUtilityCurve = new AnimationCurve(
        new Keyframe(0f, 0.2f),
        new Keyframe(0.15f, 0.85f),
        new Keyframe(1f, 0.0f)
    );
    public AnimationCurve AttackUtilityCurve = new AnimationCurve(
        new Keyframe(0f, 1.0f),
        new Keyframe(0.95f, 0.95f),
        new Keyframe(1.05f, 0.0f)
    );
    private NavMeshAgent _agent;
    private float _attackTimer;
    private string _currentAction = "Idle";
    private EntityManager _entityManager;
    private EntityQuery _playerQuery;

    void Start()
    {
        _agent = GetComponent<NavMeshAgent>();
        _entityManager = World.DefaultGameObjectInjectionWorld.EntityManager;
        _playerQuery = _entityManager.CreateEntityQuery(typeof(PlayerData), typeof(LocalTransform), typeof(HealthData));
    }

    void Update()
    {
        if (_playerQuery.IsEmpty) return;

        if (_attackTimer > 0f)
            _attackTimer -= Time.deltaTime;
        Entity playerEntity = _playerQuery.GetSingletonEntity();
        LocalTransform playerTransform = _entityManager.GetComponentData<LocalTransform>(playerEntity);
        Vector3 playerPos = (Vector3)playerTransform.Position;

        float distanceToPlayer = Vector3.Distance(transform.position, playerPos);
        float idleScore = EvaluateIdle();
        float chaseScore = EvaluateChase(distanceToPlayer);
        float attackScore = EvaluateAttack(distanceToPlayer);
        if (attackScore >= chaseScore && attackScore >= idleScore)
        {
            ExecuteAttack(playerEntity, playerPos);
        }
        else if (chaseScore > idleScore)
        {
            ExecuteChase(playerPos);
        }
        else
        {
            ExecuteIdle();
        }
    }

    private float EvaluateIdle()
    {
        return 0.1f;
    }

    private float EvaluateChase(float distance)
    {
        if (distance > DetectionRadius) return 0f;
        float normalizedDist = Mathf.Clamp01(distance / DetectionRadius);
        return ChaseUtilityCurve.Evaluate(normalizedDist);
    }

    private float EvaluateAttack(float distance)
    {
        if (distance > AttackRange) return 0f;
        float ratio = distance / AttackRange;
        float baseScore = AttackUtilityCurve.Evaluate(ratio);
        return _attackTimer <= 0f ? baseScore : baseScore * 0.5f;
    }

    private void ExecuteIdle()
    {
        _currentAction = "Idle";
        if (_agent.isOnNavMesh)
            _agent.isStopped = true;
    }

    private void ExecuteChase(Vector3 targetPos)
    {
        _currentAction = "Chase";
        if (_agent.isOnNavMesh)
        {
            _agent.isStopped = false;
            _agent.SetDestination(targetPos);
        }
    }

    private void ExecuteAttack(Entity playerEntity, Vector3 targetPos)
    {
        _currentAction = "Attack";
        if (_agent.isOnNavMesh)
            _agent.isStopped = true;

        Vector3 lookDir = (targetPos - transform.position);
        lookDir.y = 0f;
        if (lookDir.sqrMagnitude > 0.001f)
            transform.rotation = Quaternion.LookRotation(lookDir);

        if (0f >= _attackTimer)
        {
            _attackTimer = AttackCooldown;
            HealthData playerHealth = _entityManager.GetComponentData<HealthData>(playerEntity);
            playerHealth.Current = math.max(0f, playerHealth.Current - AttackDamage);
            _entityManager.SetComponentData(playerEntity, playerHealth);

            Debug.Log($"[Enemy AI] Атака! Нанесено {AttackDamage} урона. Здоровье игрока: {playerHealth.Current}/{playerHealth.Max}");
        }
    }

}
