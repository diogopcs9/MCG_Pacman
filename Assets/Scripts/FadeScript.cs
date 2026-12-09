using UnityEngine;
using UnityEngine.InputSystem; // ADICIONAR ESTA LINHA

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