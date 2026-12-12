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

        // LOG: só quando o estado muda (evita spam na consola)
        if (veOJogador && !estavaAVer)
            Debug.Log("GhostAI: detetei o jogador!", this);
        else if (!veOJogador && estavaAVer)
            Debug.Log("GhostAI: perdi o jogador.", this);

        estavaAVer = veOJogador;

        if (veOJogador)
        {
            // Persegue o jogador
            agent.speed = 8.5f;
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
                // Linha vermelha até ao ponto de impacto (bloqueado)
                Debug.DrawLine(origem, hit.point, Color.red);
                return false;
            }
        }

        // Linha verde até ao jogador (visão limpa)
        Debug.DrawLine(origem, alvo, Color.green);
        return true;
    }

    void Patrol()
    {
        agent.speed = 4.5f;

        // Se o agente ainda não chegou ao destino atual, não faz nada
        if (agent.pathPending || agent.remainingDistance >= 0.5f) return;

        // Só existe 1 waypoint — vai sempre para ele
        if (waypoints.Length == 1)
        {
            agent.SetDestination(waypoints[0].position);
            return;
        }

        // Escolhe um waypoint aleatório diferente do atual
        int novoPonto;
        do { novoPonto = Random.Range(0, waypoints.Length); }
        while (novoPonto == currentPoint);

        currentPoint = novoPonto;
        agent.SetDestination(waypoints[currentPoint].position);
    }

    // Visualização no editor (sem Play mode)
}