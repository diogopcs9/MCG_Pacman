using UnityEngine;
using UnityEngine.AI;

public class GhostAI : MonoBehaviour
{
    public Transform player;
    public Transform[] waypoints;
    
    [Header("Configurações de Visão")]
    public float chaseRange = 10f; 
    public LayerMask obstacleMask; // Arrasta aqui a Layer "Walls" no Inspector

    private NavMeshAgent agent;
    private int currentPoint = 0;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
    }

    void Update()
    {
        if (player == null) return;

        float distance = Vector3.Distance(player.position, transform.position);
        
        // 1. Verifica a distância
        if (distance < chaseRange) 
        {
            // 2. Verifica a visão com o Raycast
            if (TemLinhaDeVisao())
            {
                // Persegue o jogador
                agent.SetDestination(player.position);
                agent.speed = 6.5f;
            }
            else
            {
                // Está perto, mas há uma parede no meio
                Patrol();
            }
        }
        else
        {
            // Está longe
            Patrol();
        }
    }

    // Função baseada na tua ficha laboratorial
    bool TemLinhaDeVisao()
    {
        RaycastHit hit;
        
        // Origem: Centro do fantasma (um pouco acima para não bater no chão)
        Vector3 origem = transform.position + Vector3.up * 1.0f; 
        
        // Direção: Do fantasma para o centro do jogador
        Vector3 direcao = (player.position + Vector3.up * 1.0f) - origem;

        // Dispara o laser apenas contra a obstacleMask
        if (Physics.Raycast(origem, direcao.normalized, out hit, direcao.magnitude, obstacleMask))
        {
            // Se bateu em algo que NÃO é o jogador (ex: parede), a visão está bloqueada
            if (!hit.collider.CompareTag("Player"))
            {
                return false;
            }
        }
        
        return true; // Visão limpa
    }

    void Patrol()
    {
        agent.speed = 4.5f;
        
        // Se o agente já chegou ao destino atual
        if (!agent.pathPending && agent.remainingDistance < 0.5f)
        {
            // Escolhe um waypoint aleatório
            int novoPonto = Random.Range(0, waypoints.Length);

            // Enquanto o ponto sorteado for o mesmo onde ele já está, volta a sortear
            while (novoPonto == currentPoint && waypoints.Length > 1)
            {
                novoPonto = Random.Range(0, waypoints.Length);
            }

            currentPoint = novoPonto;
            agent.SetDestination(waypoints[currentPoint].position);
        }
    }
}