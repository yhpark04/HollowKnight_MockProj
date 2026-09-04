using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class RoomTransitionManager : MonoBehaviour
{
    [SerializeField] private ScreenFader screenFader;
    [SerializeField] private CameraManager camManager;

    private bool _isTransitioning;
    private string currentRoom = "";
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        EnterRoom("", "");
    }

   public void EnterRoom(string sceneName, string spawnID)
    {
        if (_isTransitioning) return;
        _isTransitioning = true;

        StartCoroutine(Transition(sceneName, spawnID));
    }

    private IEnumerator Transition(string sceneName, string spawnID)
    {
        yield return screenFader.Fade(0f, 1f, 0.5f);

        if(!string.IsNullOrEmpty(currentRoom))
        {
            yield return SceneManager.UnloadSceneAsync(currentRoom);
            yield return SceneManager.LoadSceneAsync(sceneName, LoadSceneMode.Additive);
        }

        Scene newScene = SceneManager.GetSceneByName(sceneName);
        if (newScene.IsValid())
            SceneManager.SetActiveScene(newScene);

        currentRoom = SceneManager.GetActiveScene().name;
        SetupRoom(spawnID);
        SetupCameraConfiner();

        yield return new WaitForSeconds(.25f);
        yield return screenFader.Fade(1f, 0f, 1f);

        _isTransitioning = false;

    }

    private void SetupRoom(string spawnID)
    {
        SpawnPoint[] spawns = FindObjectsByType<SpawnPoint>(FindObjectsSortMode.None);
        SpawnPoint spawnToUse = spawns[0];

        if(!string.IsNullOrEmpty(spawnID))
        {
            foreach(SpawnPoint spawn in spawns)
            {
                if(spawn.spawnID == spawnID)
                {
                    spawnToUse = spawn;
                    transform.position = spawnToUse.transform.position;
                    break;
                }
            }
        }
    }

    private void SetupCameraConfiner()
    {
        CameraConfinerProvider provider = FindFirstObjectByType<CameraConfinerProvider>();
        camManager.SetConfiner(provider.confiner);
    }

}
