using UnityEngine;
using System;

public class GameStateManager : MonoBehaviour
{

    [SerializeField]
    private GameState startingState = GameState.ScrollingLevel;

    [SerializeField] 
    private GameObject gameplayRoot;

    [SerializeField] 
    private GameObject scrollingLevelRoot;

    [SerializeField] 
    private GameObject bossEncounterRoot;

    [SerializeField] 
    private GameObject resultsRoot;

    public GameState CurrentState
    {
        get;
        private set;
    }

    public event Action<GameState> OnGameStateChanged;
    
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (IsValid() == false)
        {
            Debug.LogWarning(gameObject.name + " does not have a valid gameplay root reference.");

            enabled = false;
            return;
        }

        CurrentState = startingState;
        ApplyCurrentState();
        
        Debug.Log("Starting Game State: " + CurrentState);
    }

    private void ApplyCurrentState()
    {
        gameplayRoot.SetActive(false);
        scrollingLevelRoot.SetActive(false);
        bossEncounterRoot.SetActive(false);
        resultsRoot.SetActive(false);

        bool gameplayIsActive = false;
        bool scrollingLevelIsActive = false;
        bool bossEncounterIsActive = false;
        bool resultsAreActive = false;

        switch (CurrentState)
        {
            case GameState.Starting:
                break;
            
            case GameState.ScrollingLevel:
                gameplayIsActive = true;
                scrollingLevelIsActive = true;
                // gameplayRoot.SetActive(true);
                // scrollingLevelRoot.SetActive(true);
                break;
            
            case GameState.BossTransition:
            case GameState.BossBattle:
                gameplayIsActive = true;
                bossEncounterIsActive = true;
                break;
                // gameplayRoot.SetActive(true);
                // bossEncounterRoot.SetActive(true);
            
            case GameState.Victory:
            case GameState.Defeat:
                resultsAreActive = true;
                resultsRoot.SetActive(true);
                break;
            
            default:
                Debug.LogWarning("Unsupported Game State: " + CurrentState);
                break;
            
        }
        
        gameplayRoot.SetActive(gameplayIsActive);
        scrollingLevelRoot.SetActive(scrollingLevelIsActive);
        bossEncounterRoot.SetActive(bossEncounterIsActive);
        resultsRoot.SetActive(resultsAreActive);
    }

    public void ChangeState(GameState newState)
    {
        if (CurrentState == newState)
        {
            return;
        }

        GameState previousState = CurrentState;

        CurrentState = newState;
        ApplyCurrentState();

        OnGameStateChanged?.Invoke(CurrentState);
        
        Debug.Log("Game State changed from: " + previousState + "to " + CurrentState);
    }
    

    private bool IsValid()
    {
        if (gameplayRoot == null ||
            bossEncounterRoot == null ||
            bossEncounterRoot == null ||
            resultsRoot == null)
        {
            return false;
        }

        return true;
    }
}
