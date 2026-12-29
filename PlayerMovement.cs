using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public float speed = 100f ;

    [SerializeField] Space unitySpace;

    void Update()
    {
        Move(transform);
    }
    void Move(Transform playerTransform)
    {
        playerTransform.Translate(new Vector3(Input.GetAxisRaw("Horizontal"),0,Input.GetAxisRaw("Vertical")).normalized * speed * Time.deltaTime ,unitySpace);
    }
}
