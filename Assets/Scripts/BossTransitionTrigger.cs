using UnityEngine;

public class BossTransitionTrigger : MonoBehaviour
{
    [SerializeField]
    private GameStateManager gameStateManager;

    private bool hasTriggered = false;
    
    

    private void OnTriggerEnter(Collider other)
    {
        if (hasTriggered == true)
        {
            return;
        }

        if (other.CompareTag("Player") == false)
        {
            return;
        }

        if (gameStateManager == null)
        {
            Debug.LogWarning(gameObject.name + "does not have a Game State Manager reference.");
            return;
        }

        if (gameStateManager.CurrentState != GameState.ScrollingLevel)
        {
            return;
        }

        hasTriggered = true;

        gameStateManager.ChangeState(GameState.BossTransition);
    }
    
}
