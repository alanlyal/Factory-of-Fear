using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerShooting : MonoBehaviour
{
    [Header("Weapon")]
    [SerializeField] private Weapon currentWeapon;
    [SerializeField] private Transform weaponHolder;

    [Header("Input Actions")]
    [SerializeField] private InputActionReference shootAction;
    [SerializeField] private InputActionReference reloadAction;
    [SerializeField] private InputActionReference switchAction;

    private List<Weapon> weapons = new List<Weapon>();
    private int currentIndex = 0;

    private void Awake()
    {
        // starting gun goes first in the list
        if (currentWeapon != null)
        {
            weapons.Add(currentWeapon);
        }
    }

    private void OnEnable()
    {
        shootAction.action.Enable();
        reloadAction.action.Enable();
        switchAction.action.Enable();
    }

    private void OnDisable()
    {
        shootAction.action.Disable();
        reloadAction.action.Disable();
        switchAction.action.Disable();
    }

    private void Update()
    {
        if (Time.timeScale != 0)
        {
            if (switchAction.action.WasPressedThisFrame())
            {
                SwitchWeapon();
            }

            if (currentWeapon == null)
            {
                return;
            }

            if (reloadAction.action.WasPressedThisFrame())
            {
                currentWeapon.StartReload();
            }

            if (shootAction.action.IsPressed())
            {
                currentWeapon.Shoot();
            }
        }
    }

    // goes to the next gun, loops back to the first
    private void SwitchWeapon()
    {
        if (weapons.Count < 2)
        {
            return;
        }

        currentIndex = (currentIndex + 1) % weapons.Count;
        EquipWeapon(currentIndex);
    }

    // turns on the picked gun and hides the rest
    private void EquipWeapon(int index)
    {
        for (int i = 0; i < weapons.Count; i++)
        {
            weapons[i].gameObject.SetActive(i == index);
        }

        currentWeapon = weapons[index];
        currentWeapon.RefreshUI();
    }

    public void AddWeapon(GameObject weaponPrefab)
    {
        GameObject newWeapon = Instantiate(weaponPrefab, weaponHolder);
        weapons.Add(newWeapon.GetComponent<Weapon>());
        currentIndex = weapons.Count - 1;
        EquipWeapon(currentIndex);
    }

    public void AddAmmo(int amount)
    {
        if (currentWeapon == null)
        {
            return;
        }

        currentWeapon.AddAmmo(amount);
    }
}