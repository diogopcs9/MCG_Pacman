using UnityEngine;
using UnityEngine.AI; // Importante para usar o NavMeshAgent

public class GhostAI : MonoBehaviour
{
    public Transform player;
    private NavMeshAgent agent;

    public Transform[] waypoints;
    private int currentPoint = 0;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
    }
    void Update()
    {
        float distance = Vector3.Distance(player.position, transform.position);
        if (distance < 10f) // Chase range
        {
            agent.SetDestination(player.position);
        }
    }
    void Patrol()
    {
    if (!agent.pathPending && agent.remainingDistance < 0.5f)
    {
        currentPoint = (currentPoint + 1) % waypoints.Length;
        agent.SetDestination(waypoints[currentPoint].position);
    }
}

}
