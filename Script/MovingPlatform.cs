using UnityEngine;

public class MovingPlatform : MonoBehaviour
{
    [Header("Movement Point")]
    [SerializeField] private Transform pointA;
    [SerializeField] private Transform pointB;

    [Header("Movement Setting")]
    [SerializeField] private float moveSpeed =3f;

    private Rigidbody2D rb;
    private Transform targetpoint;

    private void Awake()
    {
        rb =GetComponent<Rigidbody2D>(); 
    }

    private void Start()
    {
        targetpoint =pointB;
    }

    private void FixedUpdate()
    {
        Vector2 newpositon=Vector2.MoveTowards(rb.position,targetpoint.position,moveSpeed*Time.fixedDeltaTime);
        rb.MovePosition(newpositon);
        if (Vector2.Distance(rb.position, targetpoint.position) < 0.05f)
        {
            targetpoint=targetpoint== pointA? pointB: pointA;
        }
    }
}
