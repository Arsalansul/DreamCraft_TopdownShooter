using System;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(MoveComponent)), RequireComponent(typeof(Rigidbody)), 
 RequireComponent(typeof(CapsuleCollider)), RequireComponent(typeof(Health))]
public class PlayerController : MonoBehaviour
{
    [SerializeField] private Transform weaponDummy;
    [SerializeField] private List<GameObject> weaponsPrefabs;
    
    private IHealth health;
    private MoveComponent moveComponent;

    private IWeapon weapon;
    private int weaponIndex;
    private List<IWeapon> weapons = new();

    void Start()
    {
        health = GetComponent<IHealth>();
        health.OnDeath += OnDeath;
        
        moveComponent = GetComponent<MoveComponent>();
        moveComponent.SetCanMove(true);

        InstanceWeapon();
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Q))
        {
            SwitchWeapon();
        }

        if (Input.GetMouseButton(0))
        {
            weapon.Fire();
        }
    }

    private void SwitchWeapon()
    {
        (weapon as MonoBehaviour).gameObject.SetActive(false);
        weaponIndex = (weaponIndex + 1) % weaponsPrefabs.Count;
        InstanceWeapon();
    }

    private void OnDeath(IHealth health)
    {
        moveComponent.SetCanMove(false);
    }

    private void InstanceWeapon()
    {
        if (weaponIndex < weapons.Count)
        {
            (weapons[weaponIndex] as MonoBehaviour).gameObject.SetActive(true);
            weapon = weapons[weaponIndex];
            return;
        }
        weapon = Instantiate(weaponsPrefabs[weaponIndex], weaponDummy).GetComponent<IWeapon>();
        weapons.Add(weapon);
    }
}
