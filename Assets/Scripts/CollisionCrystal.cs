using UnityEngine;

public class CollisionCrystal : MonoBehaviour
{
    [SerializeField] ScoreManager score;

    void Update()
    {
        // Roda o objeto no eixo Y
        // 90 * Time.deltaTime = 90 graus por segundo
        transform.Rotate(0f, 90f * Time.deltaTime, 0f);
    }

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