using UnityEngine;
using UnityEngine.InputSystem; // New Input System

public class TouchRotateNew : MonoBehaviour
{
    private bool isDragging = false;
    private Vector2 lastPointerPosition;

    [SerializeField] private float rotationSpeed = 0.2f;

    void Update()
    {
        // Touch input (mobile)
        if (Touchscreen.current != null && Touchscreen.current.primaryTouch.press.isPressed)
        {
            Vector2 touchPos = Touchscreen.current.primaryTouch.position.ReadValue();

            if (!isDragging)
            {
                TrySelectObject(touchPos);
            }
            else
            {
                RotateObject(touchPos);
            }

            lastPointerPosition = touchPos;
        }
        // Mouse input (editor / PC)
        else if (Mouse.current != null && Mouse.current.leftButton.isPressed)
        {
            Debug.LogError("❌ No MainCamera found. Tag your ARCamera as 'MainCamera'.");
            Vector2 mousePos = Mouse.current.position.ReadValue();

            if (!isDragging)
            {
                TrySelectObject(mousePos);
            }
            else
            {
                RotateObject(mousePos);
            }

            lastPointerPosition = mousePos;
        }
        else
        {
            isDragging = false;
        }
    }

    void TrySelectObject(Vector2 screenPos)
    {
        if (Camera.main == null)
        {
            Debug.LogError("❌ No MainCamera found. Tag your ARCamera as 'MainCamera'.");
            return;
        }

        Ray ray = Camera.main.ScreenPointToRay(screenPos);
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit))
        {
            Debug.Log("✅ Raycast hit: " + hit.transform.name);

            if (hit.transform == transform)
            {
                isDragging = true;
                lastPointerPosition = screenPos;
                Debug.Log("🎯 Selected object: " + transform.name);
            }
        }
        else
        {
            Debug.Log("❌ Raycast missed.");
        }
    }

    void RotateObject(Vector2 currentPos)
    {
        Vector2 delta = currentPos - lastPointerPosition;

        // Rotate based on drag delta
        transform.Rotate(Vector3.up, -delta.x * rotationSpeed, Space.World);
        transform.Rotate(Vector3.right, delta.y * rotationSpeed, Space.World);

        lastPointerPosition = currentPos;
    }
}
