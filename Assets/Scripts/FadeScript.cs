using UnityEngine;
using System.Collections; // 1. ESSENCIAL para Coroutines
using System.Collections.Generic;

public class FadeManager : MonoBehaviour
{
    // Campo para ligarmos o Animator da Imagem
    [SerializeField] Animator fadeAnimator;
    [SerializeField] GameObject fantasma_brown;
    [SerializeField] GameObject fantasma_violet;
    [SerializeField] GameObject fantasma_white;
    [SerializeField] GameObject fantasma_green;
    [SerializeField] GameObject fantasma_whitedupe;

    // Metodo que envia o comando "Trigger" ao Animator

    private bool isFading = false; 
    public void StartFadeOut()
    {
        if (fadeAnimator != null & isFading == false)
        {
            // Ativa o Trigger "StartFade" no Animator
            isFading = true;
            fadeAnimator.SetTrigger("StartFade");
            StartCoroutine(CoroutineFade());
        }
    }
    IEnumerator CoroutineFade()
    {
        // 4. Usamos um loop infinito para que a
        // coroutine continue a executar para sempre.

        // 5. A acao que queremos executar
        Debug.Log("A Coroutine executou!");
        fantasma_violet.transform.position = new Vector3(-10.57f, 0.93f, 0.71f);
        fantasma_white.transform.position = new Vector3(-7.808f, 0.93f, 0.721f);
        fantasma_green.transform.position = new Vector3(-11.805f, 0.93f, 0.601f);
        fantasma_whitedupe.transform.position = new Vector3(-3.84f, 0.67f, -23.11f);
        yield return new WaitForSeconds(3.0f);


        isFading = false;
        CancelFade();
        

    }

    public void CancelFade()
    {
        if (fadeAnimator != null)
        {
            // Ativa o Trigger "StartFade" no Animator
            fadeAnimator.Play("Base Layer.Idle", 0, 0f);
        }
    }

}
