using UnityEngine;

public class CollisionCrystal : MonoBehaviour
{
    [SerializeField] ScoreManager score; 
    private void OnTriggerEnter(Collider other)
    {
        // Verifica se quem encostou foi o Player
        if (other.CompareTag("Player"))
        {
            // Chama o gerenciador para adicionar os pontos
            if (score != null)
            {
                score.UpdateScoreText();
            }

            // Destrói o objeto (ou desativa, se quiser que ele reapareça depois)
            Destroy(gameObject);
        }
    }
}