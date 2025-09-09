using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;

public class SimpleScale : MonoBehaviour
{
    [SerializeField] private float scaleSpeed = 0.01f; // Adjust sensitivity

    private Vector3 initialScale;
    private float initialDistance;

    void Update()
    {
        // --- MOBILE PINCH ---
        if (Touchscreen.current != null && Touchscreen.current.touches.Count >= 2)
        {
            TouchControl touch1 = Touchscreen.current.touches[0];
            TouchControl touch2 = Touchscreen.current.touches[1];

            if (touch1.press.isPressed && touch2.press.isPressed)
            {
                Vector2 pos1 = touch1.position.ReadValue();
                Vector2 pos2 = touch2.position.ReadValue();

                float currentDistance = Vector2.Distance(pos1, pos2);

                if (initialDistance == 0f)
                {
                    initialDistance = currentDistance;
                    initialScale = transform.localScale;
                }
                else
                {
                    float scaleFactor = currentDistance / initialDistance;
                    transform.localScale = initialScale * scaleFactor;
                }
            }
        }
        else
        {
            initialDistance = 0f; // Reset for next pinch
        }

        // --- PC MOUSE SCROLL ---
        if (Mouse.current != null)
        {
            float scroll = Mouse.current.scroll.ReadValue().y;
            if (Mathf.Abs(scroll) > 0.01f)
            {
                transform.localScale += Vector3.one * scroll * scaleSpeed;
                transform.localScale = Vector3.Max(transform.localScale, Vector3.one * 0.1f); // Prevent negative scale
            }
        }
    }
}
