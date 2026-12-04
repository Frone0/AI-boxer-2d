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

    // PlayerPrefs keys: the last settings are remembered between launches,
    // so the Load button finds the save for the shape you were actually using.
    const string LayersKey = "Network_Layers";
    const string NeuronsKey = "Network_NeuronsPerLayer";

    void Start()
    {
        int layers  = PlayerPrefs.GetInt(LayersKey, DefData.Length);
        int neurons = PlayerPrefs.GetInt(NeuronsKey, DefData[0]);
        ApplySettings(layers, neurons);
    }

    // Reset button: back to the default network shape.
    public void ResetData()
    {
        ApplySettings(DefData.Length, DefData[0]);
    }

    void ApplySettings(int layers, int neurons)
    {
        // Set the neuron count first: changing the layers slider rebuilds the array with it.
        NeuronsPerLayer = neurons;
        HiddenLayersSlider.value = layers;
        NeuronsPerLayerSlider.value = neurons;

        // Call directly too, in case a slider already had this value and fired no event.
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

        SaveSettings();
    }

    // Deletes only the save for the current network shape.
    public void ClearSaving()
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

        SaveSettings();
    }

    void SaveSettings()
    {
        PlayerPrefs.SetInt(LayersKey, (int)HiddenLayersSlider.value);
        PlayerPrefs.SetInt(NeuronsKey, NeuronsPerLayer);
        PlayerPrefs.Save();
    }
}
