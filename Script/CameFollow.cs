using UnityEngine;

public class CameFollow : MonoBehaviour
{
    [Header("Target")]
    [SerializeField] private Transform player;

    [Header("Camera Settings")]

    [SerializeField] private float smoothSpeed = 5f;
    [SerializeField] private Vector3 offset = new Vector3(0,0,-10);

    private void LateUpdate()
    {
        if(player == null)
        {
            return;
        }
        Vector3 targetPosition=player.position+offset;
        transform.position=Vector3.Lerp(transform.position,targetPosition,smoothSpeed*Time.deltaTime);
        
    }
}
