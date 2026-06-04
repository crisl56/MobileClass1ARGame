using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class GyroMaze : MonoBehaviour
{
    [SerializeField] private float AngleIntensity = 1.0f;
    [SerializeField] private float AngleSpeed = 2.0f;
    [SerializeField] private float RollAngleRange = 15.0f;
    [SerializeField] private float PitchAngleRange = 15.0f;

    [SerializeField] private bool invertX;
    [SerializeField] private bool invertZ;

    private void Start()
    {
        if (Accelerometer.current != null) InputSystem.EnableDevice(Accelerometer.current);
    }

    private void Update()
    {
        ApplyTilt();
    }

    private void ApplyTilt()
    {
        if (Accelerometer.current == null) return;

        float horizontalTilt = Accelerometer.current.acceleration.x.ReadValue();
        float verticalTilt = Accelerometer.current.acceleration.y.ReadValue();

        //Debug.Log($"X: {horizontalTilt} Y: {verticalTilt}");

        float targetRoll = Mathf.Clamp(horizontalTilt * AngleIntensity, -RollAngleRange, RollAngleRange);
        float targetPitch = Mathf.Clamp(verticalTilt * AngleIntensity, -PitchAngleRange, PitchAngleRange);

        if (invertX)
            targetRoll *= -1;

        if (invertZ)
            targetPitch *= -1;

        Debug.Log($"X: {targetRoll} Y: {targetPitch}");

        Vector3 currentRotation = transform.localEulerAngles;

        float currentX = NormalizeAngle(currentRotation.x);
        float currentZ = NormalizeAngle(currentRotation.z);

        float newX = Mathf.Lerp(currentX, -targetRoll, Time.deltaTime * AngleSpeed);
        float newZ = Mathf.Lerp(currentZ, -targetPitch, Time.deltaTime * AngleSpeed);

        transform.localEulerAngles = new Vector3(newX, currentRotation.y, newZ);

    }

    float NormalizeAngle(float angle)
    {
        if (angle > 180f) angle -= 360f;
        return angle;
    }
}