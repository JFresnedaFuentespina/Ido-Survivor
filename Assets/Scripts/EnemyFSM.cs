
using UnityEngine;
using UnityEngine.AI;

public class EnemyFSM : MonoBehaviour
{
    private Transform playerTransform;
    private NavMeshAgent agent;
    private Animator animator;

    private enum STATE
    {
        IDLE,
        WALK,
        RUN,
        ATTACK,
        HIT,
        DIE
    }

    private STATE currentState = STATE.IDLE;

    [Header("Distances")]
    [SerializeField] private float detectionDistance = 15f;
    [SerializeField] private float runDistance = 8f;
    [SerializeField] private float attackDistance = 2f;

    [Header("Movement")]
    [SerializeField] private float walkSpeed = 2f;
    [SerializeField] private float runSpeed = 5f;

    [Header("Status")]
    public bool isAlive = true;
    public bool isHit = false;

    void Start()
    {
        FindPlayer();

        agent = GetComponent<NavMeshAgent>();
        animator = GetComponent<Animator>();

        agent.isStopped = true;
        animator.SetFloat("Speed", 0f);
    }

    void Update()
    {
        // Muerte
        if (!isAlive && currentState != STATE.DIE)
        {
            ChangeState(STATE.DIE);
        }

        if (currentState == STATE.DIE)
            return;

        // Recibir impacto
        if (isHit && currentState != STATE.HIT)
        {
            isHit = false;
            ChangeState(STATE.HIT);
        }

        switch (currentState)
        {
            case STATE.IDLE:
                Idle();
                break;

            case STATE.WALK:
                Walk();
                break;

            case STATE.RUN:
                Run();
                break;

            case STATE.ATTACK:
                Attack();
                break;

            case STATE.HIT:
                Hit();
                break;
        }
    }

    private void FindPlayer()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");

        if (player != null)
            playerTransform = player.transform;
    }

    private float CalcDistanceToPlayer()
    {
        if (playerTransform == null)
            return Mathf.Infinity;

        return Vector3.Distance(
            transform.position,
            playerTransform.position
        );
    }

    private void ChangeState(STATE newState)
    {
        if (currentState == newState)
            return;
    
        Debug.Log("FSM: " + currentState + " -> " + newState);

        currentState = newState;

        switch (currentState)
        {
            case STATE.IDLE:
                agent.isStopped = true;
                animator.SetFloat("Speed", 0f);
                break;

            case STATE.WALK:
                agent.isStopped = false;
                agent.speed = walkSpeed;
                animator.SetFloat("Speed", walkSpeed);
                break;

            case STATE.RUN:
                agent.isStopped = false;
                agent.speed = runSpeed;
                animator.SetFloat("Speed", runSpeed);
                break;

            case STATE.ATTACK:
                agent.isStopped = true;
                agent.ResetPath();
                animator.SetFloat("Speed", 0f);
                animator.SetTrigger("Attack");
                break;

            case STATE.HIT:
                agent.isStopped = true;
                agent.ResetPath();
                animator.SetFloat("Speed", 0f);
                animator.SetTrigger("Hit");
                break;

            case STATE.DIE:
                agent.isStopped = true;
                agent.ResetPath();
                animator.SetFloat("Speed", 0f);
                animator.SetTrigger("Die");
                break;
        }
    }

    private void Idle()
    {
        float distance = CalcDistanceToPlayer();

        if (distance <= detectionDistance)
        {
            if (distance <= attackDistance)
                ChangeState(STATE.ATTACK);
            else if (distance <= runDistance)
                ChangeState(STATE.RUN);
            else
                ChangeState(STATE.WALK);
        }
    }

    private void Walk()
    {
        float distance = CalcDistanceToPlayer();

        if (distance > detectionDistance)
        {
            ChangeState(STATE.IDLE);
            return;
        }

        if (distance <= attackDistance)
        {
            ChangeState(STATE.ATTACK);
            return;
        }

        if (distance <= runDistance)
        {
            ChangeState(STATE.RUN);
            return;
        }

        agent.SetDestination(playerTransform.position);
        Debug.Log("WALK - Agent: " + agent.isOnNavMesh +
          " - Speed: " + agent.speed +
          " - HasPath: " + agent.hasPath +
          " - Velocity: " + agent.velocity);
    }

    private void Run()
    {
        float distance = CalcDistanceToPlayer();

        if (distance > detectionDistance)
        {
            ChangeState(STATE.IDLE);
            return;
        }

        if (distance <= attackDistance)
        {
            ChangeState(STATE.ATTACK);
            return;
        }

        if (distance > runDistance)
        {
            ChangeState(STATE.WALK);
            return;
        }

        agent.SetDestination(playerTransform.position);
        Debug.Log("RUN - Agent: " + agent.isOnNavMesh +
          " - Speed: " + agent.speed +
          " - HasPath: " + agent.hasPath +
          " - Velocity: " + agent.velocity);
    }

    private void Attack()
    {
        agent.isStopped = true;
    }

    private void Hit()
    {
        agent.isStopped = true;
    }

    private void Die()
    {
        agent.isStopped = true;
    }

    private void ResumeChase()
    {
        float distance = CalcDistanceToPlayer();
        Debug.Log("ResumeChase ejecutado. Distancia: " + distance);
        if (distance > detectionDistance)
        {
            ChangeState(STATE.IDLE);
        }
        else if (distance <= attackDistance)
        {
            ChangeState(STATE.ATTACK);
        }
        else if (distance <= runDistance)
        {
            ChangeState(STATE.RUN);
        }
        else
        {
            ChangeState(STATE.WALK);
        }
    }

    public void OnAttackFinished()
    {
        Debug.Log("ANIMATION EVENT: ATTACK FINISHED");

        if (currentState != STATE.ATTACK)
            return;

        ResumeChase();
    }

    public void OnHitFinished()
    {
        Debug.Log("ANIMATION EVENT: HIT FINISHED");

        if (currentState != STATE.HIT)
            return;

        ResumeChase();
    }
}
