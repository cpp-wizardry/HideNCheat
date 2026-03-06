using System.Collections;
using UnityEngine;
using UnityEngine.AI;

public class ProfessorAI : MonoBehaviour
{
    [Header("Patrol Settings")]
    public Transform[] patrolPoints;
    public float moveSpeed = 2f;
    public float waypointReachDistance = 0.5f;
    private int currentPatrolIndex = 0;

    [Header("Detection Settings")]
    public float visionRange = 5f;
    public float visionAngle = 90f;
    public LayerMask obstructionMask;

    [Header("Chase Settings")]
    public float chaseSpeed = 4f;
    public float catchDistance = 1f;

    private enum State { Patrolling, Chasing }
    private State currentState = State.Patrolling;
    private Transform player;
    public Animator anim;
    private bool isReturning = false;
    private bool hasCaught = false;

    private NavMeshAgent agent;

    private void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player")?.transform;

        agent = GetComponent<NavMeshAgent>();
        agent.speed = moveSpeed;
        agent.angularSpeed = 360f;
        agent.stoppingDistance = catchDistance;

        anim.Play(anim.GetCurrentAnimatorStateInfo(0).fullPathHash, 0, 0f);

        if (patrolPoints != null && patrolPoints.Length > 0)
            GoToNextPatrolPoint();
    }

    private void Update()
    {
        if (GameManager.Instance.isPaused || GameManager.Instance.isGameOver)
        {
            if (agent.isOnNavMesh) agent.isStopped = true;
            return;
        }

        if (!agent.isOnNavMesh) return;

        agent.isStopped = false;

        AnimatorStateInfo state = anim.GetCurrentAnimatorStateInfo(0);


        switch (currentState)
        {
            case State.Patrolling: Patrol(); DetectPlayer(); break;
            case State.Chasing: ChasePlayer(); break;
        }
    }

    private void Patrol()
    {
        if (patrolPoints == null || patrolPoints.Length == 0) return;
        if (!agent.isOnNavMesh) return;

        if (!agent.pathPending && agent.remainingDistance < waypointReachDistance)
            GoToNextPatrolPoint();
    }

    private void GoToNextPatrolPoint()
    {
        if (patrolPoints == null || patrolPoints.Length == 0) return;
        agent.speed = moveSpeed;
        agent.SetDestination(patrolPoints[currentPatrolIndex].position);
        currentPatrolIndex = (currentPatrolIndex + 1) % patrolPoints.Length;
    }

    private void DetectPlayer()
    {
        if (player == null) return;

        Vector3 origin = transform.position + Vector3.up * 1.5f;  
        Vector3 target = player.position + Vector3.up * 1.5f;         
        Vector3 toPlayer = target - origin;
        float distance = toPlayer.magnitude;

        if (distance > visionRange) return;

        float angle = Vector3.Angle(transform.forward, toPlayer.normalized);
        if (angle > visionAngle / 2f) return;

        if (Physics.Raycast(origin, toPlayer.normalized, distance, obstructionMask)) return;

        currentState = State.Chasing;
        isReturning = false;
        StopAllCoroutines();
        agent.speed = chaseSpeed;
        GameManager.Instance.SetSpeech("Professor spotted you!", Color.red);
    }

    private void ChasePlayer()
    {
        if (player == null) return;

        agent.SetDestination(player.position);

        if (Vector3.Distance(transform.position, player.position) < catchDistance)
        {
            CatchPlayer();
            return;
        }

        if (!isReturning && Vector3.Distance(transform.position, player.position) > visionRange * 2)
        {
            isReturning = true;
            anim.SetTrigger("Flex");
            StartCoroutine(BackPatrol());
        }
    }

    private void CatchPlayer()
    {
        if (hasCaught) return;
        hasCaught = true;
        agent.isStopped = true;
        anim.SetTrigger("Dance");
        GameManager.Instance.GameOver();
    }

    IEnumerator BackPatrol()
    {
        agent.isStopped = true;
        yield return new WaitForSeconds(3f);
        agent.isStopped = false;
        isReturning = false;
        currentState = State.Patrolling;
        agent.speed = moveSpeed;
        anim.Play("Walk");
        anim.SetFloat("Speed", agent.velocity.magnitude);
        GoToNextPatrolPoint();
        GameManager.Instance.SetSpeech("Professor lost sight of you", Color.blue);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, visionRange);

        Vector3 left = Quaternion.Euler(0, -visionAngle / 2, 0) * transform.forward * visionRange;
        Vector3 right = Quaternion.Euler(0, visionAngle / 2, 0) * transform.forward * visionRange;

        Gizmos.color = Color.red;
        Gizmos.DrawLine(transform.position, transform.position + left);
        Gizmos.DrawLine(transform.position, transform.position + right);
    }
}