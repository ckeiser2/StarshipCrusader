using UnityEngine;
using UnityEngine.SceneManagement;

public class ResultsController : MonoBehaviour
{
    [SerializeField] private GameStateManager gameStateManager;
    [SerializeField] private GameObject victoryPanel;
    [SerializeField] private GameObject defeatPanel;

    private bool isRestarting = false;

    public void RestartGame()
    {
        if (isRestarting == true)
        {
            return;
        }

        isRestarting = true;

        Scene currentScene = SceneManager.GetActiveScene();
        SceneManager.LoadScene(currentScene.buildIndex);
    }

    private void OnEnable()
    {
        if (IsValid() == false)
        {
            enabled = false;
            return;
            
        }

        isRestarting = false;

        ShowResult(gameStateManager.CurrentState);

    }

    private void ShowResult(GameState resultState)
    {
        bool victoryIsActive = resultState == GameState.Victory;
        bool defeatIsActive = resultState == GameState.Defeat;

        victoryPanel.SetActive(victoryIsActive);
        defeatPanel.SetActive(defeatIsActive);
    }

    private bool IsValid()
    {
        if (gameStateManager == null)
        {
            Debug.LogError("ResultsController requires a gamestateManager reference.");
            return false;
        }

        if (victoryPanel == null || defeatPanel == null)
        {
            Debug.LogError("ResultsController requires both Result panels.");
            return false;
        }

        return true;
    }
}
