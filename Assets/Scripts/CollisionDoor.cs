using UnityEngine;

public class CollisionDoor : MonoBehaviour
{
   [SerializeField] GameManager game;

    private void OnTriggerEnter(Collider other)
    {
        // Verifica se quem encostou foi o Player
        if (other.CompareTag("Player"))
        {
            game.RestartGame();
        }
    }
    }

