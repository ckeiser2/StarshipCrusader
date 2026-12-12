using UnityEngine;

public class BossWeakPoint : MonoBehaviour, IDamageable
{
    // [SerializeField]
    // private Health weakPointHealth;

    [SerializeField] private BossController boss;

    
    [SerializeField]
    private ParticleSystem hitEffect;

    private bool isVulnerable = false;

    public void SetVulnerable(bool shouldBeVulnerable)
    {
        isVulnerable = shouldBeVulnerable;
    }
    
    // [Min(1)] 
    // [SerializeField]
    // private int maximumHealth = 3;
    


    public void TakeDamage(int damageAmount)
    {
        if (boss == null)
        {
            Debug.LogError("BossWeakpoint requires a BossController reference");
            return;
        }

        if (isVulnerable == false)
        {
            return;
        }

        boss.TakeDamage(damageAmount);

        if (hitEffect != null)
        {
            hitEffect.Play();
        }
    }


}
