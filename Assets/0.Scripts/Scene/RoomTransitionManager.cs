using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class RoomTransitionManager : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private ScreenFader screenFader;
    [SerializeField] private CameraManager camManager;
    [SerializeField] private Transform playerTransform;
    [SerializeField] private PlayerMovement playerMovement;

    [Header("Initial Room")]
    [SerializeField] private string initialRoom;

    private bool _isTransitioning;
    private string currentRoom = "";

    public string CurrentRoom => currentRoom;

    public event Action<string> OnRoomEntered;

    void Start()
    {
        for(int i = 0; i < SceneManager.sceneCount; i++)
        {
            Scene scene = SceneManager.GetSceneAt(i);
            if(scene.isLoaded && scene.name != "Bootstrap")
            {
                currentRoom = scene.name;
                if (currentRoom == initialRoom)
                {
                    EnterRoom(initialRoom, "INIT");
                }

                break;

            }
        }

        if(!string.IsNullOrEmpty(currentRoom))
        {
            SceneManager.SetActiveScene(SceneManager.GetSceneByName(currentRoom));

            SetupRoom("");
            SetupCameraConfiner();
            OnRoomEntered?.Invoke(currentRoom);
        }
        else if(!string.IsNullOrEmpty(initialRoom))
        {
            EnterRoom(initialRoom, "INIT");
        }
    }

    public void EnterRoom(string sceneName, string spawnID)
    {
        if (_isTransitioning) return;
        //_isTransitioning = true;

        StartTransition(sceneName, spawnID, null);
    }

    public void RespawnTo(string sceneName, Vector3 position)
    {
        if (_isTransitioning)
            return;

        playerMovement.LockMovement();
            

        StartTransition(sceneName, "", position);
    }

    private void StartTransition(string sceneName, string spawnID, Vector3? exactPosition)
    {
        _isTransitioning = true;
        StartCoroutine(Transition(sceneName, spawnID, exactPosition));
    }

    private IEnumerator Transition(string sceneName, string spawnID, Vector3? exactPosition)
    {
        yield return screenFader.Fade(0f, 1f, 0.5f);

        if(!string.IsNullOrEmpty(currentRoom) && currentRoom != sceneName)
        {
            yield return SceneManager.UnloadSceneAsync(currentRoom);
        }

        Scene newScene = SceneManager.GetSceneByName(sceneName);

        if(!newScene.isLoaded)
        {
            yield return SceneManager.LoadSceneAsync(sceneName, LoadSceneMode.Additive);
            newScene = SceneManager.GetSceneByName(sceneName);
        }

       

        // 씬 로딩이 끝날때까지 기다리기
        yield return null;

        SceneManager.SetActiveScene(newScene);
        currentRoom = sceneName;

        if(exactPosition.HasValue)
            playerTransform.position = exactPosition.Value;
        else
            SetupRoom(spawnID);

        SetupCameraConfiner();

        OnRoomEntered?.Invoke(currentRoom);

        yield return new WaitForFixedUpdate();

        yield return screenFader.Fade(1f, 0f, 1f);

        playerMovement.UnlockMovement();

        _isTransitioning = false;
    }

    // 문으로 이동을 할때 스폰할 곳을 찾는다
    private void SetupRoom(string spawnID)
    {
        SpawnPoint[] spawns = FindObjectsByType<SpawnPoint>(FindObjectsSortMode.None);
        SpawnPoint spawnToUse = null;

        
        foreach(SpawnPoint spawn in spawns)
        {
            if(spawn.gameObject.scene.name != currentRoom)
            {
                continue;
            }
            if (string.IsNullOrEmpty(spawnID))
            {
                if (spawnToUse == null)
                    spawnToUse = spawn;
            }
            else if(spawn.spawnID == spawnID)
            {
                spawnToUse = spawn;
                break;
            }
        }

        if(spawnToUse == null)
        {
            Debug.LogError($"No spawnpoint found in {currentRoom}");
            return;
        }

        playerTransform.position = spawnToUse.transform.position;
    }

    private void SetupCameraConfiner()
    {
        CameraConfinerProvider provider = FindFirstObjectByType<CameraConfinerProvider>();
        if (provider == null)
        {
            Debug.LogError($"No CameraConfinerProvider found in {currentRoom}");
            return;
        }
        camManager.SetConfiner(provider.confiner);
    }

}
