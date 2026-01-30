using UnityEngine;

public class HoleTrigger : MonoBehaviour
{
    public GolfManager manager;
    private bool hasTriggered = false; // Prevent double-triggering

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && !hasTriggered)
        {
            hasTriggered = true; // Lock it so it only happens once
            Debug.Log("Ball Falling In Hole!");

            if (manager != null)
            {
                // Trigger the physics trick
                manager.DropBallInHole(other);
            }
        }
    }
}