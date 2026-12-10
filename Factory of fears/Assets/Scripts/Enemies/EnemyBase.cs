
using UnityEngine;
using UnityEngine.AI;

//ALL ENEMIES INHERIT ENEMYBASE
//HEALTH AND DAMAGE SETTINGS CHANGED IN EDITOR

// animator != null is for if your using zombieV2
public class EnemyBase : MonoBehaviour
{
    [Header("Enemy Settings")]
    [SerializeField] protected int hp = 30;
    [SerializeField] protected int damage = 10;
    [SerializeField] protected float damageCooldown = 2; // 2 second cooldown

    [Header("Score Settings")]
    [SerializeField] protected int perShot = 10;
    [SerializeField] protected int perKill = 50;

    [Header("UI")]
    [SerializeField] protected UIManager UICanvas;
    private float nextDamageHit;
   

    [Header("Animation")] // check the animator to see the set up
     private Animator animator;
    private bool isDead;
   private NavMeshAgent zombieAgent;
    private CapsuleCollider zombieHitbox;
    private ZombieSounds sounds;
    public void Start()
    {
        animator = GetComponentInChildren<Animator>();
        zombieAgent = GetComponent<NavMeshAgent>();
        zombieHitbox = GetComponent<CapsuleCollider>();
        sounds = GetComponent<ZombieSounds>();
    }
    public void Update()
    {
        if (animator == null || zombieAgent == null || isDead)
        {
            return;
        }
        animator.SetBool("isWalking", zombieAgent.velocity.magnitude > 0.1f); // if the zombies moves at all it triggers the bool for iswalking, 0.1 like like even if its and inch 
    }
    public bool GetNextHit(PlayerController player)
    {
        if (player == null || Time.time < nextDamageHit || isDead) // if there is no damage or if the nextDamagehit cooldown isnt finished it will stop the function
        {
            return false;
        }
        player.TakeDamage(damage);
        if (sounds != null) sounds.PlayAttack();
        if (animator != null)
        {
            animator.SetTrigger("attack"); // checks the condition to allow the zombie to play the attack animation
        }
        nextDamageHit = Time.time + damageCooldown; // apply damage in real time with the cooldown timer
        return true;
    }
    public int GetDamage()
    {
        return damage;
    }

    public virtual void TakeDamage(int amount)
    {
        if (isDead)
        {
            return;
        }
        hp -= amount;
        if (sounds != null)
        {
            if (hp <= 0) sounds.PlayDeath();
            else sounds.PlayHurt();
        }
        UICanvas.givePoints(perShot);

        if (hp <= 0)
        {
            UICanvas.givePoints(perKill);
            isDead = true;
            if (animator != null)
            {
                animator.SetTrigger("dead"); // plays the dead animation
            }
            zombieAgent.enabled = false; // disable navMeshAgent when zombie dies
            zombieHitbox.enabled = false; // disables the collider so the player doesnt get stuck on a dead body
            Destroy(gameObject, 2f);// added 2f just we the player can say the zombie dying animation 
           
        }
    }
}