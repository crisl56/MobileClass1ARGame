using Unity.Cinemachine;
using UnityEngine;

public class CameraManager : MonoBehaviour
{
    public static CameraManager Instance { get; private set; }

    [SerializeField] private CinemachineCamera[] Cameras;
    private int currentIndex = 0;

    private void Awake()
    {
        if (Instance != null)
        {
            Debug.LogWarning($"More than one cameraManager instance exist in the scene! Destroying: {this.gameObject.name}");
            Destroy(this.gameObject);
            return;
        }

        Instance = this;
    }

    public void NextCamera()
    {
        ResetCameras();

        if (currentIndex + 1 > Cameras.Length - 1)
        {
            currentIndex = 0;
        }
        else
        {
            currentIndex++;
        }

        Cameras[currentIndex].Priority = 10;
    }

    public void PreviousCamera()
    {
        ResetCameras();

        if (currentIndex - 1 < 0)
        {
            currentIndex = Cameras.Length - 1;
        }
        else
        {
            currentIndex--;
        }

        Cameras[currentIndex].Priority = 10;
    }

    private void ResetCameras()
    {
        foreach (CinemachineCamera cam in Cameras)
        {
            cam.Priority = -10;
        }
    }
}