using UnityEngine;
using UnityEngine.AI;

public class GhostAI : MonoBehaviour
{
    public Transform player;
    public Transform[] waypoints;
    
    [Header("Configurações de Visão")]
    public float chaseRange = 50f; 
    public LayerMask obstacleMask;

    private NavMeshAgent agent;
    private int currentPoint = 0;
    private bool estavaAVer = false;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();

        // Evita NullReferenceException em Patrol()
        if (waypoints == null || waypoints.Length == 0)
        {
            Debug.LogWarning("GhostAI: waypoints não atribuídos! Script desativado.", this);
            enabled = false;
            return;
        }
    }

    void Update()
    {
        if (player == null) return;

        float distance = Vector3.Distance(player.position, transform.position);
        bool veOJogador = distance < chaseRange && TemLinhaDeVisao();

        estavaAVer = veOJogador;

        if (veOJogador)
        {
            // Persegue o jogador
            agent.speed = 7.5f;
            agent.SetDestination(player.position);
        }
        else
        {
            // Patrulha
            Patrol();
        }
    }

    bool TemLinhaDeVisao()
    {
        Vector3 origem = transform.position + Vector3.up * 1.0f;
        Vector3 alvo   = player.position + Vector3.up * 1.0f;
        Vector3 direcao = alvo - origem;

        if (Physics.Raycast(origem, direcao.normalized, out RaycastHit hit, direcao.magnitude, obstacleMask))
        {
            if (!hit.collider.CompareTag("Player"))
            {
                return false;
            }
        }

        return true;
    }

    void Patrol()
    {
        agent.speed = 4.5f;

        // Se o agente ainda não chegou ao destino atual, não randomiza ainda
        if (agent.pathPending || agent.remainingDistance >= 0.5f) return;

        // Escolhe um waypoint aleatório diferente do atual
        int novoPonto;
        do { novoPonto = Random.Range(0, waypoints.Length); }
        while (novoPonto == currentPoint);

        currentPoint = novoPonto;
        agent.SetDestination(waypoints[currentPoint].position);
    }

    // Visualização no editor (sem Play mode)
}