using UnityEngine;

public class ArmRigAim : MonoBehaviour
{
    public Camera cam;
    public LayerMask aimMask;          // e.g., Court layer
    public float targetHeight = 1.0f;  // meters above the floor to form the bump platform
    public float platformTilt = -25f;  // slight downward tilt for “bump”
    public float rotateSpeed = 30f;    // smoothing factor

    // Optional: kinematic RB to impart velocity properly when rotating
    Rigidbody rb;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.isKinematic = true; // moving collider host safely
        }
    }

    void Update()
    {
        // Read aim point from cursor each frame
        Vector3 aimPoint = GetAimPoint();

        // Build desired rotation: look from chest toward aimPoint, with a slight downward tilt
        Vector3 toTarget = (aimPoint - transform.position);
        if (toTarget.sqrMagnitude < 0.0001f) return;

        Quaternion look = Quaternion.LookRotation(toTarget.normalized, Vector3.up)
                          * Quaternion.Euler(platformTilt, 0f, 0f);

        // Smoothly rotate (FixedUpdate if you want perfect physics timing)
        if (rb)
            rb.MoveRotation(Quaternion.Slerp(rb.rotation, look, rotateSpeed * Time.deltaTime));
        else
            transform.rotation = Quaternion.Slerp(transform.rotation, look, rotateSpeed * Time.deltaTime);
    }

    Vector3 GetAimPoint()
    {
        Ray ray = cam.ScreenPointToRay(Input.mousePosition);
        // Raycast against your court/floor to get a stable world point
        if (Physics.Raycast(ray, out RaycastHit hit, 100f, aimMask, QueryTriggerInteraction.Ignore))
        {
            return hit.point + Vector3.up * targetHeight;
        }
        // Fallback: a point in front of the camera
        return cam.transform.position + cam.transform.forward * 3f;
    }
}
