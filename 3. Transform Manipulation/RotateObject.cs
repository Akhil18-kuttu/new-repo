using UnityEngine;

public class RotateObject : MonoBehaviour
{
    [Header("Rotation Settings")]
    [Tooltip("Rotation speed in degrees per second.")]
    public float rotationSpeed = 50f;

    // Update is called once per frame
    void Update()
    {
        // Calculate the rotation amount for this frame
        float rotationAmount = rotationSpeed * Time.deltaTime;

        // Rotate only around the Y-axis (Up)
        transform.Rotate(0f, rotationAmount, 0f);
    }
}
