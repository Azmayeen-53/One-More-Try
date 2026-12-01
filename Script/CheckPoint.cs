using UnityEngine;

public class CheckPoint : MonoBehaviour
{
   private bool activated =false;
   private SpriteRenderer spriteRenderer;

    private void Awake()
    {
        spriteRenderer=GetComponent<SpriteRenderer>();
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(activated) return;

        PlayerDeath player =collision.GetComponent<PlayerDeath>();

        if(player != null)
        {
            player.SetCheckpoint(transform.position);

            activated=true;
            spriteRenderer.color=Color.red;
        }
    }
}
