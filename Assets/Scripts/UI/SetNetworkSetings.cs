using System;
using UnityEngine;
using UnityEngine.UI;
public class SetNetworkSetings : MonoBehaviour
{
   [SerializeField] Slider HiddenLayersSlider;
   [SerializeField] Slider NeuronsPerLayerSlider;

   [SerializeField] NetworkData networkData;
   [SerializeField] SavingSystem savingSystem;
    int NeuronsPerLayer = 16;

    public int[] DefData;

    void Start()
    {
        ResetData();
    }
    
    public void ResetData()
    {
        HiddenLayersSlider.value = DefData.Length;
        NeuronsPerLayerSlider.value = DefData[0];
        NeuronsPerLayer = DefData[0];

        LayersCountChange(HiddenLayersSlider);
        ChangeNeuronsPerLayerCount(NeuronsPerLayerSlider);
    }
    

    public void LayersCountChange(Slider slider)
    {
      networkData.NeironsPerLayer = new int[(int)slider.value];

        for(int i = 0; i < networkData.NeironsPerLayer.Length; i++)
        {
            networkData.NeironsPerLayer[i] = NeuronsPerLayer;
        }
    }

    void ClearSaving()
    {
        savingSystem.DeleteData();
    }


    public void ChangeNeuronsPerLayerCount(Slider slider)
    {
        NeuronsPerLayer = (int)slider.value;

        for(int i = 0; i < networkData.NeironsPerLayer.Length; i++)
        {
            networkData.NeironsPerLayer[i] = NeuronsPerLayer;
        }
    }
}
