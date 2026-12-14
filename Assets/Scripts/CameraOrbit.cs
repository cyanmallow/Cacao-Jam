using UnityEngine;
using UnityEngine.InputSystem;

public class CameraOrbit : MonoBehaviour
{
    [SerializeField] float smooth = 8f;
    float targetYaw;

    void Start() => targetYaw = transform.eulerAngles.y;

    void Update()
    {
        var kb = Keyboard.current;
        if (kb != null)
        {
            if (kb.qKey.wasPressedThisFrame) targetYaw -= 90f;
            if (kb.eKey.wasPressedThisFrame) targetYaw += 90f;
        }

        float yaw = Mathf.LerpAngle(transform.eulerAngles.y, targetYaw,
                                    1f - Mathf.Exp(-smooth * Time.unscaledDeltaTime));
        transform.rotation = Quaternion.Euler(0f, yaw, 0f);
    }
}