using UnityEngine;

public class TestEnemy : Enemy
{
    protected override void AI()
    {
        if (player == null)
        {
            StopAgent(true);
            SetMoveAnimation(false);
            return;
        }

        float distToPlayer = Vector3.Distance(transform.position, player.transform.position);

        switch (CurrentState)
        {

            case EnemyState.Chase:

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
                    SetMoveAnimation(true);
                }
                else
                {
                    SetMoveAnimation(false);
                }

                break;

            case EnemyState.Attack:
                stateTimer += Time.deltaTime;
                FaceTarget(player.transform.position);

                if (stateTimer >= attackDuration)
                {
                    ChangeState(EnemyState.Chase);
                }
                break;
        }
    }
}
