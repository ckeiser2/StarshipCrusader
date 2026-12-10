using UnityEngine;

public class EnemyPathFollower : MonoBehaviour
{

    [SerializeField] 
    private EnemyFlightPath flightPath;

    
    [Min(0f)]
    [SerializeField]
    private float movementSpeed = 8f;

    [Min(0.01f)]
    [SerializeField] private float arrivalDistance = 0.1f;

    [SerializeField]
    private bool destroyAtPathEnd = true;

    private int currentPathIndex;

    private bool pathComplete;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (flightPath == null || flightPath.IsValid() == false)
        {
            Debug.LogWarning(gameObject.name + " cannot follow its path");
            enabled = false;
            return;
        }

        BeginPath();
    }

    void Update()
    {
        FollowPath();
    }

    private void FollowPath()
    {
        if (pathComplete == true)
        {
            return;
        }

        Transform currentPoint = flightPath.GetPoint(currentPathIndex);
        Vector3 targetPosition = currentPoint.position;

        float movementStep = movementSpeed * Time.deltaTime;

        transform.position = Vector3.MoveTowards(transform.position, targetPosition, movementStep);

        float distanceFromPoint = Vector3.Distance(transform.position, targetPosition);

        if (distanceFromPoint <= arrivalDistance)
        {
            AdvancePoint();
        }
        
        
    }

    public void AssignPath(EnemyFlightPath newFlightPath)
    {
        flightPath = newFlightPath;
    }

    private void BeginPath()
    {
        transform.position = flightPath.GetPoint(0).position;

        currentPathIndex = 1;
        pathComplete = false;

        FaceCurrentPoint();
    }

    private void FaceCurrentPoint()
    {
        Transform currentPoint = flightPath.GetPoint(currentPathIndex);
        transform.LookAt(currentPoint.position);
        
    }

    private void AdvancePoint()
    {
        currentPathIndex++;

        if (currentPathIndex >= flightPath.PointCount)
        {
            CompletePath();
        }
        
        FaceCurrentPoint();
    }

    private void CompletePath()
    {
        pathComplete = true;

        if (destroyAtPathEnd == true)
        {
            Destroy(gameObject);
        }
    }
}
