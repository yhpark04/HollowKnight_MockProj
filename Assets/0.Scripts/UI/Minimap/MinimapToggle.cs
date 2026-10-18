using UnityEngine;

public class MinimapToggle : MonoBehaviour
{
    [SerializeField] private GameObject minimap;

    public void Show()
    {
        minimap.SetActive(true);
    }

    public void Hide()
    {
        minimap.SetActive(false);
    }
}
