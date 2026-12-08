
using UnityEngine;
using UnityEngine.AI;

//ALL ENEMIES INHERIT ENEMYBASE
//HEALTH AND DAMAGE SETTINGS CHANGED IN EDITOR
public class EnemyBase : MonoBehaviour
{
    [Header("Enemy Settings")]
    [SerializeField] protected int hp = 30;
    [SerializeField] protected int damage = 10;
    [SerializeField] protected float damageCooldown = 3; // 3 second cooldown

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
    public void Start()
    {
        animator = GetComponentInChildren<Animator>();
        zombieAgent = GetComponent<NavMeshAgent>();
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
        nextDamageHit = Time.time + damageCooldown; // apply damage in real time with the cooldown timer
        player.TakeDamage(damage);
        if (animator != null)
        {
            animator.SetTrigger("attack"); // checks the condition to allow the zombie to play the attack animation
        }
        return true;
    }
    public int GetDamage()
    {
        return damage;
    }

    public virtual void TakeDamage(int amount)
    {
        hp -= amount;
        UICanvas.givePoints(perShot);

        if (hp <= 0)
        {
            UICanvas.givePoints(perKill);
            isDead = true;
            if (animator != null)
            {
                animator.SetTrigger("dead"); // plays the dead animation
            }
            Destroy(gameObject, 2.5f);// added 2.5f just we the player can say the zombie dying animation 
           
        }
    }
}