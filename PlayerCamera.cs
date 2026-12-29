using UnityEngine;

public class PlayerCamera : MonoBehaviour
{
    public float mouseX;
    public float mouseY;

    public Space space;

    private GameObject playerObj;
    void Start()
    {
        playerObj = GameObject.FindGameObjectWithTag("Player");

        Cursor.lockState = CursorLockMode.Confined;
        Cursor.visible = false;
    }

    void Update()
    {
        CameraInputs();
    }
    void CameraInputs()
    {
        mouseX = Input.GetAxisRaw("Mouse X");
        mouseY = Input.GetAxisRaw("Mouse Y");
    }

    void LateUpdate()
    {
        CameraRotation(playerObj.transform);
    }

    public float xRotation;
    public float sensitivity;
    void CameraRotation(Transform player)
    {
        xRotation -= mouseY * sensitivity * Time.deltaTime;
        xRotation = Mathf.Clamp(xRotation,-90,90);
        transform.localRotation = Quaternion.Euler(xRotation,0,0);

        player.Rotate(Vector3.up * mouseX * sensitivity * Time.deltaTime,space);
    }
}