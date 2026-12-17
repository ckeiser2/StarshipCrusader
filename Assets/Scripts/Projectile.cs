using UnityEngine;

public class Projectile : MonoBehaviour
{
    [Header("References")]
    [Tooltip("The Rigidbody used to move the projectile.")]
    [SerializeField] private Rigidbody projectileRigidBody;

    [Header("Movement")]
    [SerializeField] private float movementSpeed = 40f;
    [SerializeField] private float lifetime = 5f;

    [Header("Damage")]
    [Tooltip("Amount of health removed when hitting a valid target.")]
    [Min(1)]
    [SerializeField] private int damageAmount = 1;

    public void Initialize(Vector3 direction)
    {
        if (projectileRigidBody == null)
        {
            Debug.LogError("Projectile Rigidbody is missing!", this);
            Destroy(gameObject);
            return;
        }

        Vector3 normalizedDirection = direction.normalized;

        transform.forward = normalizedDirection;

        projectileRigidBody.linearVelocity = normalizedDirection * movementSpeed;

        Destroy(gameObject, lifetime);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent(out IDamageable damageable))
        {
            damageable.TakeDamage(damageAmount);
        }

        Debug.Log("Projectile overlapped: " + other.gameObject.name);

        Destroy(gameObject);
    }
}