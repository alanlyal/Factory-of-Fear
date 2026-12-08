
using UnityEngine;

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

    public bool GetNextHit(PlayerController player)
    {
        if (player == null || Time.time < nextDamageHit) // if ther is no damage or if the nextDamagehit cooldown isnt finished it will stop the function
        {
            return false;
        }
        nextDamageHit = Time.time + damageCooldown; // apply damage in real time with the cooldown timer
        player.TakeDamage(damage);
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
            Destroy(gameObject);
        }
    }
}