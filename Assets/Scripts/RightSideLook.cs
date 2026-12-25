using UnityEngine;
using Unity.Cinemachine;

public class Right : MonoBehaviour
{
    public CinemachineOrbitalFollow orbital;   // drag the camera object here
    public float sensitivity = 0.15f;          // higher = faster camera

    int touchId = -1;        // which finger is controlling the camera
    bool mouseLooking;       // for testing with the mouse
    Vector2 lastMouse;

    void Update()
    {
        Vector2 delta = Vector2.zero;
        float halfScreen = Screen.width * 0.5f;

        // Touch: only a finger that STARTED on the right half controls the camera
        foreach (Touch t in Input.touches)
        {
            if (t.phase == TouchPhase.Began && t.position.x > halfScreen && touchId == -1)
                touchId = t.fingerId;

            if (t.fingerId == touchId)
            {
                if (t.phase == TouchPhase.Moved) delta = t.deltaPosition;
                if (t.phase == TouchPhase.Ended || t.phase == TouchPhase.Canceled) touchId = -1;
            }
        }

        // Mouse (Editor testing): hold left button, starting on the right half
        if (Input.touchCount == 0)
        {
            if (Input.GetMouseButtonDown(0) && Input.mousePosition.x > halfScreen)
            {
                mouseLooking = true;
                lastMouse = Input.mousePosition;
            }
            if (Input.GetMouseButtonUp(0)) mouseLooking = false;

            if (mouseLooking)
            {
                Vector2 now = Input.mousePosition;
                delta = now - lastMouse;
                lastMouse = now;
            }
        }

        // Apply to the camera
        float h = orbital.HorizontalAxis.Value + delta.x * sensitivity;
        orbital.HorizontalAxis.Value = Mathf.Repeat(h + 180f, 360f) - 180f;

        Vector2 vr = orbital.VerticalAxis.Range;
        orbital.VerticalAxis.Value = Mathf.Clamp(
            orbital.VerticalAxis.Value - delta.y * sensitivity, vr.x, vr.y);
    }
}