using System;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(MoveComponent)), RequireComponent(typeof(Rigidbody)), 
 RequireComponent(typeof(CapsuleCollider)), RequireComponent(typeof(Health))]
public class PlayerController : MonoBehaviour
{
    [SerializeField] private Transform weaponDummy;
    [SerializeField] private List<GameObject> weaponsPrefabs;
    [SerializeField] private MoveComponent moveComponent;
    [SerializeField] private Health health;

    private IWeapon weapon;
    private int weaponIndex;
    private List<IWeapon> weapons = new();

    void Start()
    {
        health.OnDeath += OnDeath;
        health.Heal(health.Max);
        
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
        
        if (!moveComponent.CanMove) return;
        CheckMoveInput();
    }

    public void TakeDamage(int enemyDamage)
    {
        health.Damage(enemyDamage);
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
        GameEvents.InvokeOnPlayerDeath(this);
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
    
    private void CheckMoveInput()
    {
        var horizontalInput = Input.GetAxis("Horizontal");
        var verticalInput = Input.GetAxis("Vertical");

        if (horizontalInput != 0 || verticalInput != 0)
        {
            moveComponent.Move(Vector3.right * horizontalInput + Vector3.forward * verticalInput);
        }
        
        var ray = Camera.main.ScreenPointToRay(Input.mousePosition);

        if (Physics.Raycast(ray, out var hit))
        {
            moveComponent.Rotate(hit.point - transform.position);
        }
    }
}
