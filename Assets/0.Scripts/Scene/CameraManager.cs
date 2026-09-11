using Unity.Cinemachine;
using UnityEngine;

public class CameraManager : MonoBehaviour
{
    [SerializeField] private CinemachineCamera vCam;

    private const int DefaultPriority = 10;
    private const int ActivatePriority = 20;

    private CinemachineConfiner2D confiner;

    private void Awake()
    {
        confiner = vCam.GetComponent<CinemachineConfiner2D>();
        vCam.Priority = ActivatePriority;
    }
    public void SetConfiner(Collider2D con)
    {
        confiner.BoundingShape2D = con;
    }

    public void ActivateOverrideCamera(CinemachineCamera overrideCam)
    {
        vCam.Priority = DefaultPriority;
        overrideCam.Priority = ActivatePriority;
    }

    public void DeactivateOverrideCamera(CinemachineCamera overrideCam)
    {
        overrideCam.Priority = DefaultPriority;
        vCam.Priority = ActivatePriority;
    }
}
