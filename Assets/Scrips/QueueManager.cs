using System.Collections.Generic;
using UnityEngine;

public class QueueManager : MonoBehaviour
{
    public static QueueManager Instance;

    public Transform[] queuePoints;

    private List<CustomerMovement> customers =
        new List<CustomerMovement>();

    private void Awake()
    {
        Instance = this;
    }

    public int JoinQueue(CustomerMovement customer)
    {
        customers.Add(customer);

        UpdateQueue();

        return customers.Count - 1;
    }

    public void LeaveQueue(CustomerMovement customer)
    {
        customers.Remove(customer);

        UpdateQueue();
    }

    void UpdateQueue()
    {
        for (int i = 0; i < customers.Count; i++)
        {
            customers[i].SetTarget(queuePoints[i]);
        }
    }

    public bool IsFirst(CustomerMovement customer)
    {
        return customers.Count > 0 &&
               customers[0] == customer;
    }

    public bool IsQueueFull()
    {
        return customers.Count >= queuePoints.Length;
    }
}