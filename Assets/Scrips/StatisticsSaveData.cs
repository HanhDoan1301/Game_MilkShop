using System;
using System.Collections.Generic;

[Serializable]
public class StatisticsSaveData
{
    public List<DayStatistics> history = new List<DayStatistics>();
}