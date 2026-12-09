using UnityEngine;

public class CollisionKeys : MonoBehaviour
{
    [SerializeField] KeysManager keys; 
    private void OnTriggerEnter(Collider other)
    {
        // Verifica se quem encostou foi o Player
        if (other.CompareTag("Player"))
        {
            // Chama o gerenciador para adicionar os pontos
            if (keys != null)
            {
                keys.UpdateKeysText();
            }

            // Destrói o objeto (ou desativa, se quiser que ele reapareça depois)
            Destroy(gameObject);
        }
    }
}
