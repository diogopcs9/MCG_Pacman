using UnityEngine;
using System.Collections; // 1. ESSENCIAL para Coroutines
using System.Collections.Generic;

public class FadeManager : MonoBehaviour
{
    // Campo para ligarmos o Animator da Imagem
    [SerializeField] Animator fadeAnimator;

    // Metodo que envia o comando "Trigger" ao Animator
    public void StartFadeOut()
    {
        print("Teste");
        if (fadeAnimator != null)
        {
            // Ativa o Trigger "StartFade" no Animator
            fadeAnimator.SetTrigger("StartFade");
            StartCoroutine(CoroutineFade());
        }
    }
    IEnumerator CoroutineFade()
    {
        // 4. Usamos um loop infinito para que a
        // coroutine continue a executar para sempre.
        while (true)
        {
            // 5. A acao que queremos executar
            Debug.Log("A Coroutine executou!");
            // 6. O comando "yield return" (PAUSA)
            // Isto pausa a funcao *nesta linha* por 2 segundos.
            yield return new WaitForSeconds(3.0f);
            CancelFade();
            // Apos 2s, a funcao retoma a partir daqui
            // e o loop ’while’ recomeca.
        }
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

// Incompleto. Precisa de ser ligado ao script de 'loss', de acordo com um inimigo tocar no player.
// Também quando faz um loss deve voltar para o inicio?