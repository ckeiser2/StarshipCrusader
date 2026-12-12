using UnityEngine;

public class PlayerDefeatController : MonoBehaviour
{
    [SerializeField] private Health playerHealth;

    [SerializeField] private GameStateManager gameStateManager;

    private bool defeatRequested = false;

    private void OnEnable()
    {
        if (playerHealth != null)
        {
            playerHealth.OnHealthChanged += HandlePlayerHealthChanged;
        }
    }

    private void OnDisable()
    {
        if (playerHealth != null)
        {
            playerHealth.OnHealthChanged -= HandlePlayerHealthChanged;
        }
    }

    private void HandlePlayerHealthChanged(int currentHealth, int maxHealth)
    {
        if (defeatRequested == true)
        {
            return;
        }

        if (currentHealth > 0)
        {
            return;
        }

        defeatRequested = true;

        gameStateManager.ChangeState(GameState.Defeat);
        
    }
}
