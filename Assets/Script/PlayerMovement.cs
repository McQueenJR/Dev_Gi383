using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [Header("Mouse Look")]
    public float mouseSensitivity = 200f;
    public Transform cameraTransform;

    float xRotation = 0f;

    void Start()
    {
        
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        MouseLook();
    }

    void MouseLook()
    {
        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity * Time.deltaTime;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity * Time.deltaTime;

        
        xRotation -= mouseY;
        xRotation = Mathf.Clamp(xRotation, -80f, 80f);

        cameraTransform.localRotation = Quaternion.Euler(xRotation, 0f, 0f);

        
        transform.Rotate(Vector3.up * mouseX);
    }

    
    public Vector3 GetAimDirection()
    {
        return cameraTransform.forward;
    }
}
