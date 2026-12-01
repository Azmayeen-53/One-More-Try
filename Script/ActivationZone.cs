using Unity.VisualScripting;
using UnityEngine;

public class ActivationZone : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        PlayerDeath player = collision.GetComponent<PlayerDeath>();

        if (player != null)
        {
            FallingPlatform platform =
                GetComponentInParent<FallingPlatform>();

            if (platform != null)
            {
                platform.Activated();
            }
        }

    }
}
