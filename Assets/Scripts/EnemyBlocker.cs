using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class EnemyBlocker : MonoBehaviour
{
    public DoorFormation formation;
    public float repathInterval = 0.4f;
    public float reacquireInterval = 0.6f;

    NavMeshAgent agent;
    Transform slot;
    float repathTimer;
    float reacquireTimer;

    void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        agent.autoBraking = true;
        agent.updateRotation = false;
        agent.stoppingDistance = 0.05f;
        agent.autoRepath = true;
        agent.avoidancePriority = Random.Range(30, 70);
    }

    void Start()
    {
        if (!formation) formation = Object.FindFirstObjectByType<DoorFormation>();
        SnapToNavMesh();
        TryAcquireSlotAndGo();
    }

    void Update()
    {
        reacquireTimer += Time.deltaTime;
        repathTimer += Time.deltaTime;

        // 1) якщо слота немає — пробуємо взяти будь-який вільний регулярно
        if (!slot && reacquireTimer >= reacquireInterval)
        {
            reacquireTimer = 0f;
            TryAcquireSlotAndGo();
        }

        if (slot && repathTimer >= repathInterval && agent.isActiveAndEnabled)
        {
            repathTimer = 0f;
            if (!agent.isOnNavMesh) SnapToNavMesh();

            if (agent.isOnNavMesh)
            {
                float dist = Vector3.Distance(transform.position, slot.position);

                // якщо шлях зламаний або відстань не змінюється — спробуй перевидати слот (можливо з'явився ближчий вільний)
                if (!agent.hasPath || agent.pathStatus != NavMeshPathStatus.PathComplete)
                {
                    agent.ResetPath();
                    agent.SetDestination(slot.position);
                }
                else if (dist <= agent.stoppingDistance + 0.05f && agent.velocity.sqrMagnitude < 0.01f)
                {
                    // стоїть і "вважає", що на цілі → перевидати інший вільний слот
                    formation.Release(this);
                    slot = null;
                    TryAcquireSlotAndGo();
                }
                else
                {
                    agent.SetDestination(slot.position);
                }
            }
        }
    }

    void TryAcquireSlotAndGo()
    {
        if (!formation || !agent.isOnNavMesh) { SnapToNavMesh(); return; }

        if (formation.TryReserveNearest(this, transform.position, out slot))
        {
            agent.isStopped = false;
            agent.ResetPath();
            agent.SetDestination(slot.position);
        }
    }

    void SnapToNavMesh()
    {
        if (NavMesh.SamplePosition(transform.position, out var hit, 3f, NavMesh.AllAreas))
            agent.Warp(hit.position);
    }

    void OnDestroy() { if (formation) formation.Release(this); }
}
