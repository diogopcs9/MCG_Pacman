using UnityEngine;
using TMPro; // 1. IMPORTAR A BIBLIOTECA TMPro
using UnityEngine.InputSystem; // INPUT
public class LivesManager : MonoBehaviour
{
    // 2. Criar um campo para ligar o nosso texto
    [SerializeField] TextMeshProUGUI Lives_Text;

    // 3. Variavel privada para guardar a pontuacao
    //mais uma vida por defeito
    private int vidas = 4;
    // Start e chamado antes do primeiro frame
void Start()
{
// 4. Definir o texto inicial
    UpdateLivesText();
}

    // 6. Metodo proprio para atualizar o texto
    public void UpdateLivesText()
    {
        if (Lives_Text != null)
        {
            vidas--;
            // Concatena "Score: " com a variavel ’score’
            Lives_Text.text = "Vidas: " + vidas;
        }
    }
    public int getVidas()
    {
        return vidas;
    }
}