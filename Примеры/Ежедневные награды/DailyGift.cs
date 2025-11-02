using UnityEngine;

public class DailyGift : MonoBehaviour
{
    [SerializeField] private RewardStore store;
    [SerializeField] private GameObject indicator;

    public void WorkOnIndicator()
    {
        if (store.state == RewardStore.RewardState.claimed)
        {
            indicator.SetActive(true);
        }
        else if (store.state == RewardStore.RewardState.opened || store.state == RewardStore.RewardState.closed)
        {
            indicator.SetActive(false);
        }
    }
}
