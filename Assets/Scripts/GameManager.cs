using UnityEngine;
using UnityEngine.SceneManagement; // Required for reloading the scene

public class GameManager : MonoBehaviour
{
    public void RestartGame()
    {
        // 1. Fix the time in case the game froze on Game Over
        Time.timeScale = 1f;

        // 2. Reload the active scene. 
        // This destroys the current scene completely and rebuilds it from scratch.
        // All destroyed crystals, collected keys, and player positions will be reset!
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}