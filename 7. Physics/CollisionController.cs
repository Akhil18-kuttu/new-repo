using UnityEngine;

public class CollisionController : MonoBehaviour
{
    private void OnCollisionEnter(Collision collision)
    {
        Debug.Log(collision);
        if (collision.gameObject.CompareTag("Wall"))
        {
            Debug.Log("Ball hit the wall!");
        }
    }
}
