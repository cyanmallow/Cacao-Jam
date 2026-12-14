using UnityEngine;
using UnityEngine.InputSystem;

public class CameraOrbit : MonoBehaviour
{
    [SerializeField] float sensitivity = 0.25f;   // degrees per pixel dragged
    [SerializeField] float smooth = 10f;
    [SerializeField] bool snapOnRelease = false;
    [SerializeField] float snapStep = 45f;

    float targetYaw;

    void Start() => targetYaw = transform.eulerAngles.y;

    void Update()
    {
        if (Time.timeScale == 0f) return;                 // paused or settings menu open

        var mouse = Mouse.current;
        if (mouse == null) return;

        if (mouse.leftButton.isPressed)
            targetYaw += mouse.delta.ReadValue().x * sensitivity;

        if (snapOnRelease && mouse.leftButton.wasReleasedThisFrame)
            targetYaw = Mathf.Round(targetYaw / snapStep) * snapStep;

        float yaw = Mathf.LerpAngle(transform.eulerAngles.y, targetYaw,
                                    1f - Mathf.Exp(-smooth * Time.unscaledDeltaTime));
        transform.rotation = Quaternion.Euler(0f, yaw, 0f);
    }
}