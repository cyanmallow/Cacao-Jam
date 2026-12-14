using UnityEngine;
using UnityEngine.AI;

public class Bob : MonoBehaviour
{
    [SerializeField] float height = 0.08f;
    [SerializeField] float frequency = 10f;

    NavMeshAgent agent;
    Vector3 basePos;

    void Start()
    {
        agent = GetComponentInParent<NavMeshAgent>();   // the agent lives on the root, not this child
        basePos = transform.localPosition;              // keep the sprite's own offset
    }

    void Update()
    {
        if (agent == null) return;

        float speed = agent.velocity.magnitude;
        float bob = speed > 0.1f ? Mathf.Abs(Mathf.Sin(Time.time * frequency)) * height : 0f;
        transform.localPosition = basePos + new Vector3(0f, bob, 0f);
    }
}