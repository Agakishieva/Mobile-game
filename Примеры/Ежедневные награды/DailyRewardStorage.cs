using System.Collections;
using UnityEngine;
using System;
using UnityEngine.UI;

public class DailyRewardStorage : MonoBehaviour
{
    [SerializeField] private RewardStore[] stores;
    [SerializeField] private GameObject timer;

    private void Start()
    {
        Init();
    }

    private void Init()
    {
        StopAllCoroutines();

        // hide timer field by default
        timer.SetActive(false);

        long dateUnix = Configs.unixTime;
        int? nextDate = GameSettings.GetStoredIntClean(DailyRewardService.nextRewardDateKey);
        int diffDate = nextDate != null ? (int)(nextDate - dateUnix) : 0;

        RewardStore closedMinimal = null;
        RewardStore opened = null;

        for (int storeIndex = 0; storeIndex < 7; storeIndex++)
        {
            RewardStore store = stores[storeIndex];

            if (store.state == RewardStore.RewardState.closed)
            {
                closedMinimal = store;
                break;
            }
            else if (store.state == RewardStore.RewardState.opened)
            {
                opened = store;
            }
        }

        if (closedMinimal != null && opened == null)
        {
            if (opened == null)
            {
                if (diffDate > 0)
                {
                    StartCoroutine(Timer(diffDate));
                }
                else if (diffDate <= 0)
                {

                    closedMinimal.Open();
                }
            }
        }
        else if (opened != null)
        {
            //do nothing
        }

        foreach (RewardStore rewardStore in stores)
        {
            rewardStore.stateChange.AddListener(ProcessUpdateEvent);
        }
    }

    public RewardStore GetRewardStoreByIndex(int index)
    {
        foreach (RewardStore rewardStore in stores)
        {
            if (rewardStore.index == index)
            {
                return rewardStore;
            }
        }
        return null;
    }

    private void ProcessUpdateEvent(int index)
    {
        RewardStore store = GetRewardStoreByIndex(index);
        if (store.state == RewardStore.RewardState.claimed)
        {
            long dateUnix = (DateTime.Now.ToUniversalTime().Ticks - 621355968000000000) / 10000000;
            int nextDate = (int)(dateUnix + 24 * 60 * 60);
            GameSettings.StoreInt(DailyRewardService.nextRewardDateKey, nextDate);
            CountTime();
        }
    }

    private void CountTime()
    {
        long dateUnix = (DateTime.Now.ToUniversalTime().Ticks - 621355968000000000) / 10000000;
        int nextDate = (int)(dateUnix + 24 * 60 * 60);
        int diffDate = (int)(nextDate - dateUnix);
        StartCoroutine(Timer(diffDate));
    }

    private IEnumerator Timer(int diffDate)
    {
        // show timer field
        timer.SetActive(true);

        int counter = diffDate;
        while(counter > 0)
        {
            counter -= 1;
            yield return new WaitForSeconds(1);

            int hour = Mathf.FloorToInt(counter / 3600);
            int min = Mathf.FloorToInt((counter - hour * 3600) / 60);
            int sec = Mathf.FloorToInt(counter - hour * 3600 - min * 60);
            string timerString = $"{hour}:{min}:{sec}";
            timer.GetComponent<Text>().text = timerString;
        }

        for (int storeIndex = 0; storeIndex < 7; storeIndex++)
        {
            RewardStore store = stores[storeIndex];

            if (store.state == RewardStore.RewardState.closed)
            {
                store.Open();
                break;
            }
        }
    }

    void OnApplicationPause(bool pauseStatus)
    {
        if (pauseStatus)
        {
            // action on going background
        }
        else
        {
            // action on coming from background
            Init();
        }
    }

    void OnApplicationFocus(bool hasFocus)
    {
        if (hasFocus)
        {
            Init();
        }
    }
}
