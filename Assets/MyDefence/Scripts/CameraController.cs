using UnityEngine;
using UnityEngine.InputSystem;

public class CameraController : MonoBehaviour
{
    [SerializeField, Min(0f)] private float moveSpeed = 10f;
    [SerializeField, Min(0f)] private float edgeScrollBorder = 20f;
    [SerializeField, Min(0f)] private float zoomSpeed = 2f;
    [SerializeField] private float minCameraHeight = 10f;
    [SerializeField] private float maxCameraHeight = 25f;

    private void Update()
    {
        float minimumHeight = Mathf.Min(minCameraHeight, maxCameraHeight);
        float maximumHeight = Mathf.Max(minCameraHeight, maxCameraHeight);
        float horizontal = 0f;
        float vertical = 0f;

        Keyboard keyboard = Keyboard.current;
        if (keyboard != null)
        {
            if (keyboard.aKey.isPressed || keyboard.leftArrowKey.isPressed)
            {
                horizontal -= 1f;
            }

            if (keyboard.dKey.isPressed || keyboard.rightArrowKey.isPressed)
            {
                horizontal += 1f;
            }

            if (keyboard.sKey.isPressed || keyboard.downArrowKey.isPressed)
            {
                vertical -= 1f;
            }

            if (keyboard.wKey.isPressed || keyboard.upArrowKey.isPressed)
            {
                vertical += 1f;
            }
        }

        Mouse mouse = Mouse.current;
        if (mouse != null)
        {
            float scroll = mouse.scroll.ReadValue().y;
            if (scroll != 0f)
            {
                float scrollSteps = Mathf.Abs(scroll) >= 100f ? scroll / 120f : Mathf.Sign(scroll);
                Vector3 position = transform.position;
                position.y = Mathf.Clamp(
                    position.y - scrollSteps * zoomSpeed,
                    minimumHeight,
                    maximumHeight);
                transform.position = position;
            }

            Vector2 mousePosition = mouse.position.ReadValue();
            if (mousePosition.x >= 0f && mousePosition.x <= Screen.width
                && mousePosition.y >= 0f && mousePosition.y <= Screen.height)
            {
                if (mousePosition.x <= edgeScrollBorder)
                {
                    horizontal -= 1f;
                }
                else if (mousePosition.x >= Screen.width - edgeScrollBorder)
                {
                    horizontal += 1f;
                }

                if (mousePosition.y <= edgeScrollBorder)
                {
                    vertical -= 1f;
                }
                else if (mousePosition.y >= Screen.height - edgeScrollBorder)
                {
                    vertical += 1f;
                }
            }
        }

        Vector3 forward = Vector3.ProjectOnPlane(transform.forward, Vector3.up).normalized;
        Vector3 right = Vector3.ProjectOnPlane(transform.right, Vector3.up).normalized;
        Vector3 movement = (right * horizontal + forward * vertical).normalized;
        transform.position += movement * moveSpeed * Time.deltaTime;
    }
}
