using UnityEngine;

public class CollisionGhosts : MonoBehaviour
{
    [SerializeField] LivesManager lives;
    [SerializeField] FadeManager fade; 
    private void OnTriggerEnter(Collider other)
    {
        // Verifica se quem encostou foi o Player
        if (other.CompareTag("Player"))
        {
            // Chama o gerenciador para adicionar os pontos
            if (lives != null)
            {
                lives.UpdateLivesText();
            }
            if (fade != null)
            {
                fade.StartFadeOut();
                
            }

        }
    }
}
