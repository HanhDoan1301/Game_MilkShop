using UnityEngine;

public class CustomerSpawner : MonoBehaviour
{
    public GameObject[] customerPrefab;
    public Transform spawnPoint;
    public Transform exitPoint;
    public float spawnTime = 10f;

    private void Start()
    {
        InvokeRepeating(nameof(SpawnCustomer),0f, spawnTime);
    }

    void SpawnCustomer()
    {
        if (DayManager.Instance.timer <= 120f)
            return;
        if (DayManager.Instance.stopSpawn)
            return;

        // Queue đầy -> không spawn
        if (QueueManager.Instance.IsQueueFull())
        {
            return;
        }

        // Random prefab khách
        int randomIndex = Random.Range(0, customerPrefab.Length);

        Debug.Log(customerPrefab[randomIndex].name);

        GameObject customer = Instantiate(customerPrefab[randomIndex],spawnPoint.position,Quaternion.identity);
        StatisticsManager.Instance.customerArrived++;
        CustomerMovement movement = customer.GetComponent<CustomerMovement>();
        movement.exitPoint = exitPoint;
    }
    public void UpdateSpawnRate()
    {
        int price = PriceManager.Instance.currentPrice;
        //CancelInvoke(nameof(SpawnCustomer));
        CancelInvoke();

        if (price > 50)
        {
            return ;
        }
        if (price > 35)
        {
            spawnTime = 35f;
        }
        else if (price > 30)
        {
            spawnTime = 30f;
        }
        else
        {
            spawnTime = 10f;
        }

        //CancelInvoke();

        InvokeRepeating(nameof(SpawnCustomer), 0f, spawnTime);
    }
}