using UnityEngine;

public class CollisionCrystal : MonoBehaviour
{
    [SerializeField] ScoreManager score;
    [SerializeField] AudioClip pickupSound;

    void Update()
    {
        // Roda o objeto no eixo Y
        transform.Rotate(0f, 90f * Time.deltaTime, 0f);
    }

    private void OnTriggerEnter(Collider other)
    {
        // Verifica se quem encostou foi o Player
        if (other.CompareTag("Player"))
        {
            // Reproduz o som de apanhar o cristal
            if (pickupSound != null)
            {
                AudioSource.PlayClipAtPoint(
                    pickupSound,
                    transform.position,
                    0.3f
                );
            }

            // Atualiza a pontuação
            if (score != null)
            {
                score.UpdateScoreText();
            }

            // Destrói o cristal
            Destroy(gameObject);
        }
    }
}