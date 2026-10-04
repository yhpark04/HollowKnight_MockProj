using UnityEngine;

public class DeathManager : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private PlayerHealth _playerHealth;
    [SerializeField] private PlayerMoney _playerMoney;
    [SerializeField] private PlayerSoul _playerSoul;

    [Header("GhostEnemy")]
    //[SerializeField] private LostSoul _ghostPrefab;


    private LostResources _lostResources;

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
        Vector3 deathPosition = _playerHealth.transform.position;

        int coin = _playerMoney.CurrentCoins;
        int soul = _playerSoul.CurrentSoul;

        _lostResources = new LostResources(coin, soul, deathPosition);

        _playerMoney.SetCoin(0);
        _playerSoul.SetSoul(0);

        //SpawnGhost(deathPosition);

        RespawnPlayer();
        
    }

    //private void SpawnGhost(Vector3 position)
    //{
    //    LostSoul ghost = Instantiate(_ghostPrefab, position, Quaternion.identity);
    //    ghost.Intialize();
    //}

    private void RespawnPlayer()
    {
        _playerHealth.transform.position = CheckpointManager.Instance.RespawnPosition;
        
        _playerHealth.SetToMaxHealth();

        // player should return to respawn point that is in a different scene.
        // player movement set to 0
        // enemy states should be reset.
        // player camera reset
        
    }

}
