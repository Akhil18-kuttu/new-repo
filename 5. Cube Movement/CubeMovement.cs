using UnityEngine;

public class CubeMovement : MonoBehaviour
{
    [Header("Movement Settings")]
    public float moveSpeed = 5f;

    void Update()
    {
        // Get keyboard input
        float horizontal = Input.GetAxis("Horizontal");
        float vertical = Input.GetAxis("Vertical");

        // Create movement direction
        Vector3 movement = new Vector3(horizontal, 0f, vertical);

        // Move the player
        transform.Translate(movement * moveSpeed * Time.deltaTime);
    }
}