using UnityEngine;

public class CameraFollowSystem : MonoBehaviour
{
    Camera main;
    Transform player;
    Vector2 currentVelocity;
    public float smoothTime = 5f;
    void Start()
    {
        main = Camera.main;
        player = GameObject.FindGameObjectWithTag("Player").transform;
    }
    void LateUpdate()
    {
        main.transform.position = Vector2.SmoothDamp((Vector2)main.transform.position, (Vector2)player.position, ref currentVelocity, smoothTime);
    }
}
