using UnityEngine;

public class ArenaController : MonoBehaviour
{
    [SerializeField] private GameObject floor;
    [SerializeField] private GameObject hazards;
    [SerializeField] private GameObject cageDoor;

    private void OnEnable()
    {
        FightEvents.OnFightStarted += OpenArena;
        FightEvents.OnFightEnded += CloseArena;
    }

    private void OnDisable()
    {
        FightEvents.OnFightStarted -= OpenArena;
        FightEvents.OnFightEnded -= CloseArena;
    }

    private void OpenArena()
    {
        floor.SetActive(false);
        hazards.SetActive(true);
        cageDoor.SetActive(true);
        // open floor
        // enable hazards
        // activate cage doors
    }

    private void CloseArena()
    {

        floor.SetActive(true);
        hazards.SetActive(false);
        cageDoor.SetActive(false);
        // disable hazards
        // restore floor
        // deactivate cage doors
    }
}
