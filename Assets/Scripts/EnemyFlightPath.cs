using Unity.VisualScripting;
using UnityEngine;

public class EnemyFlightPath : MonoBehaviour
{
    
    [SerializeField]
    private Transform[] pathPoints = new Transform[0];

    [SerializeField]
    private Color pathColor = Color.cyan;
    
    [Min(0.05f)]
    [SerializeField]
    private float pointRadius = 0.25f;

    [SerializeField] 
    private bool alwaysDrawGizmos = false;
    
    public int PointCount
    {
        get
        {
            if (pathPoints == null)
            {
                return 0;
            }
            return pathPoints.Length;
        }
    }

    public Transform GetPoint(int index)
    {
        if (index < 0 || index >= PointCount)
        {
            Debug.LogWarning("Attempted to access an invalid point index: " + index);
            return null;
        }

        return pathPoints[index];
    }

    [ContextMenu("Validate Path")]
    public bool IsValid()
    {
        if (PointCount < 2)
        {
            return false;
        }

        for (int i = 0; i < PointCount - 1; i++)
        {
            if (pathPoints[i] == null)
            {
                return false;
            }
        }

        return true;
    }

    private void OnDrawGizmosSelected()
    {
        if (pathPoints == null || pathPoints.Length <= 0)
        {
            return;
        }

        for (int i = 0; i < pathPoints.Length; i++)
        {
            Transform currentPoint = pathPoints[i];

            if (currentPoint == null)
            {
                continue;
            }

            if (i == 0)
            {
                Gizmos.color = Color.green;
                
            }
            else if (i == pathPoints.Length - 1)
            {
                Gizmos.color = Color.red;
            }
            else
            {
                Gizmos.color = pathColor;
            }
            Gizmos.DrawSphere(currentPoint.position, pointRadius);

            if (i >= pathPoints.Length - 1)
            {
                continue;
            }

            Transform nextPoint = pathPoints[i + 1];
            if (nextPoint == null)
            {
                continue;
            }

            Gizmos.color = pathColor;
            Gizmos.DrawLine(currentPoint.position, nextPoint.position);
        }
    }
    
    private void OnDrawGizmos()
    {
        if (alwaysDrawGizmos)
        {
        
            OnDrawGizmosSelected();
        
        }
    
    }

}

