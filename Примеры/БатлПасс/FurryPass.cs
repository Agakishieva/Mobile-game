using UnityEngine;
using UnityEngine.UI;


public class FurryPass : MonoBehaviour
{
    [SerializeField] private Text countLevel;
    [SerializeField] private Slider slider;

    private void OnEnable()
    {
        SetCount();
        ChangeSliderValue();
    }

    private void SetCount()
    {
        countLevel.text = $"{FurryPassService.fpLevel}";
    }

    private void ChangeSliderValue()
    {
        if (slider != null)
        {
            slider.value = FurryPassService.fpScore / FurryPassService.fpLevelScore;
        }
    }
}
