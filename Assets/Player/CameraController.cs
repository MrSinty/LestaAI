using UnityEngine;

public class CameraController : MonoBehaviour
{
    [SerializeField] private float sensitivity = 0.1f;
    private float xRotation = 0f;

    public void RotateCamera(Vector2 lookVector)
    {
        float mouseX = lookVector.x * sensitivity;
        float mouseY = lookVector.y * sensitivity;

        xRotation -= mouseY;
        xRotation = Mathf.Clamp(xRotation, -90f, 90f);

        transform.localRotation = Quaternion.Euler(xRotation, 0f, 0f);
        transform.parent.Rotate(Vector3.up * mouseX);
    }
}
