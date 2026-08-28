using UnityEngine;
using UnityEngine.UI;

public class SoulDisplay : MonoBehaviour
{
    private int _currentSoul;
    private int _maxSoul;

    [SerializeField] private Slider _slider;

    private void OnEnable()
    {
        EventBus.Subscribe<SoulUpdateEvent>(OnPlayerSoulUpdate);
    }
    private void OnDisable()
    {
        EventBus.UnSubscribe<SoulUpdateEvent>(OnPlayerSoulUpdate);
    }
    private void OnPlayerSoulUpdate(SoulUpdateEvent e)
    {
        _currentSoul = e.CurrentSoul;
        _maxSoul = e.MaxSoul;

        _slider.value = (float) _currentSoul / _maxSoul;

    }
}
