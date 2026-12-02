using UnityEngine;

public class WeaponPickup : MonoBehaviour
{
    [SerializeField] private GameObject weaponPrefab;

    private void OnTriggerEnter(Collider other) // same idea as the ammo pickup
    {
        PlayerShooting player = other.GetComponent<PlayerShooting>();

        if (player != null)
        {
            player.AddWeapon(weaponPrefab); //gives the gun and equips it
            Destroy(gameObject);
        }
    }
}