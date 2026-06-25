[System.Serializable]
public class DayStatistics
{
    public int day;

    public int customerArrived;
    public int customerServed;
    public int customerLeft;

    public int correctOrders;
    public int wrongOrders;

    public int revenue;
    public int expense;

    public int Profit()
    {
        return revenue - expense;
    }
}