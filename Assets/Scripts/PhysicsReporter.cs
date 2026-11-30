using UnityEngine;

public class PhysicsReporter : MonoBehaviour
{
    private void OnCollisionEnter(Collision collision)
    {
        Debug.Log($"[Collision Detected] {gameObject.name} collided with {collision.gameObject.name}");
    }

    private void OnTriggerEnter(Collider other)
    {
        Debug.Log($"[Trigger Activated] {other.gameObject.name} entered trigger zone {gameObject.name}");
    }
}