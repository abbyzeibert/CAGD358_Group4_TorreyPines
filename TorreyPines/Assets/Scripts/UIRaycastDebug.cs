using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class UIRaycastDebug : MonoBehaviour
{
    readonly List<RaycastResult> results = new List<RaycastResult>();

    void Update()
    {
        Vector2 pos;

        // Touch (device)
        if (Touchscreen.current != null &&
            Touchscreen.current.primaryTouch.press.wasPressedThisFrame)
        {
            pos = Touchscreen.current.primaryTouch.position.ReadValue();
        }
        else
        {
            return;
        }

        if (EventSystem.current == null)
        {
            Debug.Log("UIDebug: No EventSystem in scene");
            return;
        }

        var data = new PointerEventData(EventSystem.current) { position = pos };
        results.Clear();
        EventSystem.current.RaycastAll(data, results);

        Debug.Log($"UIDebug: tap at {pos}, {results.Count} hit(s)");
        foreach (var r in results)
            Debug.Log($"UIDebug: hit {r.gameObject.name} (canvas sort {r.sortingOrder})");
    }
}