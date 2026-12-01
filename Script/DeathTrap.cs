using UnityEngine;

public class DeathTrap : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        PlayerDeath player=collision.GetComponent<PlayerDeath>();
        if (player != null)
        {
            player.respwwn();
        }
    }
}
