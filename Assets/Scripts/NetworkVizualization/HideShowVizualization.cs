using UnityEngine;

public class HideShowVizualization : MonoBehaviour
{
    [SerializeField] GameObject Panel;

    public void OnClick()
    {
        Panel.SetActive(!Panel.activeSelf);
    }
}
