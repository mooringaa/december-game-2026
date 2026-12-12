using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;

/// <summary>Parmak değdiği anda tetiklenen UI butonu (normal Button bırakınca tetiklenir).</summary>
public class TouchButton : MonoBehaviour, IPointerDownHandler
{
    public UnityEvent onPressed;

    public void OnPointerDown(PointerEventData e)
    {
        onPressed.Invoke();
    }
}
