using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuManager : MonoBehaviour
{
    public void Jogar()
    {
        SceneManager.LoadScene("MAPA-2");
    }

    public void Sair()
    {
        Application.Quit();
        Debug.Log("A sair do jogo...");
    }
}