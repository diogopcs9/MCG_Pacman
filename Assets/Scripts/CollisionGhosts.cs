using UnityEngine;

public class CollisionGhosts : MonoBehaviour
{

    [SerializeField] FadeManager fade; 
    private void OnTriggerEnter(Collider other)
    {
        // Verifica se quem encostou foi o Player
        if (other.CompareTag("Player"))
        {
            // Chama o gerenciador para adicionar os pontos

            if (fade != null)
            {
                fade.StartFadeOut();
                
            }

        }
    }
}
