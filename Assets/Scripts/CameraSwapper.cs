using TMPro;
using UnityEngine;
using UnityEngine.InputSystem.EnhancedTouch;
using Touch = UnityEngine.InputSystem.EnhancedTouch.Touch;
using TouchPhase = UnityEngine.InputSystem.TouchPhase;

public class CameraSwapper : MonoBehaviour
{
    [SerializeField] private Camera _mainCamera;
    [SerializeField] private float _minDistanceForSwap = 10.0f;

    private bool isDragging = false;

    private Vector2 startingTouch;
    private Vector2 endingTouch;

    private void OnEnable()
    {
        EnhancedTouchSupport.Enable();
    }

    private void OnDisable()
    {
        EnhancedTouchSupport.Disable();
    }

    private void Update()
    {
        HandleTouch();
    }

    private void HandleTouch()
    {
        if (Touch.activeTouches.Count == 0)
        {
            return;
        }

        var touch = Touch.activeTouches[0];
        if (touch.phase == TouchPhase.Began)
        {
            Debug.Log("Started!");
            isDragging = true;
            startingTouch = touch.screenPosition;
        }
        else if (touch.phase == TouchPhase.Ended || touch.phase == TouchPhase.Canceled)
        {
            isDragging = false;
            endingTouch = touch.screenPosition;
            CheckForSwap();
        }
    }

    private void CheckForSwap()
    {
        float distanceBetweenTouches = Vector2.Distance(startingTouch, endingTouch);

        if (distanceBetweenTouches < _minDistanceForSwap) return;

        if (startingTouch.x >= endingTouch.x)
            CameraManager.Instance.PreviousCamera();
        else
            CameraManager.Instance.NextCamera();


        startingTouch = Vector2.zero;
        endingTouch = Vector2.zero;
    }
}