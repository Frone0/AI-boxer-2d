using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SliderValueShow : MonoBehaviour
{
    [SerializeField] TMP_Text txt;
    [SerializeField] Slider slider;

    void Start()
    {
        ValueChange();
    }


    public void ValueChange()
    {
        txt.text = slider.value.ToString() + "/" + slider.maxValue.ToString();
    }

}
