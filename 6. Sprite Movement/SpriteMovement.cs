using UnityEngine;

public class SpriteMovement : MonoBehaviour
{
    [Header("Movement Settings")]
    public float moveSpeed = 5f;

    [Header("Boundary Limits")]
    public float minX = -8f;
    public float maxX = 8f;
    public float minY = -4f;
    public float maxY = 4f;

    void Update()
    {
        // Get player input
        float horizontal = Input.GetAxis("Horizontal");
        float vertical = Input.GetAxis("Vertical");

        // Calculate movement
        Vector3 movement = new Vector3(horizontal, vertical, 0f);

        // Move sprite
        transform.Translate(movement * moveSpeed * Time.deltaTime);

        // Clamp position within boundaries
        float clampedX = Mathf.Clamp(transform.position.x, minX, maxX);
        float clampedY = Mathf.Clamp(transform.position.y, minY, maxY);

        transform.position = new Vector3(
            clampedX,
            clampedY,
            transform.position.z
        );
    }
}

