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

        // which way does this wall face away from the room? (works for axis-aligned rooms)
        Vector3 d = transform.position - roomCenter.position;
        outward = Mathf.Abs(d.x) > Mathf.Abs(d.z)
            ? new Vector3(Mathf.Sign(d.x), 0, 0)
            : new Vector3(0, 0, Mathf.Sign(d.z));
    }

    void LateUpdate()
    {
        Vector3 toCam = Camera.main.transform.position - roomCenter.position;
        toCam.y = 0f;
        bool shouldHide = Vector3.Dot(outward, toCam.normalized) > hideThreshold;

        if (shouldHide == hidden) return;
        hidden = shouldHide;

        foreach (var r in renderers) r.enabled = !hidden;
        foreach (var c in colliders) c.enabled = !hidden;   // so clicks reach customers, not the wall
    }
}