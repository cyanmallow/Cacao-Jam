using UnityEngine;

public class BobMC : MonoBehaviour
{
    [SerializeField] float height = 0.08f;
    [SerializeField] float frequency = 10f;

    Vector3 basePos;

    void Start()
    {
        basePos = transform.localPosition;              // keep the sprite's own offset
    }

    void Update()
    {
        float bob = Mathf.Abs(Mathf.Sin(Time.time * frequency)) * height;
        transform.localPosition = basePos + new Vector3(0f, bob, 0f);
    }
}