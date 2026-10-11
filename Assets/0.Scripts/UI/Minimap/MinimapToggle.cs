using UnityEngine;
using UnityEngine.InputSystem;

public class MinimapToggle : MonoBehaviour
{
    [SerializeField] private GameObject minimap;

    public void Show()
    {
        minimap.SetActive(true);
    }

    private void Hide()
    {
        minimap.SetActive(false);
    }
}
