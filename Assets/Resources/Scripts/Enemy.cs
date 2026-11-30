using UnityEngine;
using UnityEngine.AI;

public enum EnemyState
{
    Idle,
    Chase,
    Attack,
    Dead
}

public abstract class Enemy : MonoBehaviour
{
    [Header("Enemy Stats")]
    [SerializeField] protected float health = 100f;
    [SerializeField] protected float speed = 3.5f;
    [SerializeField] protected float attack = 10f;
    [SerializeField] public float curHealth;

    [Header("State Machine & Combat")]
    [SerializeField] protected float detectionRange = 18f;
    [SerializeField] protected float loseAggroRange = 24f;
    [SerializeField] protected float attackRange = 2.0f;
    [SerializeField] protected float attackDuration = 0.9f;
    [SerializeField] protected float attackCooldown = 1.2f;
    [SerializeField] protected float turnSpeed = 10f;

    [Header("Target & Animator")]
    [SerializeField] protected string playerTag = "Player";
    [SerializeField] protected string attackTriggerParam = "Attack";

    protected GameObject player;
    protected NavMeshAgent agent;
    protected Animator animator;

    public EnemyState CurrentState { get; protected set; } = EnemyState.Idle;

    private string moveBoolParam;
    private bool hasAttackTrigger;
    protected float stateTimer;
    protected float attackCooldownTimer;

    protected virtual void Awake()
    {
        curHealth = health;
        player = GameObject.FindGameObjectWithTag(playerTag);
        agent = GetComponent<NavMeshAgent>();
        animator = GetComponentInChildren<Animator>();

        if (agent != null)
        {
            agent.speed = speed;
            agent.stoppingDistance = Mathf.Max(0.2f, attackRange * 0.85f);
        }

        CacheAnimatorParameters();
        ChangeState(EnemyState.Idle);
    }

    protected virtual void Update()
    {
        if (CurrentState == EnemyState.Dead)
        {
            return;
        }

        if (player == null)
        {
            player = GameObject.FindGameObjectWithTag(playerTag);
        }

        if (attackCooldownTimer > 0f)
        {
            attackCooldownTimer -= Time.deltaTime;
        }

        AI();
    }

    protected abstract void AI();

    protected virtual void ChangeState(EnemyState newState)
    {
        if (CurrentState == EnemyState.Dead)
        {
            return;
        }

        CurrentState = newState;
        stateTimer = 0f;

        switch (newState)
        {
            case EnemyState.Idle:
                StopAgent(true);
                SetMoveAnimation(false);
                break;

            case EnemyState.Chase:
                StopAgent(false);
                SetMoveAnimation(true);
                break;

            case EnemyState.Attack:
                StopAgent(true);
                SetMoveAnimation(false);
                attackCooldownTimer = attackCooldown;
                TriggerAttackAnimation();
                break;

            case EnemyState.Dead:
                StopAgent(true);
                SetMoveAnimation(false);
                break;
        }
    }

    protected void FaceTarget(Vector3 targetPos)
    {
        Vector3 dir = targetPos - transform.position;
        dir.y = 0f;
        if (dir.sqrMagnitude > 0.001f)
        {
            Quaternion targetRot = Quaternion.LookRotation(dir);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRot, turnSpeed * Time.deltaTime);
        }
    }

    protected void StopAgent(bool stop)
    {
        if (agent != null && agent.isOnNavMesh)
        {
            agent.isStopped = stop;
            if (stop)
            {
                agent.ResetPath();
            }
        }
    }

    protected void SetMoveAnimation(bool moving)
    {
        if (animator != null && !string.IsNullOrEmpty(moveBoolParam))
        {
            animator.SetBool(moveBoolParam, moving);
        }
    }

    protected void TriggerAttackAnimation()
    {
        if (animator != null && hasAttackTrigger)
        {
            animator.ResetTrigger(attackTriggerParam);
            animator.SetTrigger(attackTriggerParam);
        }
    }

    private void CacheAnimatorParameters()
    {
        if (animator == null)
        {
            return;
        }

        foreach (AnimatorControllerParameter param in animator.parameters)
        {
            if (param.type == AnimatorControllerParameterType.Bool &&
                (param.name == "isWalk" || param.name == "isMoving"))
            {
                moveBoolParam = param.name;
            }
            else if (param.type == AnimatorControllerParameterType.Trigger &&
                     param.name == attackTriggerParam)
            {
                hasAttackTrigger = true;
            }
        }
    }

    public virtual void TakeDamage(float damage)
    {
        if (CurrentState == EnemyState.Dead)
        {
            return;
        }

        curHealth -= damage;

        if (curHealth <= 0f)
        {
            ChangeState(EnemyState.Dead);
            Die();
        }
    }

    protected virtual void Die()
    {
        Destroy(gameObject);
    }

    protected virtual void OnTriggerEnter()
    {
    }
}
