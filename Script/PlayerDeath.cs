using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerDeath : MonoBehaviour
{
  [Header("Death Setting")]
  [SerializeField] private float deathHeight =-5f;
 
    private Rigidbody2D rb;
    private Vector3 checkPointPosition;

    private void Awake()
    {
        rb=GetComponent<Rigidbody2D>();
        checkPointPosition=transform.position;

    }
    private void Update()
    {
        if(transform.position.y<deathHeight)
        {
            respwwn();
        }
    }

    public void SetCheckpoint(Vector3 newPosition)
    {
        checkPointPosition= newPosition;
    }
    public void respwwn()
    {
        rb.linearVelocity=Vector2.zero;
       transform.position=checkPointPosition;
    }


}
