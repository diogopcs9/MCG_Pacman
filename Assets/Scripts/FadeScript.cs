using UnityEngine;
using System.Collections; // 1. ESSENCIAL para Coroutines
using TMPro; // 1. IMPORTAR A BIBLIOTECA TMPro
using System.Collections.Generic;

public class FadeManager : MonoBehaviour
{
    // Campo para ligarmos o Animator da Imagem
    [SerializeField] Animator fadeAnimator;

    [SerializeField] TextMeshProUGUI FadeText;
    [SerializeField] GameManager game;
    [SerializeField] LivesManager lives;
    [SerializeField] GameObject player;
    [SerializeField] GameObject fantasma_brown;
    [SerializeField] GameObject fantasma_violet;
    [SerializeField] GameObject fantasma_white;
    [SerializeField] GameObject fantasma_green;

    // Metodo que envia o comando "Trigger" ao Animator

    private bool isFading = false; 
    public void StartFadeOut()
    {
        if (fadeAnimator != null & isFading == false)
        {
            // Ativa o Trigger "StartFade" no Animator
            isFading = true;
            fadeAnimator.SetTrigger("StartFade");
            FadeText.enabled = true;
            FadeText.text = "PERDESTE";
            StartCoroutine(CoroutineFade());
        }
    }
    IEnumerator CoroutineFade()
    {
        // 4. Usamos um loop infinito para que a
        // coroutine continue a executar para sempre.

        // 5. A acao que queremos executar
        Debug.Log("A Coroutine executou!");
 
        yield return new WaitForSeconds(3.0f);
        if (lives != null)
            {
            if (lives.getVidas() <= 1)
            {
                game.RestartGame();
            }
            else
            {
                lives.UpdateLivesText();
            }
            
            }
        player.transform.position = new Vector3(0f, 0.84f, -12.36f);
        CharacterController cc = player.GetComponent<CharacterController>();
        if (cc != null)
{
            cc.enabled = false; // Desliga o controlador
            player.transform.position = new Vector3(0f, 0.84f, -12.36f);
            cc.enabled = true;  // Volta a ligar
}
        fantasma_brown.transform.position = new Vector3(-9.12f, 0.93f, 0.733f);
        fantasma_violet.transform.position = new Vector3(-10.57f, 0.93f, 0.71f);
        fantasma_white.transform.position = new Vector3(-7.808f, 0.93f, 0.721f);
        fantasma_green.transform.position = new Vector3(-11.805f, 0.93f, 0.601f);
        

        isFading = false;
        CancelFade();
        

    }

    public void CancelFade()
    {
        if (fadeAnimator != null)
        {
            // Ativa o Trigger "StartFade" no Animator
            fadeAnimator.Play("Base Layer.Idle", 0, 0f);
            FadeText.enabled = false;
        }
    }

}
