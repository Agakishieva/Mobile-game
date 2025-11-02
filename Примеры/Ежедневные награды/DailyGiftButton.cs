using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DailyGiftButton : MonoBehaviour
{
    [SerializeField] private DailyGift[] dailyGifts;

    public void UpdateState()
    {
        foreach (DailyGift daily in dailyGifts)
        {
            daily.WorkOnIndicator();
        }
    }
}
