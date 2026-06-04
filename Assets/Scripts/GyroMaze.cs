using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class GyroMaze : MonoBehaviour
{
    [SerializeField] private float maxRollAngle = 45.0f;
    [SerializeField] private float maxPitchAngle = 45.0f;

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

        float targetRoll = horizontalTilt * maxRollAngle;
        float targetPitch = verticalTilt * maxPitchAngle;

        Vector3 currentRotation = transform.localEulerAngles;

        float newX = Mathf.Lerp(currentRotation.x, -targetRoll, Time.deltaTime);
        float newZ = Mathf.Lerp(currentRotation.z, -targetPitch, Time.deltaTime);

        if (invertX)
            newX *= -1;

        if (invertZ)
            newZ *= -1;

        transform.localEulerAngles = new Vector3(newX, currentRotation.y, newZ);

    }
}