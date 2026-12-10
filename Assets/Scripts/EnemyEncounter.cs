using UnityEngine;

public class EnemyEncounter : MonoBehaviour
{

    [SerializeField] 
    private GameObject formationPrefab;

    [SerializeField] 
    private EnemyFlightPath flightPath;

    [SerializeField] 
    private float startDelay = 0f;
    
    [SerializeField]
    private bool beginOnStart = true;

    private float remainingDelay;

    private bool isCountingDown;

    private bool encounterStarted;

    public bool HasStarted
    {
        get
        {
            return encounterStarted;
        }
    }
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (beginOnStart == true)
        {
            BeginEncounter();
        }
    }

    private void CreateEncounter()
    {
        isCountingDown = false;
        encounterStarted = true;

        GameObject formationInstance = Instantiate(formationPrefab);
        EnemyPathFollower pathFollower = formationInstance.GetComponent<EnemyPathFollower>();
        
        pathFollower.AssignPath(flightPath);
    }

    public void BeginEncounter()
    {


        if (IsValid() == false)
        {
            Debug.LogWarning(gameObject.name + " does not have a valid encounter configuration.");
            return;
        }

        remainingDelay = startDelay;
        isCountingDown = true;

        if (remainingDelay <= 0f)
        {
            CreateEncounter();
        }
    }

    public bool IsValid()
    {
        if (formationPrefab == null)
        {
            return false;
        }

        if (flightPath == null)
        {
            return false;
        }

        EnemyPathFollower pathFollower = formationPrefab.GetComponent<EnemyPathFollower>();
        if (pathFollower == null)
        {
            return false;
        }

        return true;
    }

    // Update is called once per frame
    void Update()
    {
        if (isCountingDown == false)
        {
            return;
        }

        remainingDelay -= Time.deltaTime;

        if (remainingDelay <= 0f)
        {
            CreateEncounter();
        }
    }
}
