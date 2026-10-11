using TMPro;
using UnityEngine;

public class CoinDisplay : MonoBehaviour
{
    private int _currentCoin;

    [SerializeField] private TMP_Text _text;

    private void OnEnable()
    {
        EventBus.Subscribe<CoinUpdateEvent>(OnPlayerCoinUpdate);
    }

    private void OnDisable()
    {
        EventBus.UnSubscribe<CoinUpdateEvent>(OnPlayerCoinUpdate);
    }

    private void OnPlayerCoinUpdate(CoinUpdateEvent e)
    {
        _currentCoin = e.CurrentCoin;

        _text.text = $"{_currentCoin}";
    }
}
