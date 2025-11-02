using System;
using UnityEngine;

public class FurryPassStorage : MonoBehaviour
{
    [SerializeField] private RewardStore[] stores;

    private void OnEnable()
    {
        FurryPassService.openReward += OpenReward;
        CheckAvailableReward();
    }

    private void OnDisable()
    {
        FurryPassService.openReward -= OpenReward;
    }

    private void CheckAvailableReward()
    {
        if(FurryPassService.previousFpLevel < FurryPassService.fpLevel)
        {
            OpenReward(FurryPassService.previousFpLevel);
        }
    }

    private RewardStore GetRewardStoreByIndex(int index)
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

    private void OpenReward(int index)
    {
        RewardStore reward = GetRewardStoreByIndex(index);
        reward.Open();
    }

}
