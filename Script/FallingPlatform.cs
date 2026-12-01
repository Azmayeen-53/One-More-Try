using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

public class FallingPlatform : MonoBehaviour
{

    [Header("Settings")]
    [SerializeField] private float fallDelay = 0.5f;
    [SerializeField] private float resetDelay = 2.5f;

    private Rigidbody2D rb;
    private Vector2 startPosition;
    private bool activated = false;
    private bool isFalling = false;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        startPosition = rb.position;
    }
    public void Activated()
    {
        if(activated) return;
        StartCoroutine(FallAndReset());
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (!isFalling) return;

        PlayerDeath player = collision.gameObject.GetComponent<PlayerDeath>();

        if (player != null)
        {
            player.respwwn();
        }
    }

  private IEnumerator FallAndReset()
    {
        activated = true;

        yield return new WaitForSeconds(fallDelay);

        isFalling = true;
        rb.bodyType = RigidbodyType2D.Dynamic;

        yield return new WaitForSeconds(resetDelay);

        rb.linearVelocity = Vector2.zero;
        rb.angularVelocity = 0f;

        rb.bodyType = RigidbodyType2D.Kinematic;
        rb.position = startPosition;

        isFalling = false;
        activated = false;
    }

}
