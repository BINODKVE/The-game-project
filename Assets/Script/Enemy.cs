using UnityEngine;
using System.Collections;
using UnityEngine .AI;
using System.Linq;
public class Enemy : MonoBehaviour
{
    public int health=100;
    public Material hitMat;

    private Rigidbody rb;
    private Renderer rend;
    private Material origanalMaterial;
    private bool isDead=false;

    
    public int currentPointIndex=0;
    public Vector3 currentTarget;
    public float positionThreshole;
    public float idleTime=5f;
    public float attackDistance=5f;
    public float maxVisionDistance=20f;
    public float minChasingHealth=30f;
    public GameObject weaponFlash;
    public GameObject bulletPrefab;
    public Transform bulletSpawnPoint;

    public AudioClip shootingSFX;
    
    public float bloom;
    public float fireRate;
    private float LastShortTime=0f;

    public Transform[]patrolPoints;
    private float idleTimeCounter;
    private Transform playerTransform;
    private bool canseePlayer;
    private Vector3 lastKnownPlayerPosition;



    private NavMeshAgent agent;

    public enum State{Idle,Patrolling,Chasing,Attacking};
    public State state=State.Idle;
    public Transform patrolPointParent;

void Start()
{
    // Enemy ko components khojne
    rb = GetComponent<Rigidbody>();
    rend = GetComponent<Renderer>();
    agent = GetComponent<NavMeshAgent>();

    // Original material save garne
    if (rend != null)
    {
        origanalMaterial = rend.material;
    }

    // Player khojne
    GameObject playerObject = GameObject.FindGameObjectWithTag("Player");

    if (playerObject != null)
    {
        playerTransform = playerObject.transform;
    }
    else
    {
        Debug.LogError("Player tag bhayeko object bhetiyena!");
    }

    // Patrol points khojne
    if (patrolPointParent != null)
    {
        patrolPoints = patrolPointParent
            .GetComponentsInChildren<Transform>()
            .Where(t => t != patrolPointParent)
            .ToArray();
    }
    else
    {
        Debug.LogError("Patrol Point Parent assign gareko chaina!");
    }

    // Suruko patrol point set garne
    if (patrolPoints != null && patrolPoints.Length > 0)
    {
        currentTarget = patrolPoints[0].position;
    }
    else
    {
        Debug.LogError("Patrol points ko list khali chha!");
    }

    idleTimeCounter = idleTime;
}

     private void OnCollisionEnter(Collision collision)
{
     if (isDead)
        return;
    // ठोकिएको वस्तुमा Bullet script छ कि खोज्ने
    Bullet hitBullet =
        collision.gameObject.GetComponentInParent<Bullet>();

    // गोली होइन भने damage नदिने
    if (hitBullet == null)
        return;

    // गोलीमा राखिएको damage अनुसार HP घटाउने
    health = Mathf.Max(0, health - hitBullet.damage);

    Debug.Log(
        "Enemy लाई " + hitBullet.damage +
        " damage लाग्यो। बाँकी HP: " + health
    );

    if (health <= 0)
    {
        Die();
    }
    else if (rend != null && hitMat != null)
    {
        StartCoroutine(Blink());
    }
 }

 void Die()
{
    // एउटै enemy दुईपटक नगन्ने।
    if (isDead)
        return;

    isDead = true;

    GameMenuController menu =
        FindFirstObjectByType<GameMenuController>();

    if (menu != null)
    {
        menu.EnemyDefeated();
    }

    Destroy(gameObject);
}

    
    IEnumerator Blink()
    {
        rend.material=hitMat;
        yield return new WaitForSeconds(0.1f);
        rend.material=origanalMaterial;
    }

    private void Update()
    {
        LookForPlayer();

        switch (state)
        {
            case State.Idle:
            Idle();
            break;

            case State.Patrolling:
            Patrolling();
            break;

            case State.Attacking:
            Attacking();
            break;

            case State.Chasing:
            Chasing();
            break;
        }

        rb.linearVelocity=Vector3.zero;

        LookAtPlayer();
        SetLastKnownPlayerPosition();

    }
    private void LookForPlayer()
    {
        Vector3 directionTopPlayer=playerTransform.position-transform.position;
         if(Physics.Raycast(transform.position,directionTopPlayer,out RaycastHit hit, maxVisionDistance))
        {
            canseePlayer=hit.transform==playerTransform;
            if(canseePlayer&& state!=State.Attacking)
            {
                state=State.Chasing;
            }
        }
        
    }
    private void Idle()
    {
        agent. ResetPath();
        
        idleTimeCounter-=Time.deltaTime;

        if (idleTimeCounter < 0)
        {
            state=State.Patrolling;
            idleTimeCounter=idleTime;
        }
        
    }
    private void Patrolling()
    {
        if(Vector3.Distance(currentTarget,transform.position)<positionThreshole)
        {
            float chance=Random.Range(0,100);

            if (chance < 10)
            {
                state=State.Idle;
                return;
            }
            currentPointIndex++;
            currentTarget=patrolPoints[currentPointIndex%patrolPoints.Length].position;
        }
        else
        {
            agent.SetDestination(currentTarget);
        }

    }
    private void Attacking()
    {
        idleTimeCounter=idleTime;
        agent.ResetPath();
        shoot();


        if(Vector2.Distance(transform.position,playerTransform.position)>attackDistance|| !canseePlayer)
        {
         if (health < minChasingHealth)
         {
            state=State.Patrolling;

         }
         else
         {
            state=State.Chasing;
         }
        }
        
        
    }
    private void Chasing()
    {
        idleTimeCounter=idleTime;
        agent.SetDestination(lastKnownPlayerPosition);

        if (health < minChasingHealth)
        {
            state=State.Patrolling;
        }
        else if(Vector3.Distance(transform.position,playerTransform.position)<=attackDistance&&canseePlayer)
        {
            state=State.Attacking;
        }
        else if(Vector3.Distance(transform.position,playerTransform.position)>maxVisionDistance)
        {
            state=State.Patrolling;
        }
         else if(Vector3.Distance(transform.position,playerTransform.position)<positionThreshole&& !canseePlayer)
        {
            state=State.Patrolling;
        }
        
        
    }
    private void LookAtPlayer()
    {
        if(canseePlayer)
        {
            transform.LookAt(new Vector3(playerTransform.position.x,transform.position.y,playerTransform.position.z));
        }
        
    }
    private void SetLastKnownPlayerPosition()
    {
        if (canseePlayer)
        {
            lastKnownPlayerPosition=playerTransform.position;
        }
    }
    
    private void shoot()
  {
    if (Time.time > LastShortTime + fireRate)
    {
        Vector3 directionToPlayer =  playerTransform.position - bulletSpawnPoint.position;

        directionToPlayer.Normalize();

        Quaternion bullerRotation =Quaternion.LookRotation(directionToPlayer);
           

        float maxInaccuracy = 10f;
        float currentInaccuracy = bloom * maxInaccuracy;

        float randomJaw = Random.Range(-currentInaccuracy, currentInaccuracy);    
      

        float randomPitch = Random.Range(-currentInaccuracy, currentInaccuracy);

        // Timro rotation mai random angle jodne
        bullerRotation *= Quaternion.Euler(randomPitch,randomJaw,0f);

        AudioManager.Instance.PlaySFX(shootingSFX,0.5f);
        

        // Final rotation use garera bullet nikalne
        Instantiate(bulletPrefab, bulletSpawnPoint.position,bullerRotation);
        

        Instantiate( weaponFlash,  bulletSpawnPoint.position,bulletSpawnPoint.rotation);
        

        LastShortTime = Time.time;
    }

    
  }

}
