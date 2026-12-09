using UnityEngine;
using UnityEngine.AI; // Importante para usar o NavMeshAgent

public class GhostAI : MonoBehaviour
{
    public Transform player; // Aqui vais arrastar o teu jogador
    private NavMeshAgent agent;

    void Start()
    {
        // Procura o componente NavMeshAgent que já tens no fantasma
        agent = GetComponent<NavMeshAgent>();
    }

    void Update()
    {
        // Se o player existir no jogo, o fantasma vai atrás dele
        if (player != null)
        {
            agent.SetDestination(player.position);
        }
    }
}