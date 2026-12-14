using UnityEngine;

public class WallFader : MonoBehaviour
{
    [SerializeField] Transform roomCenter;
    [SerializeField] float hideThreshold = 0.3f;

    Vector3 outward;
    Renderer[] renderers;
    Collider[] colliders;
    bool hidden;

    void Start()
    {
        renderers = GetComponentsInChildren<Renderer>();
        colliders = GetComponentsInChildren<Collider>();

        // visual bounds of the whole wall, not just the pivot
        Bounds b = renderers[0].bounds;
        foreach (var r in renderers) b.Encapsulate(r.bounds);

        // the wall faces along its THIN axis; the sign says which side of the room it's on
        Vector3 d = b.center - roomCenter.position;
        outward = b.size.x < b.size.z
            ? new Vector3(Mathf.Sign(d.x), 0, 0)
            : new Vector3(0, 0, Mathf.Sign(d.z));
    }

    void LateUpdate()
    {
        Vector3 camDir = Camera.main.transform.forward;
        camDir.y = 0f;
        camDir.Normalize();

        // a wall is "in the way" if it faces toward the camera
        bool shouldHide = Vector3.Dot(outward, -camDir) > hideThreshold;

        Debug.DrawRay(b_center(), outward * 2f, shouldHide ? Color.red : Color.green);

        if (shouldHide == hidden) return;
        hidden = shouldHide;

        foreach (var r in renderers) r.enabled = !hidden;
        foreach (var c in colliders) c.enabled = !hidden;
    }

    Vector3 b_center() => transform.position + Vector3.up * 2f;
}