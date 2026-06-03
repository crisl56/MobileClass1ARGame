using System;
using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using TMPro;

public class GPSFind : MonoBehaviour
{
    [SerializeField] private RectTransform safeAreaContainer;

    [SerializeField] private float targetLatitude = 49.27915771603551f;
    [SerializeField] private float targetLongitude = -123.10745629609315f;

    [SerializeField] private TextMeshProUGUI distanceText;
    [SerializeField] private TextMeshProUGUI accuracyText;
    [SerializeField] private Image temperatureIndicator;
    [SerializeField] private RectTransform directionArrow;

    [SerializeField] private float foundRadius = 5.0f;
    [SerializeField] private float hotRadius = 20.0f;
    [SerializeField] private float warmRadius = 50.0f;
    [SerializeField] private float lukewarmRadius = 200.0f;
    [SerializeField] private float coldRadius = 500.0f;

    private bool found;
    private Rect lastSafeArea;

    private readonly Color colorCold = new Color(0f, 0f, 1f);
    private readonly Color colorLukewarm = new Color(0.5f, 1f, 0f);
    private readonly Color colorHot = new Color(1f, 0f, 0f);

    private IEnumerator Start()
    {
        if (!Input.location.isEnabledByUser)
        {
            Debug.LogWarning("Location is not enabled by user!");
            yield break;
        }

        Input.location.Start(5f, 1f);

        int timeout = 20;
        while (Input.location.status == LocationServiceStatus.Initializing && timeout > 0)
        {
            yield return new WaitForSeconds(1);
            timeout--;
        }

        if (Input.location.status != LocationServiceStatus.Running)
        {
            Debug.LogWarning("Location Service Status is not running!");
            yield break;
        }

        StartCoroutine(TrackLocation());
        yield return null;
    }

    private IEnumerator TrackLocation()
    {
        while (!found)
        {
            var data = Input.location.lastData;
            float distance = DistanceMeters(data.latitude, data.longitude,
                                            targetLatitude, targetLatitude);

            UpdateDistanceDisplay(distance, data.horizontalAccuracy);
            UpdateColorIndicator(distance);
            UpdateDirectionArrow(data.latitude, data.longitude);

            if (distance <= foundRadius)
            {
                found = true;
                Input.location.Stop();
            }

            yield return new WaitForSeconds(1f);
        }
    }

    private void UpdateDistanceDisplay(float distance, float dataHorizontalAccuracy)
    {
        distanceText.text = distance >= 1000f ? $"{distance / 1000:F1} km away" : $"{distance:F0} m away";
        accuracyText.text = $"GPS accuracy: ±{dataHorizontalAccuracy:F0} m";
    }
    private void UpdateColorIndicator(float distance)
    {
        Color targetColor;

        if (distance > coldRadius) targetColor = colorCold;
        else if (distance > lukewarmRadius) targetColor = colorLukewarm;
        else targetColor = colorHot;

        temperatureIndicator.color = Color.Lerp(temperatureIndicator.color, targetColor, 0.1f);
    }

    private void UpdateDirectionArrow(float dataLatitude, float dataLongitude)
    {
        if (directionArrow == null) return;
        float bearing = Bearing(dataLatitude, dataLatitude, 
                                targetLatitude, targetLongitude);

        directionArrow.localEulerAngles = new Vector3(0, 0, -bearing);
    }

    private float DistanceMeters(float lat1, float lon1, float lat2, float lon2)
    {
        const float R = 6371000f;
        float dLat = (lat2 - lat1) * Mathf.Deg2Rad;
        float dLon = (lon2 - lon1) * Mathf.Deg2Rad;
        float a = Mathf.Sin(dLat / 2f) * Mathf.Sin(dLat / 2f) +
                  Mathf.Cos(lat1 * Mathf.Deg2Rad) * Mathf.Cos(lat2 * Mathf.Deg2Rad) *
                  Mathf.Sin(dLon / 2f) * Mathf.Sin(dLon / 2f);

        return R * 2f * Mathf.Atan2(Mathf.Sqrt(a), Mathf.Sqrt(1f - a));
    }

    private float Bearing(float lat1, float lon1, float lat2, float lon2)
    {
        float dLon = (lon2 - lon1) * Mathf.Deg2Rad;
        float y = Mathf.Sin(dLon) * Mathf.Cos(lat2 * Mathf.Deg2Rad);
        float x = Mathf.Cos(lat1 * Mathf.Deg2Rad) * Mathf.Sin(lat2 * Mathf.Deg2Rad) -
                  Mathf.Sin(lat1 * Mathf.Deg2Rad) * Mathf.Cos(lat2 * Mathf.Deg2Rad) * Mathf.Cos(dLon);

        return ((Mathf.Atan2(y, x) * Mathf.Rad2Deg) + 360f) % 360f;
    }

    private void OnDestroy()
    {
        if (Input.location.status == LocationServiceStatus.Running)
        {
            Input.location.Stop();
        }
    }
}
