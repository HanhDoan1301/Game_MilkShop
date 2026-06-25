using UnityEngine;

public class CustomerMovement : MonoBehaviour
{
    public Transform exitPoint;
    //public int drinkPrice = 30;
    public float moveSpeed = 2f;
    public bool receivedDrink = false;
    public bool canReceiveDrink = true;
    private float waitTimer = 30f;
    private Transform targetPoint;
    private bool orderShown = false;
    private Animator anim;
    private SpriteRenderer sr;
    public AudioClip wrongOrderSound;
    public AudioClip angrySound;
    private AudioSource audioSource;

    void Start()
    {
        QueueManager.Instance.JoinQueue(this);
        anim = GetComponent<Animator>();
        sr = GetComponentInChildren<SpriteRenderer>();
        audioSource = GetComponent<AudioSource>();
    }

    void Update()
    {
        bool isMoving = false; 

        if (!receivedDrink)
        {
            isMoving = MoveToQueue(); 
            if (QueueManager.Instance.IsFirst(this) && targetPoint != null && Vector2.Distance(transform.position,targetPoint.position) < 0.1f)
            {
                HandleOrder();
            }
        }
        else
        {
            isMoving = LeaveShop(); 
        }

        anim.SetBool("IsRun", isMoving); 
    }

    bool MoveToQueue() 
    {
        if (targetPoint == null)
            return false;

        Vector2 direction = targetPoint.position - transform.position;
        if (direction.x > 0)
            sr.flipX = false;
        else if (direction.x < 0)
            sr.flipX = true;

        bool moving = Vector2.Distance(transform.position, targetPoint.position) > 0.1f;

        if (moving)
        {
            transform.position = Vector2.MoveTowards(transform.position,targetPoint.position,moveSpeed * Time.deltaTime);
        }
        return moving;
    }

    void HandleOrder()
    {
        if (!orderShown)
        {
            orderShown = true;
            CustomerOrder order = GetComponent<CustomerOrder>();
            order.GenerateOrder();
            order.ShowOrder();
        }

        waitTimer -= Time.deltaTime;

        GetComponent<CustomerOrder>().UpdateOrderText(waitTimer);

        if (waitTimer <= 0)
        {
            LeaveAngry();
        }
    }

    public void SetTarget(Transform point)
    {
        targetPoint = point;
    }

    public void ReceiveDrink()
    {
        if (!canReceiveDrink)
            return;

        receivedDrink = true;
        //MoneyManager.Instance.AddMoney(drinkPrice);
        MoneyManager.Instance.AddMoney(PriceManager.Instance.currentPrice);
        SoundManager.Instance.PlayMoneySound();
        QueueManager.Instance.LeaveQueue(this);
        GetComponent<CustomerOrder>().orderBubble.SetActive(false);
        StatisticsManager.Instance.customerServed++;
        StatisticsManager.Instance.correctOrders++;
        StatisticsManager.Instance.revenue += PriceManager.Instance.currentPrice;
    }

    bool LeaveShop() 
    {
        bool moving = Vector2.Distance(transform.position, exitPoint.position) > 0.1f;

        Vector2 direction = exitPoint.position - transform.position;
        if (direction.x > 0)
        {
            sr.flipX = false;
        }
        else if (direction.x < 0)
        {
            sr.flipX = true;
        }

        if (moving)
        {
            transform.position = Vector2.MoveTowards(transform.position, exitPoint.position, moveSpeed * Time.deltaTime);
        }

        if (!moving)
        {
            Destroy(gameObject);
        }

        return moving;
    }

    public void LeaveWrongOrder()
    {
        canReceiveDrink = false;
        receivedDrink = true;
        QueueManager.Instance.LeaveQueue(this);
        //SoundManager.Instance.PlayWrongOrder();
        audioSource.Stop();
        audioSource.clip = wrongOrderSound;
        audioSource.time = 0.65f;
        audioSource.Play();
        GetComponent<CustomerOrder>().orderBubble.SetActive(false);
        NotificationManager.Instance.ShowMessage("Sai đồ uống!");
        StatisticsManager.Instance.wrongOrders++;
        StatisticsManager.Instance.customerLeft++;
    }

    public void LeaveAngry()
    {
        canReceiveDrink = false;
        receivedDrink = true;
        QueueManager.Instance.LeaveQueue(this);
        //SoundManager.Instance.PlayAngrySound();
        audioSource.Stop();
        audioSource.clip = angrySound;
        audioSource.time = 0.9f;
        audioSource.Play();
        GetComponent<CustomerOrder>().orderBubble.SetActive(false);
        NotificationManager.Instance.ShowMessage("Khách đã bỏ đi!");
        StatisticsManager.Instance.customerLeft++;
    }
}