using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class CameraStuff : MonoBehaviour
{
    [SerializeField] private RawImage cameraDisplay;
    [SerializeField] private RawImage thumbnailDisplay;
    [SerializeField] private Button captureButton;
    [SerializeField] private bool useFrontCamera;

    private WebCamTexture _webCamTexture;

    private IEnumerator Start()
    {
        captureButton.onClick.AddListener(CapturePhoto);
        yield return RequestCameraPermission();
    }


    private void CapturePhoto()
    {
        if (_webCamTexture == null || !_webCamTexture.isPlaying) return;

        Texture2D photo = new Texture2D(
            _webCamTexture.width,
            _webCamTexture.height,
            TextureFormat.RGBA32,
            false
        );

        photo.SetPixels(_webCamTexture.GetPixels());
        photo.Apply();  // this sends stuff to the gpu yup 

        thumbnailDisplay.texture = photo;
        thumbnailDisplay.gameObject.SetActive(true);

        SaveToGallery(photo);
    }

    private void SaveToGallery(Texture2D photo)
    {
        string filename = $"capture_{System.DateTime.Now:yyyyMMdd_HHmmss}.png";
        string path = System.IO.Path.Combine(Application.persistentDataPath, filename);
        System.IO.File.WriteAllBytes(path, photo.EncodeToPNG());

        // test this if it actually works next class
#if UNITY_ANDROID
        using var player = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
        using var activity = player.GetStatic<AndroidJavaObject>("currentActivity");

        // intent = telling the phone to do something. 
        // here we are telling the phone to scan the file.
        using var intent = new AndroidJavaObject("android.content.Intent", "android.intent.action.MEDIA_SCANNER_SCAN_FILE");

        using var uri = new AndroidJavaClass("android.net.Uri")
            .CallStatic<AndroidJavaObject>("parse", "file://" + path);

        intent.Call<AndroidJavaObject>("setData", uri);
        activity.Call("sendBroadcast", intent);
#endif
    }

    private IEnumerator RequestCameraPermission()
    {
        yield return Application.RequestUserAuthorization(UserAuthorization.WebCam);

        if (!Application.HasUserAuthorization(UserAuthorization.WebCam))
        {
            Debug.LogWarning("Camera Permission Denied!");
            yield break;
        }

        InitalizeCamera();
    }

    private void InitalizeCamera()
    {
        WebCamDevice[] devices = WebCamTexture.devices;

        if (devices.Length == 0)
        {
            Debug.LogWarning("No Camera found!");
            return;
        }

        string cameraName = null;

        foreach (var device in devices)
        {
            if (device.isFrontFacing == useFrontCamera)
            {
                cameraName = device.name;
                break;
            }
        }

        cameraName ??= devices[0].name;

        _webCamTexture = new WebCamTexture(cameraName, 1920, 1080, 30);

        cameraDisplay.texture = _webCamTexture;
        _webCamTexture.Play(); // this starts the capture

        StartCoroutine(AdjustDisplayAfterFrame());
    }

    private IEnumerator AdjustDisplayAfterFrame()
    {
        yield return null;

        cameraDisplay.rectTransform.localEulerAngles = new Vector3(0, 0, -_webCamTexture.videoRotationAngle);

        if (useFrontCamera)
        {
            cameraDisplay.rectTransform.localScale = new Vector3(-1, 1, 1);
        }
    }

}
