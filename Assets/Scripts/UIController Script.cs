using UnityEngine;
using UnityEngine.UIElements;

[RequireComponent(typeof(UIDocument))]
public class UIControllerScript : MonoBehaviour
{
    public PlayerMove player;      // drag your Player here
    public float radius = 80f;     // how far the handle can travel

    VisualElement baseEl, handle;
    int pointerId = -1;

    void OnEnable()
    {
        var root = GetComponent<UIDocument>().rootVisualElement;
        baseEl = root.Q<VisualElement>("joystick-base");
        handle = root.Q<VisualElement>("joystick-handle");

        baseEl.RegisterCallback<PointerDownEvent>(OnDown);
        baseEl.RegisterCallback<PointerMoveEvent>(OnMove);
        baseEl.RegisterCallback<PointerUpEvent>(OnUp);
        baseEl.RegisterCallback<PointerCancelEvent>(e => Reset());
    }

    void OnDown(PointerDownEvent e)
    {
        pointerId = e.pointerId;
        baseEl.CapturePointer(pointerId);
        Apply(e.position);
    }

    void OnMove(PointerMoveEvent e)
    {
        if (e.pointerId == pointerId) Apply(e.position);
    }

    void OnUp(PointerUpEvent e)
    {
        if (e.pointerId != pointerId) return;
        baseEl.ReleasePointer(pointerId);
        Reset();
    }

    void Apply(Vector2 pos)
    {
        Vector2 delta = pos - baseEl.worldBound.center;
        delta = Vector2.ClampMagnitude(delta, radius);

        handle.style.translate = new Translate(delta.x, delta.y);
        player.joystickInput = new Vector2(delta.x / radius, -delta.y / radius); // up = positive
    }

    void Reset()
    {
        pointerId = -1;
        handle.style.translate = new Translate(0, 0);
        player.joystickInput = Vector2.zero;
    }
}
