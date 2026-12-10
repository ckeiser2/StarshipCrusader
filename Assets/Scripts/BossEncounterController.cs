using System;
using UnityEngine;

public class BossEncounterController : MonoBehaviour
{

    [SerializeField] private GameStateManager gameStateManager;

    [SerializeField] private Transform bossTransform;

    [SerializeField] private Transform bossEntryPoint;

    [SerializeField] private Transform bossBattlePoint;

    [Min(0f)] [SerializeField] private float transitionSpeed = 8f;

    [Min(0f)] [SerializeField] private float arrivalDistance = 0.1f;

    private bool isTransitioning;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (isTransitioning == false)
        {
            return;
        }

        MoveBossIntoPosition();
    }

    private void MoveBossIntoPosition()
    {
        float movementStep = transitionSpeed * Time.deltaTime;
        bossTransform.position = Vector3.MoveTowards(bossTransform.position, bossBattlePoint.position, movementStep);

        float distanceFromBattlePoint = Vector3.Distance(bossTransform.position, bossBattlePoint.position);
        if (distanceFromBattlePoint <= arrivalDistance)
        {
            CompleteTransition();
        }
    }

    private void CompleteTransition()
    {
        isTransitioning = false;
        bossTransform.position = bossBattlePoint.position;

        gameStateManager.ChangeState(GameState.BossBattle);

    }

    private void OnEnable()
    {
        if (IsValid() == false)
        {
            Debug.LogWarning(gameObject.name + "does not have a valid boss transition configuration");
            enabled = false;
            return;
        }

        if (gameStateManager.CurrentState != GameState.BossTransition)
        {
            return;
        }

        BeginTransition();
    }

    private void BeginTransition()
    {
        bossTransform.position = bossEntryPoint.position;
        isTransitioning = true;
    }


    private bool IsValid()
    {
        if (gameStateManager == null ||
            bossTransform == null ||
            bossEntryPoint == null ||
            bossBattlePoint == null ||
            transitionSpeed <= 0f)
        {
            return false;
        }

        return true;
    }
}
