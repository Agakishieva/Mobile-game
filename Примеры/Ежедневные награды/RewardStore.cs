using System;
using UnityEngine;
using UnityEngine.Events;

public class RewardStore : MonoBehaviour
{
    [SerializeField] private int _index;

    [SerializeField] private RewardType _rewardType;

    [HideInInspector] public UnityEvent<int> stateChange; // for daily reward storage
    public event Action uiUpdate; // for update linked component

    public RewardState state { get; private set; }
    public int index => _index;
    public RewardType rewardType => _rewardType;

    public enum RewardType
    {
        sevenDays = 0,
        furryPass = 1
    }

    public enum RewardState
    {
        closed = 0,
        opened = 1,
        claimed = 2
    }

    private void Awake()
    {
        UpdateState();
    }

    public void UpdateState()
    {
        if (rewardType == RewardType.furryPass)
        {
            state = FurryPassService.GetRewardState(_index);
        }
        else if (rewardType == RewardType.sevenDays)
        {
            state = DailyRewardService.GetRewardState(_index);
        }

        uiUpdate?.Invoke();
    }

    public void Open()
    {
        if (state == RewardState.closed)
        {
            state = RewardState.opened;

            uiUpdate?.Invoke();
            stateChange.Invoke(index);
        }
        SaveState();
    }

    public void Claim()
    {
        if (state == RewardState.opened)
        {
            state = RewardState.claimed;

            uiUpdate.Invoke();
            stateChange.Invoke(index);
        }

        SaveState();
    }

    private void SaveState()
    {
        if (rewardType == RewardType.sevenDays)
        {
            DailyRewardService.SaveState(_index, state);
        } else if (rewardType == RewardType.furryPass)
        {
            FurryPassService.SaveState(_index, state);
        }
    }
}
