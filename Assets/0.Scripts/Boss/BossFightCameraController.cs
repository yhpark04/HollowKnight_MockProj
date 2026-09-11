using Unity.Cinemachine;
using UnityEngine;

public class BossFightCameraController : MonoBehaviour
{
    [SerializeField] private CinemachineCamera _bossFightCam;

    private CameraManager _cameraManager;

    private void Start()
    {
        _cameraManager = FindFirstObjectByType<CameraManager>();

        _bossFightCam.Priority = 0;
    }

    private void OnEnable()
    {
        FightEvents.OnFightStarted += ActivateBossCamera;
        FightEvents.OnFightEnded += DeactivateBossCamera;
    }

    private void OnDisable()
    {
        FightEvents.OnFightStarted -= ActivateBossCamera;
        FightEvents.OnFightEnded -= DeactivateBossCamera;
    }

    private void ActivateBossCamera()
    {
        if (_cameraManager == null)
            return;

        _cameraManager.ActivateOverrideCamera(_bossFightCam);
    }

    private void DeactivateBossCamera()
    {
        if (_cameraManager == null)
            return;

        _cameraManager.DeactivateOverrideCamera(_bossFightCam);
    }
}
