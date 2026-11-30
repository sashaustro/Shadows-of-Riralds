using UnityEngine;

public class TestEnemy : Enemy
{
    protected override void AI()
    {
        if (player == null)
        {
            if (CurrentState != EnemyState.Idle)
            {
                ChangeState(EnemyState.Idle);
            }
            return;
        }

        float distToPlayer = Vector3.Distance(transform.position, player.transform.position);

        switch (CurrentState)
        {
            case EnemyState.Idle:
                if (distToPlayer <= attackRange && attackCooldownTimer <= 0f)
                {
                    ChangeState(EnemyState.Attack);
                }
                else if (distToPlayer <= detectionRange)
                {
                    ChangeState(EnemyState.Chase);
                }
                break;

            case EnemyState.Chase:
                if (distToPlayer > loseAggroRange)
                {
                    ChangeState(EnemyState.Idle);
                    return;
                }

                if (distToPlayer <= attackRange)
                {
                    if (attackCooldownTimer <= 0f)
                    {
                        ChangeState(EnemyState.Attack);
                    }
                    else
                    {
                        StopAgent(true);
                        SetMoveAnimation(false);
                        FaceTarget(player.transform.position);
                    }
                    return;
                }

                if (agent != null && agent.isOnNavMesh)
                {
                    agent.isStopped = false;
                    agent.SetDestination(player.transform.position);
                }
                else
                {
                    FaceTarget(player.transform.position);
                    transform.position = Vector3.MoveTowards(
                        transform.position,
                        new Vector3(player.transform.position.x, transform.position.y, player.transform.position.z),
                        speed * Time.deltaTime
                    );
                }

                SetMoveAnimation(true);
                break;

            case EnemyState.Attack:
                stateTimer += Time.deltaTime;
                FaceTarget(player.transform.position);

                if (stateTimer >= attackDuration)
                {
                    if (distToPlayer <= detectionRange)
                    {
                        ChangeState(EnemyState.Chase);
                    }
                    else
                    {
                        ChangeState(EnemyState.Idle);
                    }
                }
                break;
        }
    }
}
