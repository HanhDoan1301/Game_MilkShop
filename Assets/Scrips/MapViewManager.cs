using Unity.Cinemachine;
using UnityEngine;

public class MapViewManager : MonoBehaviour
{
    public CinemachineCamera playerCamera;
    public CinemachineCamera mapCamera;

    private bool mapMode = false;

    public void ToggleMap()
    {
        mapMode = !mapMode;

        if (mapMode)
        {
            mapCamera.Priority = 20;
            playerCamera.Priority = 10;
        }
        else
        {
            playerCamera.Priority = 20;
            mapCamera.Priority = 10;
        }
    }
}