using System;
using TMPro;
using UnityEngine;

public class UIManager : MonoBehaviour
{
    [SerializeField] TMP_Text _GenCounterTxT;
    [SerializeField] TMP_Text _TimeSpeedTxT;
    [SerializeField] TMP_Text _BestResultTxT;
    [SerializeField] GameObject Menu;

    public static UIManager Instance;

    void Awake()
    {
        Instance = this;
    }

    public void SetGenNumber(int Number)
    {
        _GenCounterTxT.text = "Generation:" + Number.ToString();
    }

    public void SetTimeSpeed(float Number)
    {
        float Rounded = Mathf.Round(Number * 10) / 10f;
        _TimeSpeedTxT.text = "Time Speed:" + Rounded.ToString() + "x";
    }

    public void SetBestResult(float result)
    {
        _BestResultTxT.text = "Best result: " + ((int)result).ToString();
    }

    public void OpenMenu()
    {
        Menu.SetActive(true);
    }
}
