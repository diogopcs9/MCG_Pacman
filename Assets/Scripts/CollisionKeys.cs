using UnityEngine;

public class CollisionKeys : MonoBehaviour
{
    [SerializeField] KeysManager keys;
    [SerializeField] AudioClip pickupSound;

    void Update()
    {
        // Roda o objeto no eixo Z (o Y não faz da forma correta)
        transform.Rotate(0f, 0f, 90f * Time.deltaTime);
    }

    private void OnTriggerEnter(Collider other)
    {
        // Verifica se quem encostou foi o Player
        if (other.CompareTag("Player"))
        {
            // Reproduz o som de apanhar a chave
            if (pickupSound != null)
            {
                AudioSource.PlayClipAtPoint(
                    pickupSound,
                    transform.position,
                    0.2f
                );
            }

            // Atualiza o contador de chaves
            if (keys != null)
            {
                keys.UpdateKeysText();
            }

            // Destrói a chave
            Destroy(gameObject);
        }
    }
}