using System.Collections;
using UnityEngine;
using UnityEngine.AI;

enum GhostState
{
    patrol,
    chase,
    dead
}
enum  GhostType
{
    Normal,
    Boss
}

public class GhostController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private NavMeshAgent agent;
    private ParticleSystem particle;

    [Header("Patrol")]
    [SerializeField] private float wanderRadius = 10f;
    [SerializeField] private float waitTime = 3f;

    [Header("Detection")]
    private Transform player;
    [SerializeField] private float detectRange = 5f;

    [Header("UV")]
    [SerializeField] private float slowMultiplier = 0.6f;
    [SerializeField] private float uvKillTime = 5f;

    [Header("Speed setting")]
    private float defaultSpeed;
    private float chaseSpeed;

    [Header("Animation")]
    [SerializeField] private Animator animator;
    [SerializeField] private Renderer renderMesh;
    private Material dissolveMat;

    [Header("Audio")]
    [SerializeField] private AudioClip ghostSoundSFX;
    [SerializeField] private AudioClip ghostDeathSFX;
    [SerializeField] private float groanRange = 8f;
    [SerializeField] private float groanInterval = 4f;

    [Header("Boss type")]
    [SerializeField] private GhostType ghostType;
    [SerializeField] private float lifeTime = 30f;
    private float groanTimer;

    private bool isChasing;
    private bool isWaiting;
    private bool isSlow;

    private float UVTimer;

    private float lastUVHitTime;
    private GhostState currentState;


    private void OnEnable()
    {
        isSlow = false;
        isWaiting = false;
        isChasing = false;
        currentState = GhostState.patrol;

        UVTimer = 0f;

        if (agent != null && agent.isOnNavMesh) SetRandomDestination();
        groanTimer = Random.Range(0.5f, groanInterval); // สุ่มเหลื่อมเวลากันตอนเกิด จะได้ไม่ครางพร้อมกันเป๊ะ
    }
    private void Start()
    {
        
        defaultSpeed = agent.speed;
        chaseSpeed = defaultSpeed * 2f;
        particle = GetComponent<ParticleSystem>(); 
        var emission = particle.emission;
        emission.enabled = false;

        currentState = GhostState.patrol;

        player = GameObject.FindGameObjectWithTag("Player").transform;

        if(renderMesh != null) dissolveMat = renderMesh.material;

        ResetDissolve();

        if (ghostType == GhostType.Boss)
        {
            currentState = GhostState.chase;
            isChasing = true;

            GhostManager.instance.StartCoroutine(GhostManager.instance.DestroyBoss(gameObject, lifeTime));
        }
    }
    private void Update()
    {
        if (currentState == GhostState.dead) return;
        if (isSlow)
        {
            if (Time.time - lastUVHitTime > 0.2f)
            {
                RemoveUV();
            }
        }
        if (!isSlow && UVTimer > 0f)
        {
            UVTimer -= Time.deltaTime;

            UVTimer = Mathf.Max(0f, UVTimer);
        }
        float targetSpeed = currentState == GhostState.chase
            ? chaseSpeed
            : defaultSpeed;

        agent.speed = isSlow
            ? targetSpeed * slowMultiplier
            : targetSpeed;
        switch (currentState)
        {
            case GhostState.patrol:
                HandlePatrol();
                if (PlayerInRange())
                {
                    StopAllCoroutines();

                    isWaiting = false;

                    isChasing = true;
                    currentState = GhostState.chase;
                }
                
                break;
            case GhostState.chase:
                HandleChase();
                if(ghostType == GhostType.Normal)
                {
                    if (!PlayerInRange())
                    {
                        isChasing = false;
                        currentState = GhostState.patrol;
                    }                   
                }
                break;
        }
        animator.SetBool("isChasing", isChasing); float animationSpeed = agent.velocity.magnitude;

        if (animationSpeed < 0.1f) animationSpeed = 0f;       
        animator.SetFloat("Speed", animationSpeed);

        HandleGroanAudio();
    }
    private void SetRandomDestination()
    {
        if (agent == null || !agent.isOnNavMesh) return;

        float minDistance = Mathf.Max(1.5f, agent.stoppingDistance + 0.5f);

        for (int i = 0; i < 10; i++)
        {
            Vector2 randomCircle = Random.insideUnitCircle * wanderRadius;
            Vector3 randomPos = transform.position + new Vector3(randomCircle.x, 0f, randomCircle.y);

            NavMeshHit hit;
            if (NavMesh.SamplePosition(randomPos, out hit, wanderRadius, NavMesh.AllAreas))
            {
                if (Vector3.Distance(transform.position, hit.position) >= minDistance)
                {
                    agent.SetDestination(hit.position);
                    return;
                }
            }
        }
    }
    public bool PlayerInRange()
    {
        if(player == null) return false;

        return Vector3 .Distance(transform.position, player.position) <= detectRange;
    }

    #region Handle Move System
    private void HandlePatrol()
    {
        if (isWaiting) return;

        if (!agent.pathPending && agent.hasPath && agent.remainingDistance <= agent.stoppingDistance + 0.1f)
        {
            StartCoroutine(WaitAndMove());
        }
    }
    private void HandleChase()
    {
        if (player != null)
        {
            agent.SetDestination(player.position);
        }
    }
    IEnumerator WaitAndMove()
    {
        isWaiting = true;

        yield return new WaitForSeconds(waitTime);

        SetRandomDestination();

        isWaiting = false;
    }
    #endregion
   
    #region UV system
    public void ApplyUV()
    {
        lastUVHitTime = Time.time;
        if (!isSlow)
        {
            isSlow = true;
            var emission = particle.emission;
            emission.enabled = true;
        }

        UVTimer += Time.deltaTime;

        if(ghostType == GhostType.Normal)
        {
            if (UVTimer >= uvKillTime)
            {
                Die();
                var emission = particle.emission;
                emission.enabled = false;
            }
        }
        
    }
    public void RemoveUV()
    {
        
        isSlow = false;
        agent.speed = defaultSpeed;
        var emission = particle.emission;
        emission.enabled = false;
    }
    #endregion
    #region Dead system
    private void Die()
    {
        if(currentState == GhostState.dead) return;
        agent.isStopped = true;
        currentState = GhostState.dead;
        animator.SetBool("isDead", true);

        if (AudioManager.instance != null && ghostDeathSFX != null) AudioManager.instance.PlayEnemySfxSound(ghostDeathSFX);
        

        StartCoroutine(DeathRoutine());
    }

    IEnumerator DeathRoutine()
    {
        yield return new WaitForSeconds(1.5f);
        StartCoroutine(DissolveRoutine());
    }

    private IEnumerator DissolveRoutine()
    {
        float dissolveValue = 0f;

        while (dissolveValue < 20f)
        {
            dissolveValue += Time.deltaTime * 8f;

            dissolveMat.SetVector("_Dissolve_Amount", new Vector2(-0.8f, dissolveValue));
            yield return null;
        }

        Destroy(gameObject);
    }

    private void ResetDissolve()
    {
        if (dissolveMat == null)
            return;

        dissolveMat.SetVector(
            "_Dissolve_Amount",
            new Vector2(-0.8f, 0f));
    }
    #endregion
    private void HandleGroanAudio()
    {
        if (currentState == GhostState.dead || player == null || ghostSoundSFX == null) return;

        groanTimer -= Time.deltaTime;
        if (groanTimer > 0f) return;

        float distToPlayer = Vector3.Distance(transform.position, player.position);
        if (distToPlayer <= groanRange)
        {
            if (AudioManager.instance != null && AudioManager.instance.TryPlayEnemySfxSound(ghostSoundSFX))
            {
                groanTimer = groanInterval + Random.Range(-0.5f, 1.0f);
            }
            else
            {
                // ถ้าเสียงศัตรูเต็มโควตาชั่วคราว ให้รอเช็กใหม่สั้นๆ
                groanTimer = 0.75f;
            }
        }
    }
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, wanderRadius);

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, detectRange);
    }
    private void OnTriggerEnter(Collider other)
    {
        if(other.CompareTag("Player") && currentState != GhostState.dead)
        {
            GameManager.instance.ChangeState(GameState.GameOver);
        }
    }
}
