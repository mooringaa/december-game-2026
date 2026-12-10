using UnityEngine;
using UnityEngine.EventSystems;

public class VirtualJoystick : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
{
    public RectTransform handle;
    [Tooltip("Tutamacın merkezden en fazla ne kadar uzaklaşacağı.")]
    public float radius = 100f;

    public Vector2 Value { get; private set; }

    private RectTransform _area;

    private void Awake() { _area = (RectTransform)transform; }

    private void OnDisable() { Reset(); }

    public void OnPointerDown(PointerEventData e) { Move(e); }
    public void OnDrag(PointerEventData e) { Move(e); }
    public void OnPointerUp(PointerEventData e) { Reset(); }

    private void Move(PointerEventData e)
    {
        if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(
                _area, e.position, e.pressEventCamera, out var local)) return;

        Vector2 clamped = Vector2.ClampMagnitude(local, radius);
        handle.anchoredPosition = clamped;
        Value = clamped / radius;
    }

    private void Reset()
    {
        Value = Vector2.zero;
        if (handle != null) handle.anchoredPosition = Vector2.zero;
    }
}