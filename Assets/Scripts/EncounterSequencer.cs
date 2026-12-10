 using UnityEngine;

public class EncounterSequencer : MonoBehaviour
{

    [SerializeField]
    private EnemyEncounter[] encounters = new EnemyEncounter[0];

    [SerializeField]
    private bool beginOnStart = true;

    private int currentEncounterIndex;

    private bool sequenceActive;

    private bool sequenceComplete;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (beginOnStart == true)
        {
            BeginSequence();
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (sequenceActive == false)
        {
            return;
        }

        if (encounters[currentEncounterIndex].HasStarted == true)
        {
            AdvanceSequence();
        }
    }

    private void AdvanceSequence()
    {
        currentEncounterIndex++;
        if (currentEncounterIndex >= encounters.Length)
        {
            CompleteSequence();
            return;
        }
    }

    private void CompleteSequence()
    {
        sequenceActive = false;
        sequenceComplete = true;
        
        Debug.Log(gameObject.name + "completed its encounter sequence.");
    }

    public void BeginSequence()
    {
        if (sequenceActive == true || sequenceComplete == true)
        {
            return;
        }

        if (IsValid() == false)
        {
            Debug.LogWarning(gameObject.name + "does not have a valid encounter sequence.");
            return;
        }

        currentEncounterIndex = 0;
        sequenceActive = true;

        BeginCurrentEncounter();
    }

    private void BeginCurrentEncounter()
    {
        encounters[currentEncounterIndex].BeginEncounter();
    }

    private bool IsValid()
    {
        if (encounters == null || encounters.Length == 0)
        {
            return false;
        }

        for (int encounterIndex = 0; encounterIndex < encounters.Length; encounterIndex++)
        {
            EnemyEncounter currentEncounter = encounters[encounterIndex];

            if (currentEncounter == null)
            {
                return false;
            }

            if (currentEncounter.IsValid() == false)
            {
                return false;
            }
        }
        return true; 
    }
}
