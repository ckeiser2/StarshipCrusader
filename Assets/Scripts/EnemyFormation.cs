using UnityEngine;

public class EnemyFormation : MonoBehaviour
{

    [SerializeField] 
    private GameObject enemyPrefab;

    [SerializeField] 
    private Transform[] formationSlots = new Transform[0];
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (IsValid() == false)
        {
            enabled = false;
            return;
        }

        CreateFormation();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void CreateFormation()
    {
        for (int slotIndex = 0; slotIndex < formationSlots.Length; slotIndex++)
        {
            Transform currentSlot = formationSlots[slotIndex];

            CreateEnemy(currentSlot);
        }
    }

    private void CreateEnemy(Transform formationSlot)
    {
        GameObject newEnemy = Instantiate(enemyPrefab, formationSlot);
        newEnemy.transform.localPosition = Vector3.zero;
        newEnemy.transform.localEulerAngles = Vector3.zero;
        newEnemy.transform.localScale = Vector3.one;
    }

    private bool IsValid()
    {
        if (enemyPrefab == null)
        {
            return false;
        }

        if (formationSlots == null || formationSlots.Length == 0)
        {
            for (int slotIndex = 0; slotIndex < formationSlots.Length; slotIndex++)
            {
                if (formationSlots[slotIndex] == null)
                {
                    return false;
                }
            }
        }

        return true;
    }
}
