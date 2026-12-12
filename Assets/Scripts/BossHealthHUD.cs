using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class BossHealthHUD : MonoBehaviour
{

    [SerializeField]
    private GameStateManager gameStateManager;

    [SerializeField] private BossController boss;

    [SerializeField] GameObject bossHUDVisuals;

    [SerializeField] private TMP_Text bossNameText;

    [SerializeField] private Slider bossHealthSlider;
    
    private void OnEnable()
    {
        if (IsValid() == false)
        {
            enabled = false;
            return;
        }

        gameStateManager.OnGameStateChanged += HandleGameStateChanged;
        boss.BossHealth.OnHealthChanged += UpdateHealthDisplay;

        bossNameText.text = boss.BossName;

        bossHealthSlider.minValue = 0;
        bossHealthSlider.value = bossHealthSlider.maxValue = boss.MaximumHealth;

        HandleGameStateChanged(gameStateManager.CurrentState);
    }

    private void UpdateHealthDisplay(int currentHeatlh, int maximumHealth)
    {
        bossHealthSlider.maxValue = maximumHealth;
        bossHealthSlider.value = currentHeatlh;
    }

    private void HandleGameStateChanged(GameState newState)
    {
        bool shouldShowBossHUD = (newState == GameState.BossBattle);

        bossHUDVisuals.SetActive(shouldShowBossHUD);
    }

    private void OnDisable()
    {
        if (gameStateManager != null)
        {
            gameStateManager.OnGameStateChanged -= HandleGameStateChanged;
        }

        if (boss != null && boss.BossHealth != null)
        {
            boss.BossHealth.OnHealthChanged -= UpdateHealthDisplay;
        }
    }

    private bool IsValid()
    {
        if (gameStateManager == null)
        {
            Debug.LogError("BossHealthHUD requires a GameStateManager reference.");
            return false;
        }

        if (boss == null)
        {
            Debug.LogError("BossHealthHud requires a BossController reference");
            return false;
        }

        if (boss.BossHealth == null)
        {
            Debug.LogError("The assigned BossController requires a Health component reference");
            return false;
        }

        if (bossHUDVisuals == null ||
            bossNameText == null ||
            bossHealthSlider == null)
        {
            Debug.LogError("BossHealthHUD is missing one of more of the UI references");
            return false;
        }


        return true;
    }
}
