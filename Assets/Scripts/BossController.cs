using UnityEngine;


public class BossController : MonoBehaviour
{
    [SerializeField] private string bossName = "The Dreadnought";

    [SerializeField] private int maximumHealth = 100;

    [SerializeField] private Health bossHealth;

    [SerializeField]
    private GameStateManager gameStateManager;

    [SerializeField] 
    private BossWeakPoint firstWeakPoint;
    
    [SerializeField] 
    private BossWeakPoint secondWeakPoint;
    
    [SerializeField] 
    private BossWeakPoint thirdWeakPoint;

    [SerializeField] private ParticleSystem phaseTransitionEffect;

    [Range(0f, 1f)]
    [SerializeField]
    private float secondPhaseHealthPercentage = 0.5f;

    private bool secondPhaseStarted = false;
    private bool bossDefeated = false;
    

    [SerializeField]
    private Transform defeatEffectPoint;
    
    [SerializeField]
    private ParticleSystem bossDefeatEffectPrefab;
    
    [Min(0.1f)]
    [SerializeField]
    private float defeatEffectLifetime = 2.5f;
    
    public string BossName
    {
        get { return bossName; }
    }

    public int MaximumHealth
    {
        get { return maximumHealth; }
    }

    public Health BossHealth
    {
        get { return bossHealth; }
    }

    private void Start()
    {
        if (bossHealth == null)
        {
            Debug.LogError("BossController requires a health component reference.");
            enabled = false;
            return;
        }

        if (gameStateManager == null)
        {
            return;
        }

        if (firstWeakPoint == null)
        {
            return;
        }
        if (secondWeakPoint == null)
        {
            return;
        }
        if (thirdWeakPoint == null)
        {
            return;
        }

        secondPhaseStarted = false;
        
        
        bossHealth.Initialize(maximumHealth);

        HandleGameStateChanged(gameStateManager.CurrentState);
    }

    private void OnEnable()
    {
        if (gameStateManager != null)
        {
            gameStateManager.OnGameStateChanged += HandleGameStateChanged;
        }

        if (bossHealth != null)
        {
            bossHealth.OnHealthChanged += HandleBossHealthChanged;
        }
    }



    private void OnDisable()
    {
        if (gameStateManager != null)
        {
            gameStateManager.OnGameStateChanged -= HandleGameStateChanged;
        }
        
        if (bossHealth != null)
        {
            bossHealth.OnHealthChanged += HandleBossHealthChanged;
        }
    }
    
    private void HandleBossHealthChanged(int current, int max)
    {
        if (bossDefeated == true)
        {
            return;
        }

        if (current <= 0)
        {
            DefeatBoss();
            return;
        }
        
        if (secondPhaseStarted == true)
        {
            return;
        }

        float currentHealthPercent = (float)current / max;

        if (currentHealthPercent <= secondPhaseHealthPercentage)
        {
            BeginSecondPhase();
        }
    }

    private void DefeatBoss()
    {
        bossDefeated = true;
        ApplyWeakPointState();

        SpawnDeathEffect();

        gameStateManager.ChangeState(GameState.Victory);
        
    }

    private void SpawnDeathEffect()
    {
        if (bossDefeatEffectPrefab == null || defeatEffectPoint == null)
        {
            return;
        }

        ParticleSystem defeatEffect =
            Instantiate(bossDefeatEffectPrefab, defeatEffectPoint.position, defeatEffectPoint.rotation);

        defeatEffect.Play();

        Destroy(defeatEffect.gameObject, defeatEffectLifetime);
    }

    private void BeginSecondPhase()
    {
        secondPhaseStarted = true;

        if (phaseTransitionEffect != null)
        {
            phaseTransitionEffect.Play();
        }

        ApplyWeakPointState();
    }

    private void ApplyWeakPointState()
    {
        bool bossBattleIsActive =
            (gameStateManager.CurrentState == GameState.BossBattle) &&
            (bossDefeated == false);
        
        bool firstWeakPointIsActive = bossBattleIsActive && secondPhaseStarted == false;
        bool secondWeakPointIsActive = bossBattleIsActive && secondPhaseStarted == true;
        bool thirdWeakPointIsActive = bossBattleIsActive && secondPhaseStarted == true;
        
        firstWeakPoint.transform.parent.gameObject.SetActive(firstWeakPointIsActive);
        firstWeakPoint.SetVulnerable(firstWeakPointIsActive);
        
        secondWeakPoint.transform.parent.gameObject.SetActive(secondWeakPointIsActive);
        secondWeakPoint.SetVulnerable(secondWeakPointIsActive);

        thirdWeakPoint.transform.parent.gameObject.SetActive(thirdWeakPointIsActive);
        thirdWeakPoint.SetVulnerable(thirdWeakPointIsActive);

    }

    private void HandleGameStateChanged(GameState newState)
    {
        ApplyWeakPointState();
    }


    public void TakeDamage(int damageAmount)
    {
        if (bossDefeated == true)
        {
            return;
        }
        
        
        if (gameStateManager.CurrentState != GameState.BossBattle)
        {
            
            return;
        }

        bossHealth.TakeDamage(damageAmount);
    }
}
