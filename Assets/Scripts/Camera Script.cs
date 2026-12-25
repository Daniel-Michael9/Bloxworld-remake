using UnityEngine;
using UnityEngine.InputSystem;

public class CameraLook : MonoBehaviour
{
    public Transform target;           // drag your Player here
    public float distance = 4f;
    public float height = 1.5f;
    public float mouseSensitivity = 0.1f;
    public float minPitch = -30f;
    public float maxPitch = 60f;

    float yaw, pitch = 15f;

    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;   // Esc unlocks it in the Editor
    }

    // Later, your right-side touch area calls this with its drag amount
    public void AddLookDelta(Vector2 delta)
    {
        yaw += delta.x * mouseSensitivity;
        pitch = Mathf.Clamp(pitch - delta.y * mouseSensitivity, minPitch, maxPitch);
    }

    void LateUpdate()
    {
        // Mouse input, for testing now
        if (Mouse.current != null)
            AddLookDelta(Mouse.current.delta.ReadValue());

        Quaternion rot = Quaternion.Euler(pitch, yaw, 0f);
        Vector3 pivot = target.position + Vector3.up * height;
        transform.position = pivot - rot * Vector3.forward * distance;
        transform.rotation = rot;
    }
}