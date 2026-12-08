using UnityEngine;

public class DamageDetector : MonoBehaviour // this was majorly changed as with out this change zombies would drain player hp
{
    [SerializeField] private PlayerController player;

    private void OnTriggerStay(Collider other)
    {
        EnemyBase enemy = other.GetComponentInParent<EnemyBase>();

        if (enemy != null)
        {
            enemy.GetNextHit(player); // apply damage using the enemy cooldown
        }
    }
}