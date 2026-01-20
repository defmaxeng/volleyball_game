using UnityEngine;

public class Controls : MonoBehaviour
{
    public Transform playerBody;   // yaw (left/right)
    public Transform cam;          // pitch (up/down) — your Camera
    public float sensitivity = 400f;
    public float minPitch = -85f;
    public float maxPitch = 85f;
    public bool invertY = false;

    public bool b_pressed = false;

    float pitch; // accumulated vertical angle

    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }


    void Update()
    {
        if (Input.GetKey(KeyCode.B))
        {
            b_pressed = !b_pressed;
            Cursor.visible = b_pressed;
            if (b_pressed)
            {
                Cursor.lockState = CursorLockMode.None;
                Cursor.visible = true;
                Debug.Log("B pressed: " + b_pressed);
            }
            else
            {
                Cursor.lockState = CursorLockMode.Locked;
                Cursor.visible = false;
            }

        }

        float mouseX = Input.GetAxis("Mouse X") * sensitivity * Time.deltaTime;
        float mouseY = Input.GetAxis("Mouse Y") * sensitivity * Time.deltaTime;
        if (invertY) mouseY = -mouseY;

        if (!b_pressed)
        {
            // Yaw on the player root
            playerBody.Rotate(Vector3.up * mouseX);

            // Pitch on the camera (local)
            pitch -= mouseY;
            pitch = Mathf.Clamp(pitch, minPitch, maxPitch);
            cam.localRotation = Quaternion.Euler(pitch, 0f, 0f);
        }

    }
}
