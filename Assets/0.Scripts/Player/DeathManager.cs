using Unity.VectorGraphics;
using UnityEngine;
using UnityEngine.SceneManagement;

public class DeathManager : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private PlayerHealth _playerHealth;
    [SerializeField] private PlayerMoney _playerMoney;
    [SerializeField] private PlayerSoul _playerSoul;
    [SerializeField] private RoomTransitionManager _roomTransitionManager;

    [Header("GhostEnemy")]
    [SerializeField] private GhostAI _ghostPrefab;
    private GhostAI activeGhost;

    private LostResources _lostResources = new LostResources();

    private void OnEnable()
    {
        _roomTransitionManager.OnRoomEntered += HandleRoomEntered;
    }

    private void OnDisable()
    {
        _roomTransitionManager.OnRoomEntered -= HandleRoomEntered;
    }

    private void Awake()
    {
        _playerHealth.OnDeath += HandlePlayerDeath;
    }

    private void OnDestroy()
    {
        _playerHealth.OnDeath -= HandlePlayerDeath;
    }

    private void HandlePlayerDeath()
    {
        SaveLastResources();


        // playerstate -> death state
        // death animation
        // respawn
        RespawnPlayer();
        
    }

    private void RespawnPlayer()
    {
        _roomTransitionManager.RespawnTo(CheckpointManager.Instance.RespawnScene, CheckpointManager.Instance.RespawnPosition);
        //_playerHealth.transform.position = CheckpointManager.Instance.RespawnPosition;
        
        _playerHealth.SetToMaxHealth();
        
    }

    private void SaveLastResources()
    {
        _lostResources.Coin = _playerMoney.CurrentCoins;
        _lostResources.Soul = _playerSoul.CurrentSoul;

        _lostResources.DeathPosition = _playerHealth.transform.position;
        _lostResources.DeathScene = _roomTransitionManager.CurrentRoom;

        Debug.Log(_lostResources.DeathScene);

        _playerMoney.SetCoin(0);
        _playerSoul.SetSoul(0);

    }

    private void HandleRoomEntered(string sceneName)
    {
        if (!_lostResources.HasLostResources)
            return;
        if (_lostResources.DeathScene != sceneName)
            return;

        if (activeGhost != null)
            return;

        SpawnGhost();
    }

    private void SpawnGhost()
    {
        activeGhost = Instantiate(_ghostPrefab, _lostResources.DeathPosition, Quaternion.identity);

        activeGhost.Initialize(_lostResources.Coin, _lostResources.Soul, _playerHealth.MaxHealth, this);
    }

    public void RecoverLostResources()
    {
        if (!_lostResources.HasLostResources)
            return;

        _playerMoney.SetCoin(_playerMoney.CurrentCoins + _lostResources.Coin);
        _playerSoul.SetSoul(_playerSoul.CurrentSoul + _lostResources.Soul);

        _lostResources.Coin = 0;
        _lostResources.Soul = 0;
        _lostResources.DeathPosition = Vector3.zero;
        _lostResources.DeathScene = string.Empty;

        activeGhost = null;
    }


}
