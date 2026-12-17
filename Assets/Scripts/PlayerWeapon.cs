
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerWeapon : MonoBehaviour
{
    [Header("References")]
    [Tooltip("Primary projectile prefab")]
    [SerializeField] private Projectile projectilePrefab;

    [Tooltip("Secondary projectile prefab")]
    [SerializeField] private Projectile secondaryProjectilePrefab;

    [SerializeField] private TargetingReticleController targetingReticleController;

    [SerializeField] private Transform leftWeaponPoint;
    [SerializeField] private Transform rightWeaponPoint;
    [SerializeField] private Transform midWeaponPoint;

    [Header("Primary Weapon - Standard")]
    [Min(0.1f)]
    [SerializeField] private float M1shotPerSecond = 4f;

    private float M1nextFireTime = 0f;

    [Header("Secondary Weapon - Heavy")]
    [Min(0.1f)]
    [SerializeField] private float M2shotPerSecond = 0.5f;

    private float M2nextFireTime = 0f;

    // Update is called once per frame
    private void Update()
    {
        // Primary weapon
        if (IsPrimaryFireInputHeld() && Time.time >= M1nextFireTime)
        {
            FirePrimary();
            M1nextFireTime = Time.time + (1f / M1shotPerSecond);
        }

        // Secondary weapon
        if (IsSecondaryFireInputHeld() && Time.time >= M2nextFireTime)
        {
            FireSecondary();
            M2nextFireTime = Time.time + (1f / M2shotPerSecond);
        }
    }

    private bool IsPrimaryFireInputHeld()
    {
        bool mouseFireHeld = Mouse.current != null &&
                             Mouse.current.leftButton.isPressed;

        bool gamepadFireHeld = Gamepad.current != null &&
                               Gamepad.current.rightTrigger.isPressed;

        return mouseFireHeld || gamepadFireHeld;
    }

    private bool IsSecondaryFireInputHeld()
    {
        bool mouseFireHeld = Mouse.current != null &&
                             Mouse.current.rightButton.isPressed;

        bool gamepadFireHeld = Gamepad.current != null &&
                               Gamepad.current.leftTrigger.isPressed;

        return mouseFireHeld || gamepadFireHeld;
    }

    [ContextMenu("Fire Primary Volley")]
    private void FirePrimary()
    {
        CreateProjectile(projectilePrefab, leftWeaponPoint);
        CreateProjectile(projectilePrefab, rightWeaponPoint);
    }

    [ContextMenu("Fire Secondary Projectile")]
    private void FireSecondary()
    {
        // Fire from the center of the ship.
        CreateProjectile(secondaryProjectilePrefab, midWeaponPoint);
    }

    private void CreateProjectile(Projectile prefab, Transform weaponPoint)
    {
        if (prefab == null || weaponPoint == null)
        {
            return;
        }

        Projectile newProjectile = Instantiate(
            prefab,
            weaponPoint.position,
            weaponPoint.rotation
        );

        Vector3 aimDirection =
            targetingReticleController.GetAimDirection(weaponPoint.position);

        newProjectile.Initialize(aimDirection);
    }
}
