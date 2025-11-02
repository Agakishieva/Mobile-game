using UnityEngine;
using UnityEngine.UI;

public class UIRewardButton : MonoBehaviour
{
    [SerializeField] private RewardStore store;
    [SerializeField] private Text dayText;
    [SerializeField] private GameObject lockImage;
    [SerializeField] private GameObject claimedImage;
    [SerializeField] private GameObject claimButton;
    [SerializeField] private GameObject buttonText;
    [SerializeField] private GameObject redLines;
    [SerializeField] private GameObject blueClaimLines;
    [SerializeField] private GameObject blueOpenLines;
    [SerializeField] private GameObject unlockReward;
    [SerializeField] private GameObject lockReward;

    private void Awake()
    {
        store.uiUpdate += StateUpdate;

        StateUpdate();
    }

    private void OnDestroy()
    {
        store.uiUpdate -= StateUpdate;
    }

    private void OnEnable()
    {
        dayText.text = $"{store.index + 1}";
    }

    private void StateUpdate()
    {
        if (store.state == RewardStore.RewardState.closed)
        {
            redLines.SetActive(true);
            blueClaimLines.SetActive(false);
            blueOpenLines.SetActive(false);

            unlockReward.SetActive(false);
            lockReward.SetActive(true);

            lockImage.SetActive(true);
            claimedImage.SetActive(false);

            claimButton.SetActive(false);
            buttonText.SetActive(false);
        }
        else if (store.state == RewardStore.RewardState.claimed)
        {
            redLines.SetActive(false);
            blueClaimLines.SetActive(true);
            blueOpenLines.SetActive(false);

            unlockReward.SetActive(true);
            lockReward.SetActive(false);

            lockImage.SetActive(false);
            claimedImage.SetActive(true);

            claimButton.SetActive(false);
            buttonText.SetActive(false);
        }
        else if (store.state == RewardStore.RewardState.opened)
        {
            redLines.SetActive(false);
            blueClaimLines.SetActive(false);
            blueOpenLines.SetActive(true);

            unlockReward.SetActive(true);
            lockReward.SetActive(false);

            lockImage.SetActive(false);
            claimedImage.SetActive(false);

            claimButton.SetActive(true);
            buttonText.SetActive(true);
        }
    }

    public void OnClaimPress()
    {
        store.Claim();
    }
}
